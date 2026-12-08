## Pattern

One pass over a string, keeping a small amount of state about the stretch you are in.

## Key insight

Every stretch ends at a letter that is different from the next one. If the count resets at exactly those points, one pass sees every stretch, and the largest count is the answer.

## Questions that lead there

1. Write the brute force out loud. How many letters does it check for a string of 500 identical letters?
2. Which letters does the longest stretch depend on? Are they next to each other?
3. Walk through `aabbbbcd` and keep a note of the letter you are on. What do you need to write down as you go?
4. When the letter changes, what should the note say about the new stretch?
5. What happens to the note when the string ends in the middle of a stretch?

## Traps

- **Restarting at zero.** Ask: "How many letters of the new stretch have you counted once you see its first letter?" Let them run `run-inside`.
- **Forgetting the last stretch.** Ask what happens if the longest stretch is at the end. Let them run `run-at-end`.
- **Counting every copy of a letter.** Ask whether the letter's stretches have to be next to each other. Let them run `total-count-trap`.

## Prerequisites

- Strings as sequences of characters, and comparing neighbours by index.
- A simple loop that keeps a running value and a best value.
