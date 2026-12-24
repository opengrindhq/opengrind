## Pattern

Record what appears in one pass, then ask one question about each number. When the values are 1 to n and the list has n positions, the list itself can be the record. That is called index marking.

## Key insight

Searching the list for each number reads the same values again and again. One pass can record every value that appears, in a slot of its own. A slot nobody marked belongs to a missing number.

## Questions that lead there

1. Show `question`. How would you check one number? How would you check all of them?
2. Show `search-each`, then step through it. Which searches cost the most? How many checks could that be for 100,000 numbers?
3. Each search reads the same list. What could we write down the first time, so that we never search again?
4. Show `record-then-ask` at its start. Why is there a slot at index 0, and why does the record need n + 1 slots?
5. Step through the first half. What happens when a value is read a second time?
6. Step through the second half. Why can we be sure that a slot still false belongs to a missing number?
7. How much extra space does the record take? How many positions does the list itself have?
8. Which position could belong to the number 5? And to the number x?
9. That position already holds a value we may still need. How can we mark it and not lose that value?
10. Show `mark-the-spot`, then step through it. At each step, ask whose spot the arrow reaches and whether it is marked.
11. At the last value, k reads a negative number. What does that minus sign say, and which value do we use?
12. What if every copy flipped the sign? Let them guess, then show `flipped-twice` and step through it.

## Traps

- **Starting from 0.** The range starts at 1, not 0. Let them run `one-cell`.
- **Forgetting the ends.** After sorting, the gaps between neighbours miss the numbers below the smallest value and above the largest. Let them run `leading-and-trailing`.
- **Stopping one short.** The loop must reach n itself. Let them run `last-value-missing`.
- **A record with only n slots.** The value n then has no slot. Let them run `top-value-repeated`.
- **Flipping the sign on every visit.** The second copy takes the mark off again. Let them run `pair-same`.
- **Reading a marked value with its minus sign.** Ask what the value was before the mark. Let them run `all-threes`.

## Prerequisites

- Reading and writing a list by position.
- What O(n) and O(n²) mean.
- The absolute value of a number.
