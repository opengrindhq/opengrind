## Pattern

A class that hands out a sequence one step at a time. Here the sequence is short enough to prepare once, when the object is created.

## Key insight

The string has at most 15 letters, so there are at most a few thousand combinations. The whole sequence can be produced in order up front, and then next and has_next are just reads from a list.

## Questions that lead there

1. Write out every combination of two letters from abcd by hand. What order did you write them in?
2. How many combinations can there be with 15 letters? Would it be a problem to store all of them?
3. Given one combination, how do you find the next one in dictionary order? Which position moves first?
4. When no position can move any further, what does that tell you?
5. If you did all of that once, when the object is created, what would next and has_next have to do?

## Traps

- **Stopping one short.** Ask: "Does the loop ever save the combination it cannot step past?" Let them run `singles-in-order`.
- **Whole string as the only answer.** Ask: "What happens when the length equals the number of letters?" Let them run `whole-string`.
- **A has_next that moves on.** Ask: "If I ask has_next twice in a row, should the answer change?" Let them run `peek-twice`.
- **Counting in binary.** Ask: "Does the order of the bit masks match the order of the letters?" Let them run `acegi-three`.

## Prerequisites

- Lists and index arithmetic.
- Dictionary (lexicographic) order for strings.
- Writing a small class with a constructor and two methods.
