## Walk the pairs and insert a divisor between each

Walk the list with a pointer to the current node. For each node that has a next node, find the greatest common divisor of the two values, insert a new node with that value between them, and move the pointer on to the original next node. The inserted nodes are skipped on the walk, so no pair is handled twice.

The divisor is found with Euclid's method. Take the pair (a, b). While b is not zero, replace the pair with (b, a mod b), where mod is the remainder after division. When b reaches zero, a is the divisor. The idea is that any number that divides both a and b also divides the remainder a mod b, and the other way round, so the pair can be shrunk without losing the answer.

Walk through example 1, with the list 12, 8, 5. For the pair (12, 8), the remainder of 12 by 8 is 4, so the pair becomes (8, 4). The remainder of 8 by 4 is 0, so the divisor is 4. For the pair (8, 5), the remainder of 8 by 5 is 3, giving (5, 3), then (3, 2), then (2, 1), then (1, 0). The divisor is 1. The result is 12, 4, 8, 1, 5.

Trying every number from the smaller value down also works at these limits, since each pair needs at most 1000 tries. Euclid's method is the one that still works when values are huge.

Complexity: the walk visits each original node once, and each divisor takes a number of steps that grows with the number of digits in the values, so O(n log V) time, where V is the largest value. The only extra space is the new nodes themselves, so O(1) extra space beyond them.
