## Pattern

Tracking visitors through a sequence of steps, where a step counts only if the steps before it came first in time.

## Key insight

Each step must come after the one before it in time. So check a visitor's path one step at a time: the first view, then the cart after that view, then the purchase after that cart. Count only the visitors who get through every step in order.

## Questions that lead there

1. In the example, which visitors reached the cart step? What is the reason for each one?
2. Pim has one view and nothing else. Why is Pim missing from the cart count?
3. Look at Nia. Which of her events count toward the purchase, and which do not?
4. If Nia had bought at 09:02, before her cart at 09:04, would that purchase count? Why or why not?
5. Suppose a visitor adds to the cart before they ever view the shop. Should that cart count?
6. When a visitor views the shop twice, how many times should they appear in the view count?
7. What are the three counts for the example, and which visitors make up each one?

## Traps

- **Counting every purchase.** They count every buy event, even one that comes before the cart. Ask: could a purchase come before the cart it depends on? Let them run `purchase-before-cart`.
- **Counting events.** They count events, not visitors, so a visitor who views three times fills three places. Ask: how many visitors are in the view count if one person views three times? Let them run `repeated-views`.
- **Skipping a step.** They count a purchase from a visitor who never added to the cart. Ask: which step does a visitor need before a purchase? Let them run `skipped-step`.
- **Equal times.** They accept an event in the same second as the one before it. Ask: does the statement say later, or not earlier? Let them run `same-second-tie`.

## Prerequisites

- Grouping rows and counting distinct values.
- Comparing timestamps stored as text with greater than.
- Joining a table to itself on a shared column.
- Dividing one count by another and rounding the result.
