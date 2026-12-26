## Pattern

Count the values in a map, then count those counts in a second map.

## Key insight

The answer is a count, not a value. Once every value has its count, the counts are a new list, and the question is which number comes up most often in it. Read the counts from smallest to largest, and replace the best only on a strictly larger tally. Then the smallest count wins a tie.

## Questions that lead there

1. Show `question`. How many times does each distinct value appear? Which of those counts comes up most often?
2. How would you find one value's count with nothing but a scan? Show `scan-each-value`, then step through it.
3. How many scans does that take? What does each scan read that it doesn't need?
4. Read the list only once. What must you keep so that each number adds to its own value's count?
5. Once you have the counts, do the values still matter? What is the question asking about the counts?
6. How would you find how many values share each count? Show `count-the-counts`, then step through it.
7. Why isn't the biggest count always the answer?
8. What if two counts have the same tally? In which order should you read them? Show `tie-smallest`, then step through it.

## Traps

- **Returning the biggest count.** Ask how many values have that count. Let them run `largest-trap`.
- **Letting a tie replace the best.** Ask which count the statement picks when two tallies are equal. Let them run `two-way-tie`.
- **Returning a value.** Ask whether the answer is a number from the list or how often numbers appear. Let them run `typical`.
- **Reading the counts in the order the map holds them.** Ask which count is met first when all the tallies are equal. Let them run `example-2` in Python or JavaScript, whose maps keep the order the counts came in.

## Prerequisites

- Reading and updating a map from a key to a number.
- Going through a list once while keeping the best item so far.
