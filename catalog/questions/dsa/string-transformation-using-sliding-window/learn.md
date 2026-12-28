## Pattern

A sliding window of fixed size, kept as a count for each letter, where every step swaps one letter out and one letter in.

## Key insight

Only one letter of the group changes at each step, and copies of a letter are identical. So a count for each letter describes the whole group, and the smallest letter is the first count that isn't zero.

## Questions that lead there

1. Show `question`. Which letter leaves first, and which three letters does the second step look at?
2. How would you do this with no cleverness at all? Show `rescan`, then step through it.
3. At each step, how many letters of the group are new? How many did we read?
4. What would that cost for 100,000 letters with `k` at 50,000?
5. The group holds two copies of c. Does it change the new string which one leaves? So what is all you need to remember about the group?
6. With a count for each letter, how do you find the smallest letter? Show `keep-counts`, then step through it.
7. After a letter leaves, which letter joins, and why is it always the next one of the string?
8. What changes once the string has no more letters to give? Why do the last letters come out sorted without extra code?
9. What does one step cost now? Does `k` matter?

## Traps

- **Never topping the group up.** Ask which letters are in the group right after one leaves. Show the no-refill picture, then step through it. Let them run `late-small-trap`.
- **Sorting the string in blocks of k.** Ask whether the largest letter of the first block must really leave before the second block starts. Let them run `double-ties`: blocks give ccbbaa, but the answer is cbbaac.
- **Leaving the last letters unsorted.** Ask what the rule says once fewer than k letters are left. Let them run `reverse-whole`: only the first step has a full group there.
- **Filling the first group past the end.** Ask what happens when k is larger than the string. A loop that reads k letters goes out of range on `k-beyond-length`.
- **Removing the wrong copy.** In the slow way, removing a copy from outside the group changes which letters join later. Let them run `example-4`: removing the last copy each time gives bbaaccd, but the answer is bbacacd.

## Prerequisites

- Counting how often each letter appears, with one place for each letter of the alphabet.
- Building a string one letter at a time.
- Reading a string from left to right with a position that only moves forward.
