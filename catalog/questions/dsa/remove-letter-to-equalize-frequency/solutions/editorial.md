## Try each index

Remove the letter at each position in turn. For every removal, count the letters that are left, and check whether their counts all match.

Each try rebuilds the word and counts it again, so the work is O(n) per position and O(n²) overall. The space is O(n) for the rebuilt word. With at most 100 letters, this is fast enough to pass every test. It is still the slow way to think about it, though, because the same letter gives the same answer every time.

## Try one removal per letter

Count each letter once. Removing one copy of a letter changes only that letter's count. So all the copies of one letter give the same answer, and there are at most 26 letters to try.

For each letter that appears, take one copy away, look at the counts of the letters still present, and put the copy back. If they all match, the answer is `true`. Dropping a letter to zero means it no longer counts, so leave zeros out of the check.

Take `xxyz`. The counts are x: 2, y: 1, z: 1. Removing one x gives x: 1, y: 1, z: 1. The three present counts all match, so the answer is `true`.

This takes O(n) to count and O(26²) to try every letter, so O(n) time and O(1) space.
