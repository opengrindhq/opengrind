## Check the rules for each year

A year is a leap year when it is divisible by 400, or when it is divisible by 4 but not by 100. Divisibility is a remainder check with `%`, so each year needs at most three checks and nothing else. Work through the years in order, and write one answer per year.

The order of the checks is what keeps this simple. A year divisible by 400 is leap no matter what, so the first check handles all the centuries that count. Every year that fails the first check reaches the second check. The centuries among them are rejected there because they are divisible by 100.

On the year 1900: the remainder by 400 is 300, so the first check fails. The remainder by 4 is 0, but the remainder by 100 is also 0, so the second check fails too. The answer is No.

On the year 2024: the remainder by 400 is 24, so the first check fails. The remainder by 4 is 0, and the remainder by 100 is 24, not 0. The answer is Yes.

Time is O(n) for n years, since each year costs constant work. Space is O(1) apart from the output list.

Two common wrong rules show up here. Dropping the 400 check gets 2000 wrong. Using divisibility by 4 alone gets 1900 wrong. Both are caught by the century tests.
