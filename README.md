# ArSoM Address Book

**A password-protected address book application built with C# WinForms and Microsoft Access database. Supports full CRUD (Create, Read, Update, Delete) operations with a searchable interface.**

## Features

- **Password Protection**: Login form with password validation before accessing the address book
- **Add Records**: Insert new contacts with name and description
- **Search Records**: Find contacts by name using LIKE queries
- **Update Records**: View and edit existing contact descriptions
- **Display Records**: Select found contacts to view details
- **Microsoft Access Backend**: Data stored in an encrypted MDB database (Jet 4.0 OLEDB)

## Project Structure

```
arsom-address-book/
├── ArSoM.sln
├── ArSoM/
│   ├── Form1.cs              # Login form (Giris)
│   ├── Form1.Designer.cs     
│   ├── ArSoM.cs              # Main menu form (ArSoMet)
│   ├── ArSoM.Designer.cs
│   ├── YeniKayit.cs          # Add new record form
│   ├── YeniKayit.Designer.cs
│   ├── Bul.cs                # Search/display records form
│   ├── Bul.Designer.cs
│   ├── Guncelle.cs            # Update record form
│   ├── Guncelle.Designer.cs
│   ├── Program.cs            # Application entry point
│   └── Properties/
│       ├── AssemblyInfo.cs
│       ├── Resources.Designer.cs
│       └── Settings.Designer.cs
└── README.md
```

## Application Flow

```mermaid
flowchart TD
    A[Login Screen] --> B{"Correct Password?"}
    B -->|Yes| C[Main Menu]
    B -->|No| A
    
    C --> D[Add New Record]
    C --> E[Search Records]
    C --> F[Update Records]
    
    D --> G["Enter Name + Description"]
    G --> H[INSERT INTO ArSoM]
    H --> I["Success/Failure Message"]
    I --> C
    
    E --> J[Enter search name]
    J --> K["SELECT * WHERE isim LIKE %name%"]
    K --> L[Results in ComboBox]
    L --> M[Select a contact]
    M --> N[Display description]
    N --> C
    
    F --> O[Enter search name]
    O --> P["SELECT * WHERE isim LIKE %name%"]
    P --> Q[Select contact to edit]
    Q --> R[Show current description]
    R --> S[Edit description]
    S --> T["UPDATE ArSoM SET aciklama=..."]
    T --> U["Success/Failure Message"]
    U --> C
```

## Forms Overview

### Login (Giris)
- Simple password-protected entry point
- Password: `arkadaşsorgula` (Turkish: "friend query")
- Opens main menu on success

### Main Menu (ArSoMet)
Central hub with three buttons:
- **Yeni Kayıt** (New Record) — opens YeniKayit form
- **Güncelle** (Update) — opens Guncelle form
- **Bul** (Find) — opens Bul form

### Add New Record (YeniKayit)
- Fields: Name (isim) and Description (aciklama)
- Inserts into Access database via `INSERT INTO ArSoM`
- Handles duplicate name errors gracefully

### Search Records (Bul)
- Search by name using `SELECT ... WHERE isim LIKE '%query%'`
- Results populate a ComboBox
- Selecting a contact shows its description in a RichTextBox

### Update Records (Guncelle)
- Search and select a contact
- View current description
- Edit and save via `UPDATE ArSoM SET aciklama=...`

## Database Schema

```mermaid
erDiagram
    ArSoM {
        int ID PK
        string isim "Name (unique)"
        string aciklama "Description"
    }
```

The database (`ArSoM.mdb`) is a Microsoft Access file protected with the password `arkadaşsorgula`, using the Jet 4.0 OLEDB provider.

### Connection String
```
Provider=Microsoft.Jet.OLEDB.4.0;
Jet OLEDB:Database Password="arkadaşsorgula";
Data Source=./ArSoM.mdb
```

### Sample Queries

| Operation | SQL |
|---|---|
| Search | `SELECT * FROM ArSoM WHERE isim LIKE '%query%'` |
| Get by exact name | `SELECT * FROM ArSoM WHERE isim = 'exact_name'` |
| Insert | `INSERT INTO ArSoM (isim, aciklama) VALUES ('name', 'description')` |
| Update | `UPDATE ArSoM SET aciklama='new_desc' WHERE isim='name'` |

## How to Use

1. Run the application
2. Enter password: `arkadaşsorgula`
3. From the main menu:
   - **New Record**: Enter a name and description, click "Ekle" (Add)
   - **Find**: Type a name to search, select from results to view details
   - **Update**: Search for a name, edit the description, click "Güncelle" (Update)

## Building

Open `ArSoM.sln` in Visual Studio 2008+ (retarget .NET Framework if needed) and build. Requires the Microsoft Access Database Engine (Jet 4.0) for database connectivity.
