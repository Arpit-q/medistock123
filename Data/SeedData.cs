using MedicalInventorySystem.Models;

namespace MedicalInventorySystem.Data;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        if (context.Medicines.Any()) return;

        var data = new (string Name,string Category,string Batch,int Qty,decimal Price,string Mfg,string Exp,string Supplier)[]
        {
            ("Paracetamol 500mg","Tablet","PCM1001",120,25,"2025-02-01","2027-02-01","Cipla"),
            ("Paracetamol 650mg","Tablet","PCM1002",85,32,"2025-03-01","2027-03-01","Cipla"),
            ("Ibuprofen 400mg","Tablet","IBU1001",70,45,"2025-01-15","2027-01-15","Abbott"),
            ("Amoxicillin 500mg","Capsule","AMX1001",55,68,"2025-04-10","2027-04-10","Alkem"),
            ("Azithromycin 500mg","Tablet","AZI1001",40,92,"2025-05-12","2027-05-12","Cipla"),
            ("Cetirizine 10mg","Tablet","CET1001",100,20,"2025-02-20","2027-02-20","Dr. Reddy's"),
            ("Pantoprazole 40mg","Tablet","PAN1001",95,55,"2025-06-01","2027-06-01","Sun Pharma"),
            ("Omeprazole 20mg","Capsule","OME1001",88,40,"2025-03-14","2027-03-14","Zydus"),
            ("Metformin 500mg","Tablet","MET1001",75,30,"2025-07-05","2027-07-05","USV"),
            ("Amlodipine 5mg","Tablet","AML1001",65,28,"2025-08-12","2027-08-12","Torrent Pharma"),
            ("Atorvastatin 10mg","Tablet","ATO1001",60,34,"2025-05-03","2027-05-03","Lupin"),
            ("Losartan 50mg","Tablet","LOS1001",72,38,"2025-06-18","2027-06-18","Cipla"),
            ("Levocetirizine 5mg","Tablet","LEV1001",45,24,"2025-07-25","2027-07-25","Mankind"),
            ("ORS Sachet","Powder","ORS1001",150,18,"2025-09-01","2027-09-01","Cipla"),
            ("Vitamin C 500mg","Tablet","VIT1001",110,60,"2025-10-10","2027-10-10","Abbott"),
            ("Calcium + D3","Tablet","CAL1001",90,72,"2025-01-20","2027-01-20","Mankind"),
            ("Multivitamin","Tablet","MUL1001",130,95,"2025-03-01","2027-03-01","Himalaya"),
            ("Cough Syrup","Syrup","COU1001",9,85,"2025-11-05","2027-11-05","Himalaya"),
            ("Antacid Suspension","Syrup","ANT1001",35,75,"2025-04-15","2027-04-15","Abbott"),
            ("Loratadine 10mg","Tablet","LOR1001",50,33,"2025-05-20","2027-05-20","Cipla"),
            ("Diclofenac 50mg","Tablet","DIC1001",42,27,"2025-02-10","2027-02-10","Novartis"),
            ("Domperidone 10mg","Tablet","DOM1001",30,22,"2025-07-09","2027-07-09","Cipla"),
            ("Ondansetron 4mg","Tablet","OND1001",28,44,"2025-08-02","2027-08-02","Sun Pharma"),
            ("Salbutamol Inhaler","Inhaler","SAL1001",18,120,"2025-09-08","2027-09-08","Cipla"),
            ("Insulin Regular","Injection","INS1001",7,220,"2026-01-15","2027-01-15","Novo Nordisk"),
            ("Insulin Glargine","Injection","INS1002",4,480,"2026-02-15","2027-02-15","Sanofi"),
            ("Cefixime 200mg","Tablet","CEF1001",32,80,"2025-04-25","2027-04-25","Lupin"),
            ("Doxycycline 100mg","Capsule","DOX1001",27,52,"2025-06-06","2027-06-06","Mankind"),
            ("Montelukast 10mg","Tablet","MON1001",39,65,"2025-03-22","2027-03-22","Cipla"),
            ("Folic Acid 5mg","Tablet","FOL1001",48,18,"2025-05-11","2027-05-11","Mankind"),
            ("Iron + Folic Acid","Tablet","IRO1001",11,35,"2025-07-17","2027-07-17","Abbott"),
            ("B-Complex","Capsule","BCO1001",58,42,"2025-08-19","2027-08-19","Mankind"),
            ("Zinc 50mg","Tablet","ZIN1001",70,30,"2025-10-05","2027-10-05","Cipla"),
            ("Mupirocin Ointment","Ointment","MUP1001",16,110,"2026-01-05","2026-12-20","GSK"),
            ("Clotrimazole Cream","Cream","CLO1001",23,75,"2025-10-20","2027-10-20","GSK"),
            ("Povidone Iodine","Solution","POV1001",19,90,"2026-01-12","2027-01-12","Win-Medicare"),
            ("Hydrogen Peroxide","Solution","HYP1001",10,35,"2026-01-25","2027-01-25","Reckitt"),
            ("ORS Apple Flavour","Powder","ORS1002",80,20,"2025-09-18","2027-09-18","Cipla"),
            ("Lactulose Syrup","Syrup","LAC1001",14,125,"2026-02-02","2027-02-02","Abbott"),
            ("Cholecalciferol 60000IU","Capsule","CHO1001",34,90,"2025-12-01","2026-12-01","Mankind"),
            ("Aspirin 75mg","Tablet","ASP1001",25,18,"2026-01-18","2027-01-18","Bayer"),
            ("Clopidogrel 75mg","Tablet","CLO1002",20,58,"2025-11-20","2027-11-20","Sun Pharma"),
            ("Enalapril 5mg","Tablet","ENA1001",17,29,"2025-12-15","2027-12-15","Torrent Pharma"),
            ("Hydrochlorothiazide 25mg","Tablet","HCT1001",22,31,"2025-10-25","2027-10-25","Cipla"),
            ("Glimepiride 2mg","Tablet","GLI1001",12,36,"2026-01-02","2027-01-02","Dr. Reddy's"),
            ("Naproxen 250mg","Tablet","NAP1001",8,48,"2025-10-02","2026-10-15","Alembic"),
            ("Ranitidine 150mg","Tablet","RAN1001",0,22,"2025-01-10","2026-09-10","Zydus"),
            ("Loperamide 2mg","Capsule","LOP1001",6,40,"2026-01-10","2027-01-10","Janssen"),
            ("Electral Powder","Powder","ELE1001",60,30,"2025-08-10","2027-08-10","FDC"),
            ("Lidocaine Gel","Gel","LID1001",9,135,"2025-12-05","2026-11-10","Neon"),
        };

        var medicines = data.Select(x => new Medicine
        {
            Name = x.Name,
            Category = x.Category,
            BatchNumber = x.Batch,
            Quantity = x.Qty,
            Price = x.Price,
            ManufacturingDate = DateTime.Parse(x.Mfg),
            ExpiryDate = DateTime.Parse(x.Exp),
            Supplier = x.Supplier
        });

        context.Medicines.AddRange(medicines);
        context.SaveChanges();
    }
}
