## Build the whole tape

Read the string from left to right. A letter goes on the end of a list. A digit `d` makes the list `d` copies of itself. When the list is complete, return the letter at position `k`.

This is correct, and it is a good way to check the other answers on small strings. But the tape grows fast. A string of 100 characters can decode to billions of letters, or more. The list will not fit in memory, so it fails at the limits.

## Find the length, then walk back

The tape length is easy to track. A letter adds 1. A digit `d` multiplies the length by `d`. Compute that length first, without building anything.

Now walk the string from right to left, keeping the length and a zero-based position `t`. When you meet a digit `d`, the tape before it was `length / d` long and repeated `d` times. The position lies inside one of those copies, so take `t` modulo the shorter length. When you meet a letter, the tape ends with that letter. If `t` is the last place, the answer is this letter. Otherwise drop the letter from the tape and move on.

Take `s = "a2b"` with `k = 3`. The length is 3, so `t = 2`. Reading from the right, `b` is the last letter of a 3-long tape, and `t` is 2, so the answer is `b`.

Take `s = "xy4"` with `k = 6`. The length is 8, so `t = 5`. The digit 4 makes the tape 2 long, and `t` becomes `5 mod 2 = 1`. Then `y` is the last letter of the 2-long tape, and `t = 1`, so the answer is `y`.

Every character is visited once, and only a few numbers are kept. The method is O(n) time and O(1) space.
