## Pattern

Count results without making them. Find a limit no result can pass, then show that every value below the limit can be made.

## Key insight

The list is always 1 to `n`, so only `n` matters. No result reaches the smallest power of two above `n`, because no value has a 1 in that column. From `n = 3` on, three picks can make every value below it.

## Questions that lead there

1. Show `question`. What does it mean that a position may be picked more than once?
2. What is a value XORed with itself? So what do you get from the same position three times?
3. How would you count the different results with no cleverness? Show `every-triplet`, then step through it.
4. Which boxes got a colour, and which stayed blank? How many triplets would 100,000 values have?
5. Does the order of the list change the answer? What does the answer depend on, then?
6. Why did nothing reach 8? Show `xor-columns`. What decides each digit of the result?
7. Now go the other way. Which three picks make 3? Which make 0? Show `every-value`, one stage at a time.
8. With the values 1 to 9, how would you make 13? What should the first pick be? Show `past-the-list`.
9. If exactly 1 is left after the first pick, why doesn't picking 1 work? What works instead?
10. Which value did we need to make 0? What if the list is too short to have it? Show `two-values`.

## Traps

- **No check for a list of one or two.** The rule needs a 3 in the list. Ask what comes out of a list with one number. Let them run `single`.
- **Three different positions.** Starting j after i drops the picks that repeat a position. Ask how the list 1, 2, 3 can give 1. Let them run `example-1`.
- **A limit that equals n.** When n is itself a power of two, the limit is the next one up. Ask how to make 5 from 1 to 4. Let them run `example-2`.
- **Counting only the list and zero.** Results can be larger than every value in the list. Ask for three picks from 1 to 9 that make 13. Let them run `example-4`.

## Prerequisites

- Writing a small number in binary.
- XOR of two numbers, one column at a time.
