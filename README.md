
# Local Sales & Inventory Pro

نظام إدارة مبيعات ومخزون احترافي باللغة العربية

## المميزات

✅ واجهة عربية كاملة بخط Cairo الحديث  
✅ دعم كامل للاتجاه من اليمين لليسار (RTL)  
✅ تصميم حديث بأسلوب Fluent Design  
✅ يعمل بدون اتصال إنترنت (Offline)  
✅ قاعدة بيانات محلية SQLite  
✅ نمط MVVM للتطوير المنظم  
✅ دعم الوضع الليلي والنهاري  
✅ نسخ احتياطي تلقائي  

## التقنيات المستخدمة

- .NET 8
- .NET MAUI
- SQLite + Entity Framework Core
- CommunityToolkit.MVVM
- LiveCharts2 للرسوم البيانية
- MAUI Community Toolkit

## البناء والتشغيل

### المتطلبات

- .NET 8 SDK
- Visual Studio 2022 أو JetBrains Rider

### التشغيل

```bash
dotnet restore
dotnet build
dotnet run
```

## الهيكل التنظيمي

```
LocalSalesInventoryPro/
├── Models/           # نماذج البيانات
├── ViewModels/       # المنطق البرمجي
├── Views/            # الواجهات
├── Services/         # الخدمات
└── Resources/        # الموارد (خطوط، أيقونات)
```

## الخطوط العربية

التطبيق يستخدم خط Cairo الحديث لدعم اللغة العربية بشكل احترافي.

## الترخيص

MIT License
