## Two piles, one pass

Read the expression once, from left to right. Keep one pile of numbers and one pile of pending operators.

A number goes straight onto the number pile. An opening bracket goes onto the operator pile as a marker. A closing bracket applies pending operators until it reaches its opening bracket, then removes that marker.

An operator first applies any pending operator that binds at least as tightly, and only then goes on the pile. Because `*` and `/` bind more tightly than `+` and `-`, a plus waits while a times is still pending, but a plus after a plus applies the earlier one first. Equal ranks apply left to right, as the statement requires. When the string ends, apply what is left.

Division keeps only the whole part and rounds toward zero. Take the size of the quotient of the absolute values, then give it the sign the two operands would give together. The statement guarantees that every intermediate result fits in 32 bits. Time is O(n) for n characters, and space is O(n).

## Walkthrough

Take `3+5*2`. The 3 goes onto the number pile. The plus goes on the operator pile. The 5 joins the numbers. The times binds more tightly than the plus on top, so it simply waits on the operator pile. The 2 joins the numbers. At the end, apply times: 5 times 2 is 10. Then apply plus: 3 plus 10 is 13.
