## Try every arrangement

With four digits there are only 24 orderings, and for each ordering three places to cut it into two parts. Building both numbers for every case and keeping the smallest sum is correct because it lists every possible pair. That is a fixed amount of work, so it runs in `O(1)` time and `O(1)` space. It is a fine answer at these limits.

## Sort the digits and place them

Write the sum as a weighted total. A digit placed in a tens position adds ten times its value; a digit in a units position adds its value once. Because there are exactly four digits and two numbers, the cheapest weights available are two tens and two units.

Every digit is at least zero, so a digit in a hundreds position (weight 100) costs more than putting it in a tens position (weight 10). That means the best arrangement never needs a number longer than two digits. The cheapest arrangement gives the two smallest digits the weight 10 and the two largest digits the weight 1.

So sort the four digits, add the two smallest together for the tens total, add the two largest for the units total, and return ten times the first total plus the second. Four digits need only a fixed sort, so this is `O(1)` time and `O(1)` space.

Walk through the first example, `num = 5214`. Its digits are 5, 2, 1 and 4, which sort to 1, 2, 4 and 5.

- The two smallest are 1 and 2, so they become tens digits: 10 and 20.
- The two largest are 4 and 5, so they become units digits: 4 and 5.
- The numbers are 14 and 25, and `14 + 25 = 39`.

The digits are all used once, and no arrangement does better.
