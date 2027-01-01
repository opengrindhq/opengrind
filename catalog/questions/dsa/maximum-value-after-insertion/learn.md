## Pattern

A greedy pass: read the digits once from the front, and take the first spot where the new digit gains.

## Key insight

Every result has the same length, so the first place where two results differ decides. Putting the new digit in front of a worse digit gains at that place. Every later spot keeps the worse digit there, so it loses. Below zero, the bigger digit is the worse one.

## Questions that lead there

1. Show `question`. Where may the new digit go, and where may it not?
2. How long is each possible result? So how do you tell which of two is larger?
3. How would you find the answer with no cleverness at all? Show `every-spot`, then step through it.
4. Look at two rows next to each other. In how many places do they differ?
5. So what do you need to compare to choose between "before this digit" and "after it"? Show `one-pass`, then step through it.
6. Why can the pass stop at the 2, without reading the 8?
7. What happens when the two digits are equal?
8. What if every digit is bigger than the new one? Which spot is left?
9. Which is larger, -23841 or -32841? So which digit is the better one now? Show `negative`, then step through it.
10. How many digits does the pass read, and how many characters did trying every spot copy?

## Traps

- **Using the positive rule below zero.** Ask: "Does a bigger digit near the front make this number larger or smaller?" Let them run `negative-trap`.
- **Inserting in front of the minus sign.** Ask: "Which character does your loop look at first?" Let them run `single-negative`.
- **Forgetting the spot at the end.** Ask: "What do you return when the loop never stops?" Let them run `append-at-end`.
- **Going on after the first good spot.** Ask: "What stays in front if you wait for a later digit?" Let them run `rising-digits`.
- **Turning the string into a number.** Ask: "How many digits can an integer type hold?" Let them run `random-digits`.

## Prerequisites

- Comparing two strings of the same length, one character at a time.
- Going through a string once, and cutting it at a position.
