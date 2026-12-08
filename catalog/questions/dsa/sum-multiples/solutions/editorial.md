## Check every number

Go from 1 to n. Add each number that is divisible by 3, 5 or 7, and leave out the rest. A number divisible by two of them is added only once, because the test is one check per number. With n at most 1,000 this is a short loop: O(n) time, O(1) space.

## Add the multiples and take out the overlaps

The multiples of k up to n are k, 2k, 3k, and so on up to mk, where m = n // k. Their sum is k times (1 + 2 + ... + m), which is k × m(m+1)/2. That takes a fixed amount of work, however large n is.

Add the sums for 3, 5 and 7. A number divisible by 15 is now in both the 3 sum and the 5 sum, so it has been counted twice. Take away the sums for 15, 21 and 35 to remove those extra copies. A number divisible by 105 has been counted three times and removed three times, so it is now missing. Add back the sum for 105 once.

Walk through n = 15, the first example. The sums are 45 for 3, 30 for 5 and 21 for 7. The overlap at 15 is 15, and the sums for 21, 35 and 105 are all 0 because nothing up to 15 is a multiple of them. So 45 + 30 + 21 − 15 = 81.

Time is O(1) and space is O(1).
