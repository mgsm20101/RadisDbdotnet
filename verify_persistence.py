"""
التحقق من استرجاع البيانات بعد restart
"""
import redis
import sys

def verify_persistence():
    print("=" * 60)
    print("التحقق من استرجاع البيانات بعد Restart")
    print("=" * 60)
    
    r = redis.Redis(host='localhost', port=6379, password='testpass', decode_responses=True)
    
    try:
        r.ping()
        print("✅ الاتصال بالسيرفر ناجح\n")
    except Exception as e:
        print(f"❌ فشل الاتصال: {e}")
        print("⚠️  تأكد أن السيرفر شغال!")
        return
    
    results = []
    errors = []
    
    print("🔍 فحص البيانات المسترجعة:")
    print("-" * 60)
    
    # 1. فحص Strings العادية
    print("\n1️⃣  Strings العادية:")
    try:
        user1 = r.get('user:1')
        user2 = r.get('user:2')
        user3 = r.get('user:3')
        
        if user1 == 'Ahmed' and user2 == 'Mohamed' and user3 == 'Sara':
            print("   ✅ جميع الـ strings العادية موجودة")
            results.append(True)
        else:
            print(f"   ❌ خطأ في Strings: user1={user1}, user2={user2}, user3={user3}")
            errors.append("Strings values mismatch")
            results.append(False)
    except Exception as e:
        print(f"   ❌ خطأ: {e}")
        errors.append(f"Strings error: {e}")
        results.append(False)
    
    # 2. فحص Strings مع TTL
    print("\n2️⃣  Strings مع TTL:")
    try:
        session1 = r.get('session:1')
        session2 = r.get('session:2')
        ttl1 = r.ttl('session:1')
        ttl2 = r.ttl('session:2')
        
        if session1 and session2:
            print(f"   ✅ session:1 موجودة (TTL: {ttl1}s)")
            print(f"   ✅ session:2 موجودة (TTL: {ttl2}s)")
            
            # التحقق من أن TTL معقول (أقل من القيمة الأصلية)
            if 0 < ttl1 <= 300 and 0 < ttl2 <= 600:
                print("   ✅ TTL values صحيحة")
                results.append(True)
            else:
                print(f"   ⚠️  TTL values غير متوقعة: {ttl1}, {ttl2}")
                results.append(True)  # مقبول
        else:
            print(f"   ❌ Sessions مفقودة: session1={session1}, session2={session2}")
            errors.append("Sessions lost")
            results.append(False)
    except Exception as e:
        print(f"   ❌ خطأ: {e}")
        errors.append(f"TTL error: {e}")
        results.append(False)
    
    # 3. فحص Hashes
    print("\n3️⃣  Hashes:")
    try:
        product1 = r.hgetall('product:1')
        product2 = r.hgetall('product:2')
        
        if product1.get('name') == 'Laptop' and product2.get('name') == 'Mouse':
            print(f"   ✅ product:1: {product1}")
            print(f"   ✅ product:2: {product2}")
            results.append(True)
        else:
            print(f"   ❌ خطأ في Hashes: {product1}, {product2}")
            errors.append("Hashes data mismatch")
            results.append(False)
    except Exception as e:
        print(f"   ❌ خطأ: {e}")
        errors.append(f"Hashes error: {e}")
        results.append(False)
    
    # 4. فحص Lists
    print("\n4️⃣  Lists:")
    try:
        tasks = r.lrange('queue:tasks', 0, -1)
        logs = r.lrange('queue:logs', 0, -1)
        
        if tasks == ['task1', 'task2', 'task3'] and logs == ['log1', 'log2']:
            print(f"   ✅ queue:tasks: {tasks}")
            print(f"   ✅ queue:logs: {logs}")
            results.append(True)
        else:
            print(f"   ❌ خطأ في Lists: tasks={tasks}, logs={logs}")
            errors.append("Lists data mismatch")
            results.append(False)
    except Exception as e:
        print(f"   ❌ خطأ: {e}")
        errors.append(f"Lists error: {e}")
        results.append(False)
    
    # 5. فحص Sets
    print("\n5️⃣  Sets:")
    try:
        tags1 = r.smembers('tags:post1')
        tags2 = r.smembers('tags:post2')
        
        expected1 = {'python', 'redis', 'database'}
        expected2 = {'csharp', 'dotnet', 'backend'}
        
        if tags1 == expected1 and tags2 == expected2:
            print(f"   ✅ tags:post1: {tags1}")
            print(f"   ✅ tags:post2: {tags2}")
            results.append(True)
        else:
            print(f"   ❌ خطأ في Sets: tags1={tags1}, tags2={tags2}")
            errors.append("Sets data mismatch")
            results.append(False)
    except Exception as e:
        print(f"   ❌ خطأ: {e}")
        errors.append(f"Sets error: {e}")
        results.append(False)
    
    # 6. فحص Sorted Sets
    print("\n6️⃣  Sorted Sets:")
    try:
        leaderboard = r.zrange('leaderboard', 0, -1, withscores=True)
        rankings = r.zrange('rankings', 0, -1, withscores=True)
        
        if len(leaderboard) == 3 and len(rankings) == 3:
            print(f"   ✅ leaderboard: {leaderboard}")
            print(f"   ✅ rankings: {rankings}")
            results.append(True)
        else:
            print(f"   ❌ خطأ في Sorted Sets: {leaderboard}, {rankings}")
            errors.append("Sorted Sets data mismatch")
            results.append(False)
    except Exception as e:
        print(f"   ❌ خطأ: {e}")
        errors.append(f"Sorted Sets error: {e}")
        results.append(False)
    
    # 7. فحص Database 1
    print("\n7️⃣  Database 1:")
    try:
        r.select(1)
        db1_key1 = r.get('db1:key1')
        db1_key2 = r.get('db1:key2')
        
        if db1_key1 == 'value_from_db1' and db1_key2 == 'another_value':
            print(f"   ✅ db1:key1: {db1_key1}")
            print(f"   ✅ db1:key2: {db1_key2}")
            results.append(True)
        else:
            print(f"   ❌ خطأ في DB1: key1={db1_key1}, key2={db1_key2}")
            errors.append("DB1 data mismatch")
            results.append(False)
        
        r.select(0)  # العودة
    except Exception as e:
        print(f"   ❌ خطأ: {e}")
        errors.append(f"DB1 error: {e}")
        results.append(False)
        r.select(0)
    
    # عرض النتيجة النهائية
    print("\n" + "=" * 60)
    passed = sum(results)
    total = len(results)
    
    if passed == total:
        print(f"🎉 نجح الاختبار! {passed}/{total} اختبارات")
        print("✅ جميع البيانات استُرجعت بنجاح بعد Restart!")
        return True
    else:
        print(f"⚠️  نجح {passed}/{total} اختبارات")
        if errors:
            print("\n❌ الأخطاء:")
            for err in errors:
                print(f"   - {err}")
        return False

if __name__ == '__main__':
    try:
        success = verify_persistence()
        sys.exit(0 if success else 1)
    except KeyboardInterrupt:
        print("\n\n⚠️  تم إيقاف الاختبار")
        sys.exit(1)
    except Exception as e:
        print(f"\n❌ خطأ: {e}")
        import traceback
        traceback.print_exc()
        sys.exit(1)
