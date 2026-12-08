## Split into piles, then take turns

Sort every character into one of two piles: letters and digits. A valid arrangement puts the two kinds in turn, so each kind can only be spread out when the piles differ in size by at most one.

If the piles differ by more than one, some two characters of the same kind must sit side by side. No arrangement exists, so return an empty string.

If the piles differ by exactly one, the bigger pile has to start and finish the string. If they are equal, either pile can start, so start with letters.

Then take one character from each pile in turn, starting with the bigger pile, and stop when the piles run out. Every character is used once.

Walk through `ab12`. The piles are letters `a, b` and digits `1, 2`. They are the same size, so letters go first. Take `a`, then `1`, then `b`, then `2`. The answer is `a1b2`.

Sorting the characters into piles is one pass over the string, and taking turns is one more pass. The whole method is O(n) time, with O(n) space for the two piles and the answer.
