## Pattern

Turn the rule into the shapes that pass, then find the longest of each shape: one digit repeated, or two digits taking turns, with one scan for each choice of two digits.

## Key insight

The rotations match only when every digit has the same digit on both sides, going round a circle. So the kept string is one digit repeated, or two digits taking turns with an even length. There are only 45 choices of two digits, so try them all.

## Questions that lead there

1. Show `question`. Do the two rotations match? What would you try to delete?
2. How would you solve it with no cleverness? How many sets of deletions does a string of 40 digits have?
3. After rotating left, which digit stands under each digit? And after rotating right?
4. Show `neighbours` up to the comparison. Which columns differ, and why only the two ends?
5. Now show the last digit deleted. What must be true of the two neighbours of every digit?
6. So how do digits two places apart compare? Which strings look like that?
7. Can two digits take turns in a string of odd length? What stands beside the first digit on the circle?
8. Suppose I tell you the two digits. How do you keep as many as possible in one read? Show `pair-scan`, then step through its first two rows.
9. A digit repeats the one before it. Does it matter which of the two you keep?
10. Nobody tells you the two digits. How many choices are there? Step through the last row of `pair-scan`.

## Traps

- **Keeping only the most common digit.** Ask whether a string with two different digits can pass. Let them run `alternating-trap`.
- **Keeping an odd number of turns.** Ask: "Which digit comes before the first one, going round the circle?" Let them run `odd-alternating`.
- **Forgetting one digit repeated.** Ask what the scan finds when there is no second digit. Let them run `example-3`.
- **Keeping both copies of a repeated digit.** Ask what stands on each side of a digit whose neighbour is its twin. Let them run `mixed-blocks`.

## Prerequisites

- Reading a string once while remembering the last thing kept.
- Counting how often each digit appears.
- Rotating a string by one place.
