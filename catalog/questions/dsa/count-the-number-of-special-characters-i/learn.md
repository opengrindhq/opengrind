## Pattern

Record what you have seen in a set for each group, then count what the groups share.

## Key insight

A letter is special exactly when it is in both sets, the lowercase letters seen and the uppercase letters seen. One pass fills both.

## Questions that lead there

1. Show `question`. Which letters count here, and what makes them count?
2. Does it matter which copy of a letter comes first? Does it matter how many copies there are?
3. You are at the first `b`. How would you check it with no cleverness at all? Show `scan-each`, then step through it.
4. Why is it enough to start from the lowercase letters?
5. What does that cost when a long word is all one lowercase letter?
6. Each scan reads the same word again. What could you write down the first time, so you never have to read it twice?
7. In what form should you write down an uppercase letter, so you can match it with its lowercase copy? Show `two-records`, then step through it up to the last letter.
8. Every letter is recorded. Which ones are special? Now show the last step.
9. How large can the two records get for a very long word?

## Traps

- **Deciding too early.** They count a letter at its uppercase copy, and only if the lowercase one was read before. Ask: "What if the uppercase copy comes first?" Show the picture order-slip, and let them run `upper-first`.
- **Counting copies, not letters.** They add one for each lowercase letter that has an uppercase copy. Ask what `kKkKkK` should give, then let them run `repeated-pair`.
- **Comparing the two cases as they are.** A lowercase b and an uppercase B are different characters, so the two records share nothing and the count is 0. Let them run `one-pair`.
- **Counting every different letter.** They ignore case and count the letters in the word. Let them run `all-lower-alphabet`, where no letter has an uppercase copy.

## Prerequisites

- Going through a string one character at a time.
- Changing a letter's case, and telling lowercase from uppercase.
- A set: add a value, and ask whether it is there.
