## Pattern

Membership lookup in two sets: reduce each string to the set of its letters, then ask both sets about each letter.

## Key insight

The question only asks whether a string has a letter, never how often. So each string can become a set of at most 26 letters. A letter is uncommon exactly when one set holds it and the other doesn't.

## Questions that lead there

1. Show `question`. Which letters are in one string and not in the other?
2. How do you know that `l` belongs in the answer? Which string did you have to check?
3. How would you check it with no cleverness at all? How many comparisons could two strings of 50,000 letters take?
4. `apple` has two `p`s. Does the second one change anything?
5. What could you keep from a string that holds each letter once and says quickly whether it has a letter?
6. Show `collect`, then step through it. What happens at the second `p`? How big can this set get?
7. For one letter and two sets, what are the possible answers? Which of them make the letter uncommon?
8. Show `compare`, then step through it. Before each step, ask them: kept or crossed out?
9. Why is the result already in alphabetical order?
10. Show `one-sided`, then step through it. Which letter does it miss, and why?

## Traps

- **Checking only the first string's letters.** Ask: "Where would you find a letter that is only in the second string?" Let them run `one-sided-trap`, where the letter d is missed.
- **Comparing counts.** Ask: "Four copies in one string and three in the other. Is the letter uncommon?" Let them run `duplicates-only`, where the answer is an empty string.
- **Joining the strings and keeping letters that appear once.** Ask: "What if an uncommon letter is repeated in its own string?" Let them run `doubled-letters`, where the answer is mo but every letter appears at least twice.
- **Keeping the order of the strings.** Ask: "In what order should the letters come back?" Let them run `descending-pair`, where the strings list their letters backwards.

## Prerequisites

- Strings, and a single pass over one.
- What a set is: it keeps one copy of each value, and checking whether it holds one is quick.
