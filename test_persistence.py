"""
اختبار شامل لـ Persistence و Auto-Recovery
"""
import redis
import time
import sys

def test_persistence():
    print("=" * 60)
    print("اختبار Snapshot Persistence و Auto-Recovery")
    print("=" * 60)
    
    # الاتصال بالسيرفر
    r = redis.Redis(host='localhost', port=6379, password='testpass', decode_responses=True)
    
    try:
        # اختبار الاتصال
        r.ping()
        print("✅ الاتصال بالسيرفر ناجح\n")
    except Exception as e:
        print(f"❌ فشل الاتصال: {e}")
        return
    
    # تنظيف البيانات القديمة
    print("🧹 تنظيف البيانات القديمة...")
    r.flushall()
    
    # 1. إضافة بيانات متنوعة
    print("\n📝 إضافة بيانات اختبارية:")
    print("-" * 60)
    
    # Strings عادية
    r.set('user:1', 'Ahmed')
    r.set('user:2', 'Mohamed')
    r.set('user:3', 'Sara')
    print("✅ أضيفت 3 strings عادية")
    
    # Strings مع TTL
    r.setex('session:1', 300, 'session_data_1')  # 5 دقائق
    r.setex('session:2', 600, 'session_data_2')  # 10 دقائق
    print("✅ أضيفت 2 strings مع TTL")
    
    # Hashes
    r.hset('product:1', mapping={'name': 'Laptop', 'price': '5000', 'stock': '10'})
    r.hset('product:2', mapping={'name': 'Mouse', 'price': '100', 'stock': '50'})
    print("✅ أضيفت 2 hashes")
    
    # Lists
    r.rpush('queue:tasks', 'task1', 'task2', 'task3')
    r.rpush('queue:logs', 'log1', 'log2')
    print("✅ أضيفت 2 lists")
    
    # Sets
    r.sadd('tags:post1', 'python', 'redis', 'database')
    r.sadd('tags:post2', 'csharp', 'dotnet', 'backend')
    print("✅ أضيفت 2 sets")
    
    # Sorted Sets
    r.zadd('leaderboard', {'player1': 100, 'player2': 200, 'player3': 150})
    r.zadd('rankings', {'team1': 85, 'team2': 90, 'team3': 75})
    print("✅ أضيفت 2 sorted sets")
    
    # اختبار database مختلفة
    r.select(1)
    r.set('db1:key1', 'value_from_db1')
    r.set('db1:key2', 'another_value')
    print("✅ أضيفت بيانات في database 1")
    
    r.select(0)  # العودة لـ database 0
    
    # عرض ملخص البيانات
    print("\n📊 ملخص البيانات المضافة:")
    print("-" * 60)
    r.select(0)
    db0_keys = len(r.keys('*'))
    print(f"Database 0: {db0_keys} keys")
    
    r.select(1)
    db1_keys = len(r.keys('*'))
    print(f"Database 1: {db1_keys} keys")
    
    r.select(0)
    print(f"\nإجمالي: {db0_keys + db1_keys} keys في databases مختلفة")
    
    # عرض TTL للـ sessions
    print("\n⏱️  أوقات انتهاء الصلاحية:")
    print("-" * 60)
    ttl1 = r.ttl('session:1')
    ttl2 = r.ttl('session:2')
    print(f"session:1 TTL: {ttl1} ثانية")
    print(f"session:2 TTL: {ttl2} ثانية")
    
    print("\n" + "=" * 60)
    print("✅ تم إضافة جميع البيانات بنجاح!")
    print("=" * 60)
    
    print("\n📌 الآن:")
    print("1. أوقف السيرفر (Ctrl+C في terminal السيرفر)")
    print("2. انتظر 2-3 ثواني")
    print("3. شغّل السيرفر مرة أخرى")
    print("4. شغّل: python verify_persistence.py")
    print("\nأو اضغط Enter للمتابعة إلى التحقق التلقائي...")
    input()

if __name__ == '__main__':
    try:
        test_persistence()
    except KeyboardInterrupt:
        print("\n\n⚠️  تم إيقاف الاختبار")
    except Exception as e:
        print(f"\n❌ خطأ: {e}")
        import traceback
        traceback.print_exc()
