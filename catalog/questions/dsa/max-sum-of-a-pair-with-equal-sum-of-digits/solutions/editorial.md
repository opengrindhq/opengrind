## Compare every pair

Check each pair of different positions. If the two numbers have the same digit sum, their total is a candidate, and the answer is the largest candidate. It is correct and easy to write, but with 100,000 numbers there are about 5 billion pairs: O(n²) time, O(1) space.

## Sort, then pair with the first of each sum

Sort the numbers from largest to smallest. For each digit sum, the first number seen is its largest. Every later number with that sum makes its best pair with that first number. Keep the best total. Sorting costs O(n log n), so the whole method is O(n log n) time and O(n) space.

## Keep the two largest numbers for each digit sum

Only the two largest numbers in a digit-sum group can make that group's best pair. So walk through the numbers once and keep just the top two for each sum. When a group holds two numbers, their total is a candidate.

Take `nums = [12, 21, 4, 40, 3]`. Digit sum 3 holds 12, 21 and 3, so its top two are 21 and 12, a total of 33. Digit sum 4 holds 4 and 40, a total of 44. The answer is 44.

A number has at most 10 digits, so the digit sum takes constant work. Each number is handled once: O(n) time, O(n) space for the groups.
