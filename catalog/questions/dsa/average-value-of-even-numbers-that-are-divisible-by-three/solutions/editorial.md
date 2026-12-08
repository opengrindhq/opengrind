## Check both tests on each number

Walk the list once. For each number, ask whether it is even and whether it is divisible by 3. Keep a running total of the numbers that pass both, and a count of them. At the end, divide the total by the count and round down. If the count is still zero, no number qualified, so the answer is 0.

A number that is even and divisible by 3 is exactly a number divisible by 6, so one remainder test covers both checks. The statement's average rounds down, so the answer is integer division.

The list has `n` numbers and each one gets a single test, so the time is O(n). The total and the count are two integers, so the space is O(1).

Take `nums = [6, 9, 18, 4]`. The 6 passes, since it is divisible by 6. The 9 is odd and the 4 is not divisible by 3, so both are skipped. The 18 passes. The total is 24 and the count is 2. The average is 24 / 2 = 12.
