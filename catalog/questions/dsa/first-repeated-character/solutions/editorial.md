## Compare each letter with the rest

For each position, check whether the letter there shows up again later in the string. The first position that passes is the answer, because positions are checked from the left. This is correct and simple: O(n^2) time, since each check scans the rest of the string, and O(n) space for the slices. With at most 10,000 letters that runs well inside the limit, so it is a fine answer in an interview.

## Count first, then scan

Count how many times each letter appears in one pass. Keep the counts in an array of 26 slots, one per letter. Then scan from the left again and return the first letter whose count is at least two. That letter's first appearance is the earliest among all repeated letters, because the second scan meets first appearances in order.

On the first example, `dzcczd`: the counts are d 2, z 2 and c 2. The scan starts at `d`, whose count is 2, so it returns `d`. A scan that stops at the first letter whose second copy appears would return `c`, which is the trap.

Complexity: O(n) time and O(1) space, since the 26 slots never grow.
