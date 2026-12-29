## Pattern

A stack to turn an order round: put everything on, then take everything off.

## Key insight

The letter read last is the one needed first. A stack always gives back the newest letter it holds, so the letters come off in exactly the order the reversed word needs.

## Questions that lead there

1. Show `question`. We read the first word from the left. Which letter must its reversed form start with, and when do we get to see it?
2. If you had to use each letter the moment you read it, where in the new word would you put it?
3. Show `front-moves`, then step through it. What happens to the letters already there each time?
4. How many moves is that for four letters? What about ten thousand?
5. Say you read the whole word before writing anything. Which letter do you need first? Which one after that?
6. So which of the waiting letters do you always want? What could hold them so that one is easy to reach?
7. Show `stack-walk`, then step through it. At each step after the word is over, ask why the top letter is the right one.
8. How do you know when to stop taking letters off?
9. Show `left-behind`, then step through it. Which letter is missing, and why that one?
10. What must be empty again before the next word starts?

## Traps

- **Taking back a counted number of letters.** Rounding the count to an even one loses the first letter of an odd-length word. Ask: "What is still on the stack?" Let them run `odd-length-trap`.
- **Keeping the old output for the next word.** The second answer then starts with the first. Let them run `example-1`.
- **Adding each letter at the end as it is read.** That only copies the word. Ask which letter came out first. Let them run `two-letters`.

## Prerequisites

- Walking through a string one letter at a time.
- Adding to the end of a list and removing from its end.
