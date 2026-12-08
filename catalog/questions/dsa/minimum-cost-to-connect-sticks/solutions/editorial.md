## Keep the sticks in a min-heap

Each join costs the sum of two sticks, and the joined stick is paid for again if it is joined later. So the cheap sticks should be joined early and the long ones left alone until the end. Joining the two shortest sticks each time does exactly that.

A min-heap gives the two shortest sticks in logarithmic time. Pop them, add their sum to the total, push the sum back, and repeat until one stick is left. Each join takes `O(log n)` work, and there are `n - 1` joins, so the whole thing is `O(n log n)` time and `O(n)` space.

A slower idea sorts the sticks every round and joins the first two. It gives the same answer, but sorting each round makes it `O(n^2 log n)` in the worst case, so it does more work than the heap.

Walk through example 1, with the sticks 5, 2 and 9. The heap holds 2, 5 and 9. Pop 2 and 5 and join them for 7, so the total is 7. Push 7 back. The heap now holds 7 and 9. Pop both and join them for 16. The total is 23, and one stick is left.
