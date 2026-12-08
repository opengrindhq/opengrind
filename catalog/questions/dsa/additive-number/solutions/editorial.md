## Try every split of the first two numbers

Once the first two numbers are chosen, the rest of the sequence is forced. The third number must be their sum, and the digits right after the second number must spell it. Then the fourth number must be the sum of the second and third, and so on. So the only real choice is where the first two numbers end.

Try every length for the first number, and every length for the second. For each pair of starting numbers, keep adding to produce the next number, and check that its digits match the string at that point. If the digits run out exactly at the end of the string, and at least one sum matched, return true. If a split fails, try the next one. A leading zero rules out a split on the spot, except for the number 0 by itself.

Walk through `123`. The first number is `1` and the second is `2`. Their sum is `3`, and the digits after `2` are `3`, which matches. The string ends there after three numbers, so the answer is true.

There are about n² splits. For each one, the sequence is extended by at most n digits in total, because each sum uses up digits of the string. So the time is O(n³) for n digits, and the space is O(n). Python integers grow as needed. The other languages add the numbers as strings or with a big-number type, because a 35-digit string can produce sums that a 64-bit integer cannot hold.
