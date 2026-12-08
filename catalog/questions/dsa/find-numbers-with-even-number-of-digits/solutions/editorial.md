## Take off the digits one at a time

For each number, count its digits by removing the last digit, again and again, until nothing is left. Each removal takes one digit off, so the number of removals is the number of digits. If that count is even, the number adds one to the total.

Removing the last digit is a single integer division by 10. A number here has at most six digits, so the loop runs at most six times for each number. The work is O(n) time for n numbers, with a few counters, so O(1) extra space.

Walk through the first example, `nums = [11, 230, 5, 1000]`:

- 11 gives 1, then 0. That is two removals, which is even, so the total becomes 1.
- 230 gives 23, then 2, then 0. That is three removals, which is odd, so the total stays at 1.
- 5 gives 0 after one removal. That is odd, so the total stays at 1.
- 1000 gives 100, 10, 1, then 0. That is four removals, which is even, so the total becomes 2.

The answer is 2.

Other ways to count digits, such as converting each number to text and taking its length, give the same answer with the same kind of work. The counting loop avoids building text for every number.
