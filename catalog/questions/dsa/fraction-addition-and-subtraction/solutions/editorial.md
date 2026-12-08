## Keep a reduced running total

Start the total at zero over one. Take the fractions in order. To add a fraction `n/d` to a total `p/q`, cross-multiply: the new top is `p × d + n × q` and the new bottom is `q × d`. Then divide both by their greatest common divisor, so the total is always in lowest terms.

Each subtracted fraction is handled by putting its minus sign on the top before adding. Reducing after every step keeps the numbers small, and dividing both parts by a common factor never changes the value.

With up to ten fractions, each of at most ten, this takes O(k) time for k fractions and O(1) space.

Walk through `5/6+1/4+1/4`. The total starts at 0/1.

- Add 5/6: the total is 5/6.
- Add 1/4: the top is 5 × 4 + 1 × 6 = 26 and the bottom is 6 × 4 = 24. Dividing by 2 gives 13/12.
- Add 1/4: the top is 13 × 4 + 1 × 12 = 64 and the bottom is 12 × 4 = 48. Dividing by 16 gives 4/3.

The answer is 4/3. The bottom is never zero, and a whole-number total keeps a bottom of 1.
