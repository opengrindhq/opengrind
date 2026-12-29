## Pattern

Cut a list into pieces, one piece at a time. Keep the least total for every beginning of the list, and group the starts that behave the same.

## Key insight

As a piece grows, its AND can only lose ones, so there are few different ANDs. Starts with the same AND stay equal, and only the cheapest one is needed.

## Questions that lead there

1. Show `question`. Where could the first piece stop and still match its target?
2. Which of those stops is the cheapest? What happens to the rest of the list if you take it?
3. Say the second piece starts at position 3. What do you need to know about the numbers before it?
4. If you store that for every beginning of the list, what is the total when a piece runs from one start to one end?
5. Show `every-start`, then step through it. Which starts match the target? Which of them was paid the least?
6. How many pairs of start and end are there for 10,000 numbers?
7. Look down one column of that grid. What do you notice about the ANDs?
8. When a number is ANDed into a value, what can happen to its ones?
9. Show `same-and`, then step through it. Two starts have the same AND now. Can a later number make them differ?
10. So which of the equal starts do you keep?
11. Show `grouped`, then step through it. At each number, which entries merge, does a new one start, and can the piece end here?
12. How many entries can there be when every number is below 100,000?

## Traps

- **Closing a piece as soon as it matches.** Ask what the rest of the numbers AND to. Let them run `early-cut-trap`.
- **Keeping the first start for an AND, not the cheapest.** Ask what each equal start had paid. Let them run `example-4`.
- **Taking the least total at any end.** The last piece must reach the last number. Let them run `example-1`.
- **Keeping entries from the piece before.** Each target needs an empty set of entries. Let them run `example-2`.
- **Dropping an entry when its AND reaches 0.** A target can be 0. Let them run `zero-targets`.
- **Starting a piece where no cut works yet.** The numbers before it must have a total. Let them run `long-tail-cuts`.

## Prerequisites

- Bitwise AND, and reading a small number in binary.
- Filling a list from left to right using earlier entries.
- Looking up a value by key in a hash map.
