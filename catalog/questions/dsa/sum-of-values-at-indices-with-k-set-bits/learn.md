## Pattern

Go through a list once and choose values by a fact about their index, not about the value.

## Key insight

Only the index decides. Count the ones in the index, and add the value when that count is exactly `k`.

## Questions that lead there

1. Show `question`. What is index 3 in binary, and how many ones does it have?
2. Does index 3 count when `k` is 2? Which value do you add?
3. Every value in this list is 6. What does that tell you about which number to check?
4. How would you solve it with no cleverness at all? Show `check-each`, then step through it. Before each step, ask whether the line turns green or grey.
5. At most how many binary digits does an index below 1,000 have? So is checking every digit fast enough?
6. How many ones does index 0 have? For which `k` does it count?
7. How would you count the ones of a number yourself? If they want a loop, show `clear-lowest`, and ask what taking one away does to the lowest one.
8. What if you added a value whenever its index had `k` ones or more? Show `at-least-k`, and ask what goes wrong at index 3.
9. What is the answer when no index has `k` ones?

## Traps

- **Reading "exactly k" as "at least k".** Ask: "Index 3 has two ones. Should it count when k is 1?" Let them run `trap-two-ones`.
- **Counting the ones of the value.** Ask: "Which number do you write in binary, the value or its index?" Let them run `example-2`, where every value has two ones.
- **Skipping index 0.** Ask: "How many ones does 0 have?" Let them run `one-element`.
- **Expecting some index to match.** Ask: "Does any index below 8 have ten ones?" Let them run `k-too-big`.

## Prerequisites

- Writing a small number in binary.
- Going through a list with both the index and the value.
