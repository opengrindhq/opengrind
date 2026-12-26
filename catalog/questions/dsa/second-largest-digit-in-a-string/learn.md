## Pattern

One pass over the string that remembers the largest digit so far and the largest digit below it.

## Key insight

Once two larger different digits have been read, a digit can never be the answer. So two digits are enough to remember. When a new largest arrives, the old largest is the best digit below it, so it moves down to second. A repeat changes nothing.

## Questions that lead there

1. Show `question`. Which characters can you skip? Which digit is the largest, and which is the answer?
2. If the digits were in order, where would you look? Show `each-once` up to the red place. What went wrong there?
3. What must happen before we read that place? Show the rest of `each-once`.
4. That builds and sorts a list. How many of its digits does the answer depend on?
5. You have read two larger different digits. Can a smaller one still be the answer?
6. So what do you need to remember while you read the string once? Show `hold-two` at the start. Why do both markers start at -1 and not at 0?
7. A new largest arrives. Where does the old largest go, and why is it the best choice? Step `hold-two` to the 9.
8. A digit is below the largest. When does it become second? Step `hold-two` to the end.
9. What if the same digit comes again? Show `only-repeats`, then step through it. Why is -1 already the right answer?

## Traps

- **Counting a repeat as second.** Ask how many different digits 33 has. Let them run `pair-same`.
- **Taking the second digit in reading order.** Ask whether the second digit you read must be the second largest. Let them run `order-trap`.
- **Starting both at 0.** Ask what a string with only the digit 5 should return. Let them run `single-digit`.
- **Losing the old largest.** Ask where the old largest goes when a larger digit arrives. Let them run `many-zeros-one`.

## Prerequisites

- Reading a string one character at a time.
- Telling digits from letters, and turning a digit character into a number.
- Finding the largest digit in one pass.
