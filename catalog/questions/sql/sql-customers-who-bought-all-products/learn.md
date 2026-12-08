## Pattern

Finding the groups that contain every member of a set. Here the set is the catalogue, and each group is one patron.

## Key insight

A patron qualifies when the distinct catalogue items they bought match the whole catalogue. A repeat must count once, and an item outside the catalogue must not count at all. Then compare one number with the size of the catalogue.

## Questions that lead there

1. In the example, which patrons bought all three catalogue items? How many distinct items did Tom buy?
2. Suppose Tom had bought Muffin twice. Would the number of items he bought change?
3. Suppose a purchase names an item code that the catalogue does not list. Should that purchase add to the number?
4. Where does the number you compare against come from, and what does it hold?
5. Vic bought only one item. Which step of your method removes him, and why?
6. If you group the purchases by patron, what does each group hold? Which of those groups should be kept?
7. What should come back when the catalogue is empty? Does your query give that?

## Traps

- **Counting every purchase.** They count the purchase rows of each patron. Ask: If a patron buys one item three times, how many items has that patron bought? Let them run `repeated-purchase`.
- **Counting items outside the catalogue.** They count every item code bought, listed or not. Ask: Does an item the cafe no longer sells help a patron finish the catalogue? Let them run `off-catalogue-item`.
- **Expecting a row when nobody qualifies.** They assume some patron must match. Ask: If every patron is one item short, what should the answer contain? Let them run `no-match`.

## Prerequisites

- Grouping rows and counting them with COUNT.
- Joining one table to another on a shared key.
- Telling a distinct count apart from a count of rows.
