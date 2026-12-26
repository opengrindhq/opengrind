## Pattern

Group the pairs by their gcd, then count each group with a sieve and prefix sums.

## Key insight

Dividing a pair with gcd `d` by `d` gives a pair with gcd 1, up to `n // d`, and multiplying takes it back. So one table of how many pairs have gcd 1, up to every limit, counts every group.

## Questions that lead there

1. Show `question`. Which pairs are there for n = 4, and what are their gcds?
2. Show `every-pair`, then step through it. How many gcds would this take for n = 5000?
3. How many different values can a gcd take? What would you need to know about each value to add its pairs in one go?
4. Show `divide-out` and step to the blue cells. What do you get when you halve both numbers of a blue pair? How large can they be?
5. Both 4 and 8 are even. Why is that pair not blue? Now step to the end.
6. So which pairs are the only ones we need to count? Up to which limits?
7. Show `count-multiples` and step through it. What goes wrong when a pair counts for every d that divides both numbers?
8. Show `partners`. How many smaller numbers have gcd 1 with 10? Why is a fifth of what is left still a multiple of 5?
9. Show `sieve` and step to 4. How can the code tell that 4 is not prime, with no division test?
10. Show `prefix-sums`. Why does counting each pair at its larger number never count it twice?
11. Show `groups`. Before each step: which total will it look up, and why? From which d on is there nothing to add?

## Traps

- **Counting every pair of multiples.** Ask how many times the pair 2 and 4 is added, and for which values of d. Let them run `six`.
- **Starting the running total at the number 1.** Ask which smaller number 1 could be paired with. Let them run `one`.
- **Returning 1 for every n up to 2.** Ask how many pairs there are when n is 1. Let them run `one`.
- **Stopping one number early.** Ask whether the largest number is ever the larger one of a pair. Let them run `two`.

## Prerequisites

- What a greatest common divisor is, and Euclid's method for it.
- What a prime is.
- Prefix sums over a list.
