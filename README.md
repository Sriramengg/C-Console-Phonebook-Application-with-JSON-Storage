# 📱 Phonebook Application (C#)

A simple and efficient **console-based phonebook application** developed using C#. This application allows users to manage contacts with features like adding, viewing, searching, editing, and deleting contacts. All data is stored persistently using a JSON file.

---

## 🚀 Features

* ➕ Add new contacts
* 📋 View all contacts
* 🔍 Search contacts (by name or phone number)
* ✏️ Edit existing contacts
* ❌ Delete contacts
* 💾 Automatic data saving using JSON

---

## 🛠️ Technologies Used

* C#
* .NET (Console Application)
* System.Text.Json for data serialization
* File handling for persistent storage

---

## 📂 Project Structure

```
📁 contactsapp
 ├── Program.cs
 ├── contacts.json (auto-generated)
 ├── bin
 ├── obj
```

---

## ▶️ How to Run

1. Clone the repository:

   ```
   git clone https://github.com/your-username/phonebook-app.git
   ```

2. Navigate to the project folder:

   ```
   cd contactsappapp
   ```

3. Run the application:

   ```
   dotnet run
   ```

---

## 💡 Usage

* On running, a menu will be displayed.
* Enter the number corresponding to the action you want to perform.
* Follow on-screen instructions.

---

## 📌 Example Menu

```
1. Add New Contact
2. View Contacts
3. Search Contact
4. Edit Contact
5. Delete Contact
6. Exit
```

---

## 📦 Data Storage

* Contacts are saved in a file named `contacts.json`
* Data persists even after closing the application

---

## 🔮 Future Improvements

* Input validation (avoid crashes on invalid input)
* Better UI formatting
* Search with multiple results
* Sorting contacts
* GUI version (Windows Forms / WPF)

---

## 🤝 Contributing

Feel free to fork this repository and submit pull requests.

---

## 📜 License

This project is open-source and available under the MIT License.
