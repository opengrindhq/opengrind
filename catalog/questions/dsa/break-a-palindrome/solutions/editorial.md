## Try every single change

Any valid answer is the original word with exactly one letter changed. So try every position and every other letter. For each candidate, check whether it still reads the same both ways. Keep the smallest candidate that does not.

This is correct, since every valid change is tried. But there are about 26 letters for each of up to 1,000 positions, and each check walks the word. That works at this size, but it does far more checking than needed: about 26,000 candidates for the longest words, each walked in full. Time is O(26 n²) and space is O(n).

## Scan the first half for the first letter that is not a

Changing a letter in the first half breaks its mirror pair, so the word stops reading the same both ways. The question is which change gives the smallest word. The first position where the word can get smaller decides the order. So look at the first half from the left, and find the first letter that is not `a`. Change it to `a`. Every earlier letter is already `a`, and this lowers the word at the earliest position possible.

If every letter in the first half is `a`, none of them can get smaller. The word then ends in `a`, the mirror of the first letter, and only an odd word's middle letter can differ. Changing the last letter to `b` breaks the palindrome, and it changes the latest position and the smallest letter possible, so it gives the smallest word.

A word of length one has no other letter to compare with, so the answer is the empty string. Time is O(n) and space is O(n).

Take `palindrome = "bob"`. The first half is just `b` at position 0, which is not `a`. Change it to `a` to get `aob`, which is not a palindrome and is the smallest result.
