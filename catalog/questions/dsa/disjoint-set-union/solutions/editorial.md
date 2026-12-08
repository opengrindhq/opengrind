## Parent links with rank, size and path shortening

Give each element a parent. At the start every element is its own parent, so each is a set of its own. An element that is its own parent is the representative of its set.

To find out which set an element is in, follow parent links until you reach a representative. While walking, point each element at its grandparent, which shortens the path for later searches. Two elements are in the same set when they reach the same representative.

To merge two sets, find both representatives. If they are the same, do nothing. Otherwise attach the smaller tree under the larger one. Union by rank compares ranks, which are upper bounds on tree height, and raises the rank only when the two are equal. Union by size compares the number of elements in each set. Both keep trees shallow, and both update the size and rank of the new representative.

Each operation costs close to constant time. Precisely, it is `O(alpha(n))`, where alpha is the inverse Ackermann function, which grows so slowly that it is effectively constant. The space is `O(n)`.

## Walkthrough

Take the first example with 5 elements. Union 0 and 1: both have rank 0, so 1 goes under 0 and the rank of 0 becomes 1. Union 2 and 3: 3 goes under 2. Now find(0, 1) walks from 1 up to 0, and from 0 it stays at 0. Both give representative 0, so the answer is true. Find(1, 2) reaches 0 from 1, and 2 is its own representative, so the answer is false.
