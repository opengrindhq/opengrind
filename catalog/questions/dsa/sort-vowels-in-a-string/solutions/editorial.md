## Sort the vowels and put them back

Find the positions that hold a vowel, and collect those vowels in a list. Sort the list by character code. Then walk the string again and write the sorted vowels into the vowel positions, one by one. The consonants never change.

Sorting takes O(n log n) time and the list takes O(n) space. Sorting a list of at most 100,000 letters is cheap, so this approach works within the limits.

## Count the vowels, then write them back

There are only ten vowels, so we don't need a general sort. Count how many times each one appears, in one pass. Then list the vowels in code order: `A`, `E`, `I`, `O`, `U`, `a`, `e`, `i`, `o`, `u`. Repeat each one as many times as it was counted. That is the sorted vowel sequence. Walk the original string once more, and at each vowel position take the next item from that sequence.

Take `s = "ApplePie"`. Its vowels sit at positions 0, 4, 6 and 7: `A`, `e`, `i`, `e`.

| Vowel | Count |
|---|---|
| A | 1 |
| e | 2 |
| i | 1 |

The code-order sequence is `A`, `e`, `e`, `i`. Writing it into positions 0, 4, 6 and 7 gives `ApplePei`. Consonants stay where they were.

Counting is one pass over the string, and writing back is another. That makes the time O(n) and the space O(1), because there are only ten counters.
