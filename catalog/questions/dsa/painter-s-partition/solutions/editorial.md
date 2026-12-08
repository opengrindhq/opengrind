## Search over the cap

Each painter paints a run of neighbouring boards, and the job takes as long as the painter with the largest total. So the question is: what is the smallest cap on one painter's total that lets the boards be shared out among the painters? The time is that cap times the time per unit, taken modulo `10000003`.

The cap is at least the longest board, and at most the total of all the boards, when one painter does everything. To test a cap, walk the boards in order. Keep adding to the current painter while the total stays within the cap. When the next board would go over, start a new painter with it. The cap works if the number of painters used is at most the given number.

A cap that works also works for any larger cap, so the answers split into a run of no followed by a run of yes. Binary search finds the smallest yes.

On the first example, `boards = [4, 6, 3]` with two painters, the cap is 9: the first painter takes the 4-unit board, and the second takes the 6 and the 3. A cap of 8 needs three painters. Multiply 9 by the time per unit, 2, to get 18.

Each check is one pass, so the work is O(n log S) time, where S is the total length, and O(1) extra space. The product of the cap and the time per unit can reach about 10^17, so use 64-bit integers before taking the modulus.
