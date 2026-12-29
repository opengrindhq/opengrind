## Pattern

A running set of odd-or-even flags, kept in one number, with a map from each set to the first place it came up.

## Key insight

A substring's odd digits are the ones where the set before it and the set at its end differ. So each end needs only the first place of its own set and of the ten sets one digit apart.

## Questions that lead there

1. Show `question`. Which digit has no partner here, and where does it go?
2. Does the order of the digits matter? What do you need to know about each digit's count?
3. How would you check every substring? Show `every-substring`, then step through it. What does one more digit change?
4. In the first row, two substrings are crossed out. Can you stop extending at the first one?
5. How many substrings does a string of 100,000 digits have?
6. You know which digits are odd up to now, and which were odd before the substring. Which are odd inside it? Show `front-cancels`, one stage at a time.
7. How far apart may those two sets be, if the substring is good?
8. How many sets is that to look for, with ten digits?
9. The same set came up at two places. Which one gives the longer substring? Show `running-odds`, then step through it.
10. What must the map hold before the first digit?

## Traps

- **Looking up only the same set.** Ask whether one digit may be left over. Let them run `odd-middle`.
- **Keeping the latest place of a set.** Ask which place leaves more digits in between. Let them run `zero-run`.
- **Leaving out the empty set at the start.** Ask what comes before a substring that starts at the first digit. Let them run `single-digit`.
- **Looking up only the ten flips.** Ask how many digits are left over when every digit has a partner. Let them run `zeros-and-ones`.
- **A sliding window.** Ask whether a failed substring can become good again by growing. Let them run `example-1`.

## Prerequisites

- Flipping one bit of a number with XOR.
- Remembering the first place a value came up, in an array or a hash map.
