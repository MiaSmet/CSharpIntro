# Bug Fix Assignment: Fox Valley FC Team Store

## The situation

You just joined the dev team at Fox Valley FC. The team store's order-entry app went live last week, and the store manager is already getting complaints. Your lead hands you the project with a short note:

> "We've got **three bug tickets** from the store. Customers are also confused by the size picker, so the manager wants a **UI change**. Fix them and document what you did."

## What the app does

- Enter a customer (name, optional email, club member checkbox)
- Pick a product, a size (clothing only), and a quantity, then **Add to Cart**
- Remove one item or clear the cart
- See the Order Summary: subtotal, member discount, shipping, 5.5% tax, total
- **Place Order** prints a receipt
- File > New Order resets everything

### Store rules (this is how it is *supposed* to work)

| Rule | Expected behavior |
|---|---|
| Quantity | Whole number, **1 or more** |
| Club member discount | **10% off** the subtotal |
| Shipping | **$7.99**, or **FREE** when the order (after discount) is **$75.00 or more** |
| Tax | **5.5%** of the order after the discount (shipping is not taxed) |
| Remove Selected | Removes **the item you selected**, and only that item |

## Part 1: Fix 3 reported bugs

The store manager sent over three support tickets. Each one describes what the cashier saw, not what's wrong in the code. That part is your job.

### Ticket #101: Bad quantities get into the cart
> "A cashier typed **0** for the quantity and it went into the cart as `0 x Home Jersey`. Another one typed **-2** by accident, and the customer's subtotal went **down**. If you type letters it gives an error, so why doesn't it catch these?"

### Ticket #102: Remove Selected removes the wrong thing
> "I had three items in the cart. I clicked the second one and hit **Remove Selected**, and the **first** one disappeared. When I selected the first item and tried to remove it, the whole app **crashed**."

### Ticket #103: Members aren't getting their discount
> "Club members are complaining. I check the **Club member (10% off)** box and the discount line always says **-$0.00**, no matter what's in the cart."

All three bugs are in `frmOrderForm.cs`.

### How to fix each one

1. **Reproduce it.** Make the bug happen yourself before you touch any code.
2. **Find the cause.** Set a **breakpoint** (F9) in the code that runs when the bug happens, then step through it (F10 to step over, F11 to step into). Hover over variables and expressions to see their actual values.
3. **Fix it** with the smallest change that solves the problem.
4. **Confirm it.** Repeat the steps from the ticket and check the result against the store rules above. Make sure you didn't break anything else.

For **each ticket**, fill in a fix report:

| | |
|---|---|
| **Ticket #** | |
| **Cause** (method and line) | |
| **Why it happened** (explain in your own words) | |
| **Fix** (code before and after) | |
| **How you confirmed the fix** | |

## Part 2: UI change

**Request from the store manager:**

> "Customers miss the size dropdown and end up ordering the wrong size. Replace it with **radio buttons** so all the sizes are visible at once."

Requirements:
1. Remove the Size ComboBox (`cboSize`) and its label.
2. Add a GroupBox titled **Size** containing four RadioButtons: **S, M, L, XL**. Use good names (`rdoSmall`, etc.).
3. **M** is selected by default.
4. The size GroupBox is **disabled** when the product has no sizes (scarf, beanie, ball, bottle), just like the ComboBox was.
5. The size shown in the cart and on the receipt still comes out right.
6. File > New Order sets the size back to M.
7. The layout stays neat: aligned, nothing overlapping, tab order makes sense.

Hint: after you delete `cboSize`, build the project. The error list will show you every line of code that still uses it.

## What to turn in

1. A video review of the bugs and fix explaining it.
