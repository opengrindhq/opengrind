## Pattern

Frequency counting: count every value in one pass, then compare each count with the count that is needed.

## Key insight

The largest value must be `n`, so it fixes everything a good list needs: 1 to `n - 1` once each, and `n` twice. One pass counts every value, and then each count either matches or doesn't.

## Questions that lead there

1. Show `question`. The question doesn't give you `n`. Which value in the list must it be?
2. With that `n`, how many times is each value needed? How many values is that in all?
3. Say the length is right. How would you check one value, such as 1? What does it cost to do that for every value?
4. You read the number 4. Which count does it change? So how many passes does it take to count everything?
5. Show `count-then-check` and step through the first pass. Why don't we judge the first 4 as soon as we read it?
6. Step through the compare part. Which value is allowed a count of 2, and why only that one?
7. Could a number in the list be missed by all of these counts? Think about the largest and the smallest it can be.
8. If the length is right, is the list good? Ask for a list that breaks this, then show `right-length-only` and step through it.
9. What does the length check save us on `[1, 200]`?

## Traps

- **Checking only the length.** Ask: "Does the length tell you which values are in the list?" Let them run `length-only-trap`.
- **Forgetting the second copy of the largest value.** Ask: "How many times is the largest value needed?" Let them run `second-copy-trap`.
- **Making the length one too short.** Ask: "The good list whose largest value is 1 holds how many values?" Let them run `pair-of-ones`.

## Prerequisites

- Finding the largest value in one pass.
- Lists, and using a value as a position in a list.
