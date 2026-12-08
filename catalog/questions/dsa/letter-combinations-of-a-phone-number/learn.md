## Pattern

Build every answer one choice at a time, with a list of the choices made so far that you change as you go.

## Key insight

Each word is one path through the digits: one letter per digit, chosen from that digit's group. Walk the digits in order, try each letter for the current one, and take the choice back before trying the next. Every word is written once, and none is built twice.

## Questions that lead there

1. How many choices does each digit give you, and how many words is that in total?
2. If you have fixed the letters for the first two digits, what is left to decide?
3. What do you need to remember when you move on to the next digit, and what must you take back when you return?
4. When do you have a complete word, and what should you do with it?
5. What should the answer be when there are no digits at all?
6. Why does the answer grow so fast with the number of digits, and why can't you avoid writing it out?

## Traps

- **Empty input.** Ask: "What should come back when there are no digits to spell with?" Let them run `empty-digits` on a plan that starts with one empty word.
- **A missing letter.** Ask: "How many letters does the key 7 stand for?" Let them run `seven-alone` on a key table that keeps only three letters for 7.

## Prerequisites

- Lists and strings, and building a string one character at a time.
- Writing a function that calls itself, and what the call stack holds while it does.
