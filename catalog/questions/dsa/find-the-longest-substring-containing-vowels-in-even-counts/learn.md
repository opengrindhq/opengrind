## Pattern

Prefix states in a bitmask, with the first position of each state. Two prefixes in the same state have a good stretch between them.

## Key insight

Only whether each vowel's count is odd or even matters, so five yes-or-no answers describe a prefix. When two prefixes have the same five answers, each vowel appears an even number of times between them. The first prefix with those answers gives the longest stretch.

## Questions that lead there

1. Show `question`. Which stretches here have every vowel an even number of times?
2. How would you find the longest with no cleverness at all? Show `every-stretch`, then step through it.
3. Did we need the exact counts there, or only something about them?
4. How many stretches is that for 500,000 letters? What does each row read again?
5. Read once from the front and never reset the counts. Show `matching-columns` at its start. What does column 0 stand for?
6. Step until a column looks like an earlier one. How often does each vowel appear between the two?
7. What does a consonant do to the column? Step to the `b`.
8. At the last step, two earlier columns match. Which one gives the longer stretch?
9. So what do you store for each pattern of odd and even, and when? If they would replace it, show `latest-trap` and step through it.
10. How many different columns can there be? What does that say about the memory?

## Traps

- **Keeping the latest position.** Ask: "Of the columns that look alike, which gives the longest stretch, the first or the most recent?" Let them run `all-same-vowel`.
- **Forgetting the empty prefix.** A stretch that starts at the front needs column 0, with all counts even. Let them run `example-1`.
- **Forgetting the letter u.** Ask: "Does a single u change the answer?" Let them run `lone-u`.
- **Needing a vowel.** Ask: "Does a stretch with no vowels qualify?" Let them run `rhythm`.

## Prerequisites

- Walking through a string once, keeping something up to date for the letters so far.
- Bits of a number, and XOR to flip one.
