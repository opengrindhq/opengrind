## Pattern

Adding up units for each product within a date window, then keeping the products whose total passes a limit.

## Key insight

The limit applies to each product's total for February, not to single sales. February runs through the whole of 29 February, including any time of day. Add up first, then test the total.

## Questions that lead there

1. In the example, which products should come back? Pick one and say which sales make up its total.
2. Thyme Pot has three sales of 30 in February. Does any single sale reach the limit? What is its total, and how does that compare with the limit?
3. Fern Hanging has sales in January, February and March. Which of those sales count, and how can the date tell you?
4. A sale is at 15:00 on 29 February. Is it still in February? How does its date text compare with the text 2020-02-29 on its own?
5. What is the first moment that is no longer in February, and how could a test use it?
6. Once each product has its February total, which test checks the limit, and what does that test compare?
7. Rose Bush sells exactly the limit in February. Which comparison keeps it, and which one drops it?

## Traps

- **Limit on single sales.** They keep only sales of at least the limit before adding up. Ask: "Clover Pot sold 40, 40 and 30 in February. Does any one sale reach the limit, and is Clover Pot still returned?" Run `combined-small-orders`.
- **Last day cut short.** They end February at a date equal to 29 February. Ask: "A sale is at 15:00 on the last day of February. Does that sale's text come before or after the text 2020-02-29?" Run `boundary-day`.
- **Other months counted.** They total each product over all dates. Ask: "Ash Tray sold 150 in January. Should January be in the February total?" Run `other-months-excluded`.
- **Strict limit.** They use greater-than where the rule needs at-least. Ask: "Hops Bine reaches exactly the limit in February. Should it be listed?" Run `mixed-february`.

## Prerequisites

- Joining two tables on a shared id.
- Adding up a column for each product.
- Filtering rows with a date range on text values.
- Testing a total after it has been added up.
