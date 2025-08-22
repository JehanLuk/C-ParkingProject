# Parking System - C# Console App

## 🇺🇸 English

This project is a simple parking management system built with **C#**.  
It allows users to register, list and remove vehicles while calculating the parking fee based on the initial price and the hourly rate.

---

### 🚗 Features
- Add a vehicle plate (validated against the **Mercosur format**: `ABC1D23`).
- Remove a vehicle and calculate the total cost based on time parked.
- List all registered vehicles.
- Console-based menu with simple navigation.

---

### 🛠️ How it works
1. When starting the program, you are asked to enter:
   - **Initial price** (base fee when a vehicle enters the parking lot).
   - **Price per hour** (extra cost per parked hour).

2. A menu will be displayed with the following options:
   - `1` → Register Vehicle  
   - `2` → Remove Vehicle (asks how many hours it stayed and calculates fee)  
   - `3` → Show all Vehicles  
   - `4` → Exit  

3. Plates must follow the **Mercosur format**:  
   - 3 letters, 1 digit, 1 letter, 2 digits  
   - Example: `ABC1D23`

---

### 🖥️ Example run

```c#
Add a initial price:
10
Add a price by hour:
5

1. Register Vehicle
2. Remove Vehicle
3. List Vehicle
4. Close
Option: 1
Add the vehicle plate: ABC1D23
Vehicle registered!
Press any key to continue
```

## ✅ Requirements 
- .NET 6.0 or higher 
- C# compiler (included with .NET SDK)