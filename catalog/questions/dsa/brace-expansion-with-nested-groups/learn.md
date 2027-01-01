## Pattern

Recursive descent parsing: one function for each rule of the expression, each handing back the set of words its part stands for.

## Key insight

Every part of the expression stands for a set of words. Side by side joins two sets, a comma puts two sets together, and a group hands its set to whatever is around it.

## Questions that lead there

1. Show `question`. What does a comma mean here? What does it mean when two parts stand side by side?
2. Why can't you split the string at every comma?
3. Which group could you replace with its options right away? How do you find it?
4. What do you do with each option of that group? Show `copies`, then step through it.
5. How many times did `abd` turn up? Which copying was wasted?
6. If you already knew the words of `a{b,c}` and the words of `ab`, how would you get the words of the group around them?
7. And if you knew the words of the group, how would you add the `d`?
8. So what should each part hand back? Show `each-part`, then step through it.
9. At `a`, what tells you to keep it in front of the next part and not put it aside?
10. Which two functions does the code need, and when does one call the other?
11. Show `kept-twice`, then step through it. What went wrong?

## Traps

- **Lists in place of sets.** Two options can give the same word. Let them run `same-twice-then-letter`.
- **Not stepping past the closing brace.** The loop sees the brace, stops, and loses everything after the group. Let them run `example-1`: the last letter is missing.
- **Joining in the wrong order.** The word from the front goes first. `example-1` shows it.
- **Reading one letter for each option.** An option can be several parts long. Let them run `multi-letter-words`.
- **Sorting by length first.** The order is the usual one for strings. Let them run `longer-words-product`.

## Prerequisites

- Recursion, and a position in the string that all the calls share.
- Sets: adding a word that is already there changes nothing.
