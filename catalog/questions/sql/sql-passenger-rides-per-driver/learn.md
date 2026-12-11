## Pattern

Counting, for each member of one set, how often they show up in a second role.

## Key insight

First decide who is in the answer: every member who drove, each once. Then count passenger lifts per member on their own. Put the two together so that every driver stays, and a driver with no passenger lifts shows a real 0. Count first, so a busy driver's count cannot grow.

## Questions that lead there

1. In the example, which members drove at least once? Write that list down, with each member once.
2. Member 12 sat in two lifts. Why is 12 not in the answer?
3. Member 4 drove three lifts. How many lifts did 4 sit in, and what should the answer show for 4?
4. If you match each lift 4 drove against the lifts 4 sat in, how many rows do you get for 4? And for a member who drove three times and sat twice?
5. Could you count the passenger lifts for every member first, before you think about drivers at all?
6. Once you have that count, how do you attach it to the driver list so that nobody on the list is lost?
7. When a driver has no count to attach, what value comes out, and how do you turn it into 0?

## Traps

- **Matching lifts to lifts.** They join each lift a member drove to each lift that member sat in, then count. Ask: "A member drove four lifts and sat in three. How many rows does that make?" Let them run `many-rides-both-roles`.
- **Losing drivers who never sat.** A plain match drops them, or counting every row after keeping them gives 1. Ask: "Member 4 sat in nothing. What does your count say for 4?" Let them run `driver-never-passenger`.
- **Leaving out self-lifts.** They skip a lift where the driver is also the passenger. Ask: "The statement counts that lift. Does your query?" Let them run `self-ride`.
- **Listing passengers who never drove.** They group by passenger and return everyone. Ask: "Is member 12 a driver?" Let them run `passenger-never-driver`.

## Prerequisites

- Grouping rows and counting them per group.
- Keeping every row of one side when combining two result sets.
- Knowing that a missing match gives an empty value, not 0.
