## Pattern

A greedy choice, then a stack. Take as many of the pair worth more as you can, then the other pair from what is left. A stack finds every pair of one kind in one scan.

## Key insight

Every removal uses one a and one b, so if you go on until no pair is left, the number of pairs removed is the same in any order. Only the mix changes. So make as many of them as you can the pair worth more.

## Questions that lead there

1. Show `question`. What can you remove first, and what stands side by side afterwards?
2. Look at `bababa`, with ab worth 1 and ba worth 9. What would you remove, and why?
3. What if you removed every ab first anyway? Show `cheaper-first`, then step through it.
4. How many pairs did it remove? How many would the better order remove?
5. Which letters does one removal use up? So when must the removals in a run of a's and b's end?
6. If the number of pairs can't change, what is left for you to choose?
7. Say ab is worth more. You read the string once, and a b arrives. Which kept letter do you need to look at?
8. What structure gives you the last letter kept? Show `two-scans`, and step through its first scan.
9. In `aabbbacb`, how does the second b find the very first a?
10. A ba is right there when the last a arrives. Why does the scan leave it alone?
11. What is left when the first scan is over, and what can it still score? Step through the second scan.
12. What does the c do to the letters on its two sides?

## Traps

- **Always removing ab first.** Ask: "What if ba is worth more?" Let them run `higher-pair-later`.
- **Stopping after one scan.** Ask: "Is there a pair left in what you kept?" Let them run `second-pass-needed`.
- **Taking both pairs in one scan.** Ask: "Could this a do better with the next letter?" Let them run `higher-pair-later`.
- **Reading the top of an empty stack.** Ask: "What is on top when the first letter arrives?" Let them run `single-letter`.

## Prerequisites

- A list you can add to and take from at one end.
- Saying why a greedy choice is safe, at least informally.
