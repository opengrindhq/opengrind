## Use up the elements one at a time

Keep the pairs with a count of unused elements in each. A call looks at the first pair that still has elements, uses one of them, and remembers that pair's value. It repeats this until it has used n elements, or until the pairs run out, in which case it returns -1.

This is simple and correct, but each element is one step. A call that uses a billion elements takes a billion steps. O(n) time per call, where n is how many elements the call uses up.

## Skip whole pairs at once

Keep two things between calls: the index of the current pair, and how many of its elements are still unused. A call that asks for more than that count takes the whole count off its request, moves to the next pair, and repeats. When the request fits in the pair it stops in, it takes the request from that pair and returns the pair's value.

Take the pairs `[2, 7, 1, 4, 3, 9]`, which expand to `7, 7, 4, 9, 9, 9`. The first call asks for 3. The pair `(2, 7)` has 2 left, and 3 is more, so the call uses both 7s and moves on, with 1 still to find. The pair `(1, 4)` has 1 left, which is exactly what is needed. The call takes it and returns 4. The second call asks for 2. The pair `(1, 4)` has nothing left, so the call moves to `(3, 9)`, which has 3. It takes 2 and returns 9.

Each call moves the pointer forward and never back, so across all calls each pair is passed over at most once. The time is O(1) amortised per call, and the extra space is O(1).
