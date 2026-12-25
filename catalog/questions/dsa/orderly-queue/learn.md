## Pattern

Work out which strings the moves can reach, and split on how many letters are in play.

## Key insight

With two letters in play, the larger can wait in front while the smaller goes past it, so the letters can be put in sorted order. With one letter in play, the string only rotates, so the answer is the smallest rotation.

## Questions that lead there

1. Show `question`. Which letters may move here, and where does a moved letter go?
2. Now say k is 1. What is the string after one move, and after two? When does it come back to where it began?
3. So how many different strings can k = 1 reach, and which one do we want? Show `every-turn`, then step through it.
4. Two of those rows start with the smallest letter. What decides between them?
5. Now say k is 2. The front two letters are b and a. Can the a get ahead of the b?
6. What if you always send the smaller of the front two? Which letter is in front after all the others have gone past? Show `larger-waits`, then step through its first round.
7. What does the next round put in place? Step through the rest.
8. So what is the smallest string when k is 2, and can a bigger k do better?
9. If you know where the moves end, do you need to play them?

## Traps

- **Sorting for k = 1.** Ask: "Which moves would get you to that string?" Let them run `rotation-trap`.
- **Rotating for every k.** Ask: "With k = 2, must the first letter always be the one to go?" Let them run `k-two-sorts`.
- **Stopping at the first rotation that starts with the smallest letter.** Ask what happens when that letter appears twice. Let them run `example-4`.

## Prerequisites

- Cutting a string in two and joining the parts.
- Comparing two strings letter by letter, as a dictionary does.
- Sorting the letters of a string.
