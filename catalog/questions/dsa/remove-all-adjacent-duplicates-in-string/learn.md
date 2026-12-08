## Pattern

Read the letters once, keeping the ones you have not cancelled yet. Each new letter can only cancel the one that was kept last.

## Key insight

A cancel joins two letters that were apart before. The only letter that can be newly next to an incoming letter is the last one kept. So you check that letter, cancel if they match, and otherwise keep the new letter. Every cancel is found the moment it becomes possible.

## Questions that lead there

1. Take xyyyz. After the first yy cancels, which two letters are next to each other?
2. When you cancel a pair, which letter can form a new pair with the letter after it?
3. Which kept letter is that? Where in the kept text is it?
4. If you always check that letter, do you ever need to look further back?
5. What structure gives you the newest kept letter in constant time, and removes it when you cancel?

## Traps

- **One pass and no looking back.** Ask: "After the nn cancels, what sits next to the letter before it?" Let them run `cascade-trap`.
- **Dropping one letter of a pair.** Ask: "Does the other letter of the pair also go?" Let them run `nested-pair-trap`.

## Prerequisites

- Strings as sequences of letters.
- Last-in, first-out order and what a stack does.
