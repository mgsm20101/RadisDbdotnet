namespace RadisDB.Core.Interfaces;

/// <summary>
/// خدمة حفظ البيانات على القرص
/// </summary>
public interface IPersistenceService
{
    /// <summary>
    /// حفظ snapshot لجميع قواعد البيانات
    /// </summary>
    Task SaveSnapshotAsync(CancellationToken ct = default);
    
    /// <summary>
    /// استرجاع البيانات من snapshot
    /// </summary>
    Task LoadSnapshotAsync(CancellationToken ct = default);
    
    /// <summary>
    /// بدء عملية الحفظ التلقائي في الخلفية
    /// </summary>
    Task StartAutoSaveAsync(CancellationToken ct = default);
    
    /// <summary>
    /// إيقاف عملية الحفظ التلقائي
    /// </summary>
    Task StopAutoSaveAsync();
    
    /// <summary>
    /// هل الـ persistence مفعّل؟
    /// </summary>
    bool IsEnabled { get; }
}
