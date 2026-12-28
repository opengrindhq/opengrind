## Pattern

Greedy, left to right: settle each letter against the two before it, and fix a clash on the spot.

## Key insight

Every palindrome has one of two or three letters at its centre. So a letter only has to differ from the two before it, and one change always settles a clash.

## Questions that lead there

1. Show `question`. Which stretches of this word read the same both ways?
2. How many substrings does a string of 1,000 letters have? Would you want to check them all after every change?
3. Show `centre`, first stage only. Take one letter off each end of both words. Is the rest still a palindrome? Then show the next stage.
4. Keep going. What are the smallest palindromes you can end on? Show the last stage.
5. So which earlier letters does one letter have to differ from?
6. You read from the left and the letter you are on matches one of those two. Which of the pair would you change, and why?
7. Which letters must the new one avoid? How many is that at most, out of 26? Show `walk`, then step through it.
8. At each red step, ask for the new letter before showing it.
9. How do you know that nobody can do it with fewer changes? Show `at-least`, one group at a time.

## Traps

- **Checking only the letter right before.** Ask: "Do the two ends of a palindrome have to touch?" Let them run `aba-trap`: it returns 0, and the answer is 1.
- **Picking a new letter without looking ahead.** Taking the first letter that differs from the two before it returns 4 on `alternating`, and the answer is 2. Ask: "Which letters will be compared with your new one next?"
- **Counting clashes without fixing them.** Counting every equal pair in the unchanged string returns 7 on `five-same`, and the answer is 3. Ask: "Once this letter changes, does it still clash with the next one?"

## Prerequisites

- Reading a string by index.
- What a palindrome is, for odd and even lengths.
