## Pattern

Use the biggest value to set the expected shape, then count the values and compare the counts with that shape.

## Key insight

The largest value fixes both the length and the count each value needs. Once you know those, one count of every value settles the question.

## Questions that lead there

1. What is the length of a good array, and which value tells you that?
2. If the length is right, what should the count of each value be?
3. Which value is different from the rest, and how many copies does it have?
4. Does a list that has the right length but a wrong count of some value count as good?
5. How would you collect the counts so you can compare them?

## Traps

- **Length only.** Ask: "Does the length tell you which values are in the list?" Let them run `length-only-trap`.
- **Forgetting the second copy.** Ask: "How many times does the largest value appear in a good list?" Let them run `second-copy-trap`.

## Prerequisites

- Finding a maximum in one pass.
- Counting how often each value appears in a list.
- Comparing a set of counts with the counts a rule expects.
