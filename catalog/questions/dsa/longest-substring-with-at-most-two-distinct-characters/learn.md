## Pattern

A window that slides along the string, growing on the right and shrinking on the left to keep a rule true.

## Key insight

Once a window breaks the rule, you don't need to start over. Drop letters from the left only until the rule holds again. Every letter enters the window once and leaves at most once, so one pass is enough.

## Questions that lead there

1. Write the brute force out loud. How many stretches is that for 100,000 letters?
2. Take a stretch that has three letters in it. Which letters are you still allowed to keep?
3. If you drop the letters from the start, when do you stop dropping?
4. How do you know how many different letters the window has right now?
5. Each step, what changes in the window: one letter or several?

## Traps

- **Starting over at the third letter.** Ask: "Does the stretch before that letter still hold a valid run?" Let them run `restart-trap`.
- **Ignoring case.** Ask whether capital A and lower-case a are the same letter. Let them run `mixed-case`.

## Prerequisites

- Strings and a single pass over them.
- A dictionary that counts items and removes them when the count reaches zero.
