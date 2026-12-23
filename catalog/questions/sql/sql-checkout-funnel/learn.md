## Pattern

A funnel: counting how many people get through a sequence of steps, where a step counts only if it comes after the step before it.

## Key insight

Each step is measured from the one before it, so find them in a chain. Take each visitor's first view, then the first cart after that view, then the first purchase after that cart. Picking the three times separately and comparing them afterwards loses a visitor whose early cart hides a later, valid one.

## Questions that lead there

1. Read Bo's events in time order. How far does Bo get, and which event does not count? (picture: visits)
2. Cleo added to the cart before viewing. Does Cleo still reach the cart step, and through which event? (picture: visits)
3. Suppose we count the visitors who have each kind of event. Which two visitors are counted at a step they never reached? (picture: alone)
4. Now we compare each visitor's earliest times. Who is judged wrongly, and which event did we throw away? (picture: first-times)
5. What has to be known before we can choose the right cart? So which step do we find first? (picture: first-views)
6. Ama has two view events. Which time do we keep, and could dropping the other one ever lose a visitor? (picture: first-views)
7. Each cart event now sits beside its visitor's view time. Which carts fail the test, and why does Dev's fail? (picture: carts-after)
8. When should we pick the earliest cart: before the time test or after it? (picture: carts-after)
9. What should the purchase be compared with, and which visitors should that search start from? (picture: buys-after)
10. We now have three results. What in each one gives the users of its step? (picture: count-rows)
11. On a day when nobody buys, what should the buy row show? What does grouping by step give? (picture: empty-step)
12. The conversion needs the count from the row above. How do we bring it onto the same row, and what does the first row get? (picture: share)
13. What does the database give for the two counts divided as they are, and how do we keep the fraction? (picture: share)

## Traps

- **Ignoring the order.** They count everyone who has each kind of event, so a purchase before the cart counts. Ask: "Does the purchase have to come after the cart?" Let them run `purchase-before-cart`.
- **Picking the earliest times too soon.** They keep each visitor's earliest view, cart and purchase, then compare. Ask: "If a visitor added before viewing and again after it, which cart does your query look at?" Let them run `early-cart-then-again`.
- **Counting events.** Every view starts its own path, so a visitor who views three times counts three times. Ask: "How many visitors are in the view count if one person views three times?" Let them run `repeated-views`.
- **Skipping a step.** They look for the purchase after the view and never ask for a cart. Ask: "Which step does a purchase need before it counts?" Let them run `skipped-step`.
- **Accepting equal times.** They let an event in the same second as the step before it count. Ask: "Does the statement say later, or not earlier?" Let them run `same-second-tie`.
- **Losing an empty step.** They group the reached steps and count, so a step nobody reached has no row. Ask: "How many rows should come back when nobody buys?" Let them run `same-second-tie`.

## Prerequisites

- Grouping rows and taking the smallest value in each group.
- Joining a result back to the table it came from, with more than one condition.
- Comparing times stored as text, which works when every part has a fixed width.
- Naming a query's result with `WITH` and using it in the next one.
- NULL, and reading a value from the row before with a window function.
