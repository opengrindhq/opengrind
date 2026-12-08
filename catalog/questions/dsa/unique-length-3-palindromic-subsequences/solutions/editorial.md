## Check every triple of positions

Pick three positions `i < j < k` where the letters at `i` and `k` match. The three letters form a palindrome. Put each palindrome in a set, and the answer is the set's size. This is correct, but a word of 100,000 letters has about 1.7 × 10^14 triples. Time is O(n³).

## Check every pair of end and middle letters

There are only 26 × 26 possible palindromes, so try each pair. For a pair `x, m`, read the word once and look for `x`, then `m`, then `x` in order. Count the pairs that fit. This is correct, and each check is a simple greedy read. But it reads the word 676 times, so for 100,000 letters that is about 6.8 × 10^7 steps. Time is O(26² n), space O(1).

## Count the distinct letters between each letter's first and last copy

Each palindrome has two ends, a letter `x`, and a middle letter `m` that sits between two copies of `x`. The widest stretch of `x` runs from its first copy to its last copy. Any middle that works with a narrower pair also sits inside that stretch. So for each letter, only the first and last copies matter.

Count the distinct letters strictly between those two copies. Each one gives one palindrome `x, m, x`. A middle letter that repeats counts once.

Take `s = "xyzxy"`. The letter `x` sits at positions 0 and 3. The letters between are `y, z`, so there are 2 palindromes: `xyx` and `xzx`. The letter `y` sits at positions 1 and 4. The letters between are `z, x`, giving `yzy` and `yxy`. The letter `z` has one copy, so it adds nothing. The answer is 2 + 2 = 4.

Time is O(26 n): each of the 26 letters scans the word once. Space is O(26).
