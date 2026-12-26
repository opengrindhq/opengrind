## Pattern

Greedy with counts: work from the smallest size up, because the smallest value left never has a choice.

## Key insight

A double is always larger in size than the first of its pair, except that zero pairs with zero. So the smallest value left, by size, can only be the first of a pair. Every copy of it needs one copy of its double, and nothing is ever taken back.

## Questions that lead there

1. Show `question`. Which values could share a pair with 4? Which could share one with 1?
2. So 4 could play two parts. What tells you which part it plays?
3. Which value in a list never has a choice? Why can't it be a double?
4. Show `forced`. Why is -3 ahead of -6? Step until the first pair is made. What made that pair forced?
5. In the code, what does finding the double cost each time? How long is that for 30,000 values?
6. What could you keep so that one look tells you whether a double is left?
7. Show `sweep` and step to the first green square. Two copies of 4 are there. Why does only one turn green?
8. Step on to 4. Which part does the last copy play now? What is left when we reach 8?
9. Show `runs-short`. Could some other way to pair save this list?
10. What happens at zero, which is its own double? What if there are three zeros?
11. Would plain ascending order do as well? Show `plain-order`. Would a set do instead of counts? Show `lost-copy`.
12. What is the slowest part of the code now?

## Traps

- **Going in plain value order.** Ask: "Which is the double, -3 or -6?" Let them run `negative-chains`, and step through the picture of plain order.
- **Treating repeats as one value.** Ask: "After 2 and 4 are paired, where is the other 4?" Let them run `repeat-chain`, and step through the picture of the set.
- **Checking only that the double of each value is somewhere in the list.** Ask: "Two 1s need doubles. Is one 2 enough for both?" Let them run `short-doubles`.

## Prerequisites

- Counting how often each value occurs, with a hash map.
- Sorting a list by something other than the plain value.
