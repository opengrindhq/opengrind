## Pattern

Reading a number's digits in another base, last digit first, and adding them on the way.

## Key insight

Make full packs of `k`. What is left over is the last digit, because every other place is worth full packs. The count of packs holds the other digits, so pack it the same way until nothing is left.

## Questions that lead there

1. Show `question`. What is each place worth in base 3? Why is the answer 3 and not 2 + 9?
2. How would you write 29 in base 3 from the front? What must you know before you can write the first digit?
3. Put 29 dots in packs of 3. How many full packs are there, and how many dots are left over?
4. Could the full packs ever change the last digit? Why not?
5. Now you have 9 packs. Which question do you ask about them?
6. Show `packs-of-k`, then step through it. Before each step, ask what will be left over.
7. Does it matter that the last digit comes first? What would you need if you had to return the digits?
8. When does the loop stop? Show `too-few-steps` and ask which digits it never reaches.
9. Show `stops-at-the-base`. Before the last step, ask what this version will do with a count of 3.
10. What happens when `n` is less than `k`?

## Traps

- **Adding the digits you see.** Ask which base the digits must come from. Let them run `example-1`: 2 + 9 gives 11, not 3.
- **One step for each digit of n in base 10.** Ask how long 100 is in base 2. Let them run `long-in-binary`: three steps give 1, not 3.
- **Stopping while the count equals k.** Ask how base 8 writes 8. Let them run `eight-in-base-eight`: it gives 8, not 1.
- **Losing the first digit.** A loop that runs only while the count is at least the base, and adds nothing after it, drops that digit. Let them run `one-in-binary`: it gives 0, not 1.

## Prerequisites

- Division with a remainder.
- Place value: what each digit of a number is worth.
- A loop that runs until a number reaches 0.
