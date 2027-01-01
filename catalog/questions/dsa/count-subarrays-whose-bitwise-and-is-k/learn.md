## Pattern

Carrying a small set of results, each with a count, from one end position to the next. It works for AND because a longer subarray never gains a bit.

## Key insight

Making a subarray longer never turns a bit on. So the subarrays that end at one position give at most 31 different ANDs for 30-bit values. Keep each AND once, with how many subarrays give it. The next position's pairs come from those, plus the new value alone.

## Questions that lead there

1. Show `question`. What is the AND of the first two values? Is it k?
2. How would you count the matches with no cleverness at all? Show `every-subarray`, then step through it.
3. How many subarrays do 100,000 values have? How many different numbers are in our small grid's last column?
4. Take only the subarrays that end at the last value. Show `last-column` up to the subarrays. Make a subarray longer: can a bit go from 0 back to 1?
5. So how many different ANDs can the subarrays ending at one position have? Now show the bits that turn off.
6. Where do equal ANDs sit in that column? Show the equal ANDs. What must we keep besides the value?
7. A new value arrives. Which subarrays end at it? How does each one relate to a subarray that ended just before?
8. Two boxes now hold the same AND. What happens to their counts? Show `carry-counts`, then step through it.
9. At each position, which count do we add to the total?

## Traps

- **Leaving out the subarray of one value.** Ask: "Which subarray starts and ends at the same place?" Let them run `single-match`.
- **Dropping a repeated AND without adding its count.** Ask: "How many subarrays does this box stand for?" Let them run `all-sevens`.
- **Starting the running AND at 0.** Ask what 0 AND anything gives. Let them run `singles-and-pairs`.
- **Counting ANDs that are at least k.** The task wants exactly k. Let them run `low-bits`.
- **Keeping the total in 32 bits.** In C++ or Java, let them run `all-max-large`.
- **Keeping one box for every subarray.** The answer is still right, but the work is quadratic again. Ask how many boxes 100,000 equal values would make.

## Prerequisites

- Bitwise AND, and reading a small number in binary.
- Nested loops over the starts and ends of subarrays.
- Lists of pairs.
