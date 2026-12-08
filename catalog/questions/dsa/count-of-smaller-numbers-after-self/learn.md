## Pattern

Count, for each value, how many smaller values come after it. Sweep from the right and keep the values seen so far in a structure that answers "how many are below this one?"

## Key insight

Sweep from the right. When you reach a value, every value already seen is to its right, so the answer is how many of those are smaller. That is a prefix count over the value range. Add the value to the counts only after reading its answer.

## Questions that lead there

1. For one value, which other values does it need to look at? Which of them matter?
2. If you sweep from the right, what do you already know when you reach a value?
3. How would you answer "how many values seen so far are below x" quickly?
4. Once a value has been added to your counts, does it ever need to be taken out?
5. The values span a small range. How could you use that to keep the counts in order without sorting every time?
6. What do equal values do to the count? Which side of the comparison has to be strict?

## Traps

- **Counting equal values as smaller.** Ask: "Is a value smaller than an equal copy of itself?" Let them run `equal-trap`.
- **Looking at the values before each position.** Ask which side of each value the question is about. Let them run `looks-left-trap`.
- **Off by one in the offset.** Ask which position the smallest allowed value maps to. Let them run `value-limits`.

## Prerequisites

- Binary search over a sorted list.
- Prefix sums, and counting with an array indexed by value.
