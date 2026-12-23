## Pattern

Filtering rows by a size worked out from a text column: measure each row, compare the size with a limit, and return the ids of the rows that pass.

## Key insight

Measure each message in characters, not bytes, and keep it only when that count is more than 15. A message of exactly 15 characters is at the limit, so it stays out. A missing message has no length, so its test is never true and it drops out by itself.

## Questions that lead there

1. Here are six lines. Which ones look too long to you, and what are you counting? (picture: lines)
2. How many characters are in the line with the euro signs? Does each of them take the same room in storage? (picture: one-message)
3. The rule says characters. Which of the two totals do we want, and what would the other one do to this line? (picture: one-message)
4. What gives every line its size in one go, and what does the line with no message get? (picture: every-size)
5. If we filter on bytes, which line is kept by mistake? (picture: every-size)
6. Two lines differ by one mark. Which of them is over the limit, and which test keeps only that one? (picture: at-or-over)
7. A message is missing. Is its size more than 15, or not, or can't we say? What does WHERE do with that row? (picture: missing-message)
8. An empty message drops out too. Is it for the same reason? (picture: missing-message)
9. Read the final rows aloud. Why did each grey line go? (picture: result)

## Traps

- **Counting bytes.** The query measures storage, so accents and emoji make a short message look long. Ask: "How many characters is one emoji, and how many bytes does it take?" Let them run `multibyte-counts`.
- **Keeping the line at the limit.** The query tests for 15 or more. Ask: "Is a line of exactly 15 characters over the limit, or at it?" Let them run `exact-limit`.
- **Treating missing as long.** An added test brings back the lines with no message. Ask: "How many characters over the limit is a message that isn't there?" Let them run `null-and-empty`.
- **Trimming first.** The query takes the spaces off both ends before it counts, so a long message looks shorter. Ask: "Does a message made only of spaces have any characters?" Let them run `padded-spaces`.

## Prerequisites

- Keeping rows with a WHERE condition.
- Sorting a result with ORDER BY.
- NULL: it means there is no value, and comparing it with anything gives NULL.
