# ERP System (Inventory & Purchase Management)

A backend ERP (Enterprise Resource Planning) system designed to manage products, suppliers, purchase orders, and company financial transactions.

This system simulates a real-world business workflow where a manager controls inventory, approves orders, and tracks company expenses.

---

##  Features

###  Product Management

* Create, update, delete products
* Track stock quantity
* Unique SKU validation

---

###  Supplier Management

* Manage suppliers
* One supplier can have multiple purchase orders

---

###  Purchase Orders

* Create purchase orders with multiple items
* Each order contains:

  * Supplier
  * List of products
  * Quantities
  * Total amount
* Order statuses:

  * `Pending`
  * `Approved`
  * `Cancelled`

---
###  Order Approval Logic (Core ERP Feature)

When a purchase order is approved:

*  Product stock is increased
*  Money is deducted from company account
*  Financial transaction is created
*  Order status changes to **Approved**

---

### Cancel Order

* Only allowed when order is `Pending`
* Changes status to `Cancelled`
* No stock or financial changes applied

---

###  Company Accounts

* Represents company balance
* Used when approving orders
* Prevents approval if balance is insufficient

---

###  Transactions

* Automatically created after order approval
* Stores:

  * Order reference
  * Company account
  * Amount
  * Date
* Acts as financial history (audit trail)

---

##  Business Logic Overview

```
Create Order → Pending
        ↓
Approve Order →
    ✔ Increase stock
    ✔ Deduct money
    ✔ Create transaction
    ✔ Mark as Approved
```

---

##  Architecture

* ASP.NET Core Web API
* Entity Framework Core
* Repository + Unit of Work pattern
* DTO-based data transfer
* Clean separation:

  * API Layer
  * Business Logic Layer
  * Data Access Layer

---

##  Technologies

* C#
* ASP.NET Core
* Entity Framework Core
* MSSQL

---

##  Key Entities

* `Product`
* `Supplier`
* `PurchaseOrder`
* `PurchaseOrderItem`
* `CompanyAccount`
* `Transaction`

---

##  Relationships

* One Supplier → Many PurchaseOrders
* One PurchaseOrder → Many Items
* One Product → Many OrderItems
* One CompanyAccount → Many Transactions

---

##  Purpose

This project demonstrates:

* Real ERP business workflow
* Inventory management logic
* Financial transaction handling
* Clean backend architecture

---

##  Notes

This system is designed as an internal manager tool.
Authentication (JWT) can be added if multi-user support is required.

---

##  Future Improvements

* Role-based authentication (Admin / Manager)
* Dashboard & analytics
* Multi-currency support
* Payment integrations

---

## Author

Misha Avagyan
C# / .NET Backend Developer
