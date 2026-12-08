## Count each letter again

For each position, count how many times its letter appears in the whole string. The first position with a count of one is the answer. If no position qualifies, the answer is -1.

This is correct and it is the first idea most people reach for. But each count reads the whole string, and the string can be 100,000 letters long. In the worst case that is about 10 billion letter reads, so it is O(n²) time and far too slow at the limit. Only the count matters, so the same work can be done once.

## One count table, then one scan

Read the string once and count each letter in a table of 26 slots. Then read the string again from the front. The first letter whose count is one is the answer, so return its position. If the scan ends without finding one, return -1.

Take `racecar`. The counts are r 2, a 2, c 2, e 1. Scan from the front: r has 2, a has 2, c has 2, e has 1. The answer is position 3.

Both passes read the string once, so the time is O(n). The table has 26 slots whatever the length of the string, so the space is O(1).
