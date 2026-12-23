## Pattern

Keep rows, in a fixed order, while a total that grows row by row stays within a limit.

## Key insight

A rider boards when everyone up to and including that rider fits, so each row needs its own sum in line order. Weights are above zero, so that sum only grows. Once it passes the limit it stays over, and a plain filter does the work of "boarding stops". The last row it keeps is the answer.

## Questions that lead there

1. No rider alone is near the limit. So why can't everyone board? (picture: queue)
2. Test each rider's own weight against the limit. Who passes, and who would you return? What did the test never look at? (picture: alone)
3. We want a sum beside every rider without losing a row. If the sum adds the whole line each time, what does each rider get? (picture: sums)
4. What has to be said inside `OVER` so that each sum stops at its own rider? (picture: sums)
5. Which weights go into Pell's sum? What does Quin add to it? (picture: parts)
6. The sum is made after `WHERE` has run. Where can the filter go instead? (picture: cut)
7. Rhea is light. Why can Rhea's sum never come back under the limit after Quin? (picture: cut)
8. The filter leaves three riders. How do you get the last one in line? (picture: cut)
9. A rider brings the total to exactly the limit. Which comparison keeps that rider? (picture: edge)
10. The first rider alone is over the limit. How many rows pass the filter? (picture: nobody)

## Traps

- **Testing each rider alone.** The filter reads `weight_kg`, so a light rider at the end of the line is returned. Ask: "Dov is too heavy and is first in line. Can Eli board behind Dov?" Let them run `first-too-heavy`.
- **Leaving the limit out.** The filter uses `<`, so a rider who fills the bus exactly is dropped. Ask: "What does the bus hold once Ben is on, and is that allowed?" Let them run `exact-limit-hit`.
- **Letting a light rider on after the stop.** The candidate skips the rider who doesn't fit and tries the next one. Ask: "Max doesn't fit. Does Nan get a turn?" Let them run `running-total-skip`.
- **Expecting someone to be cut.** The candidate looks for the first rider over the limit and steps back one. Ask: "If nobody goes over, who is one before that?" Let them run `everyone-fits`.

## Prerequisites

- Filtering rows with `WHERE`.
- Sorting rows, and keeping the first with `LIMIT`.
- What `SUM` does to a table.
- Reading a query that starts with `WITH`.
