## Try every cut, undoing each choice

Build the split from the left. The first piece can be any prefix of the string. Take one, mark it as used, and split the rest of the string the same way. When the whole string has been cut, the number of pieces is a candidate for the answer. Then unmark the piece and try the next choice for that position.

Every way of cutting is tried once, so the answer is exact. A string of length n has 2^(n-1) ways to cut between its letters. Checking a piece takes up to n steps, so the work is O(2^n · n) time, with O(n) space for the chain of choices and the set of used pieces. The limit is 16 letters, so this is at most a few tens of thousands of cuts, which is well within reach.

Walk through `aaba`. Starting with `a` as the first piece leaves `aba`. There, `a` is already used, so `ab` is tried next, and that leaves a last `a` that is used, so it is a dead end. Trying `aba` instead gives two pieces. Starting with `aa` leaves `ba`. Then `b` and `a` both fit, giving `aa`, `b`, `a`: three different pieces. The search keeps the largest, which is 3.

Taking the shortest unused piece at each step looks tempting, but it can use up a piece the rest of the string needs, so it is not used here.
