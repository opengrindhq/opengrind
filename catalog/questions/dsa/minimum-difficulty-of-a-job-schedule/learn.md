## Pattern

Cut a sequence into a fixed number of consecutive pieces. Each piece costs its largest item, and the total cost should be as small as possible.

## Key insight

The cheapest way to finish a prefix of the jobs over some days only depends on the cheapest ways to finish shorter prefixes over one fewer day. So each day can be built on the answers for the day before it.

## Questions that lead there

1. How many ways are there to place the day ends? Is trying each one practical with 300 jobs?
2. Suppose you know the cheapest schedule for the first few jobs over one fewer day. What does adding one more day cost?
3. For the last day, which jobs does it cover? Does its cost depend on where its run starts?
4. Where do you keep the answers you have already worked out?
5. What must you check before the answer when there are fewer jobs than days?

## Traps

- **Cutting by size.** Ask: "Does a run of equal length stay cheap when the hard jobs land on one day?" Let them run `rising`.
- **Cutting at the biggest jump.** Ask: "Does cutting next to the biggest jump lower the hardest job of each day?" Let them run `falling`.
- **Allowing an empty day.** Ask: "Can a day cost nothing here?" Let them run `pair`.

## Prerequisites

- Arrays and running maximums.
- Recursion, and why repeated subproblems are worth remembering.
