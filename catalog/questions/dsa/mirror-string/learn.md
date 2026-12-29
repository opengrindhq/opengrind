## Pattern

Two pointers from opposite ends. It is a palindrome check with one more rule: each letter must also look the same in a mirror.

## Key insight

Reversing carries each letter to the opposite place, and mirroring leaves a mirror letter unchanged. So you know which letter it will be compared with, and you can compare the two at once. The reflection never has to be written down.

## Questions that lead there

1. Show `question`. Which letters look the same in a mirror? What happens to a string that has any other letter?
2. When the string is reversed, where does the first letter end up? And the last?
3. How would you write the reflection down, letter by letter? Show `write-it-out`, then step through it.
4. What does that copy cost for a string of `n` letters?
5. Before you write anything, do you already know which letter the first one will be compared with?
6. So what can you check with nothing written down? Show `pair-ends`, then step through it.
7. You checked that the letter at `left` is a mirror letter. Why is there no need to check the one at `right`?
8. What can you say as soon as one pair differs? Show `inner-differs`.
9. XYZYX reads the same backwards. Is that enough? Show `middle-fails`, then step through it.
10. Where does the middle letter of an odd-length string land, and does your loop look at it?

## Traps

- **Only checking that it reads the same backwards.** Ask: "What does a B look like in a mirror?" Let them run `palindrome-not-mirror`.
- **Skipping the middle letter.** Ask: "Which letters does your loop never look at?" Let them run `single-b`, then `xyzyx`.
- **Only checking the letters.** Ask: "What does the string read after you reverse it?" Let them run `inner-pair`.

## Prerequisites

- Walking a string from both ends with two indices.
- Checking whether a letter is in a short fixed list.
