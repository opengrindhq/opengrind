## Try every cut, kept in order or swapped, remembering each piece

Say `s2` is a scramble of `s1`. Then some cut of `s1` into a left piece and a right piece has two matching pieces of `s2`. Either the pieces came out in their original order, or they were swapped. Each piece is itself a scramble of the matching piece of `s2`, so the question shrinks to smaller pieces of the same kind.

Name a piece by three numbers: where it starts in `s1`, where it starts in `s2`, and how long it is. For each piece pair, first check the easy cases. If the two pieces are equal, the answer is yes. If they hold different letters, the answer is no. Otherwise, try every cut. For each cut, check the kept-order pair of smaller pieces, then the swapped pair. Store each answer, so the same piece pair is never solved twice.

Take `s1 = "abc"` and `s2 = "bca"`. The whole strings are not equal, and they hold the same letters, so try cuts. Cutting after `a` keeps the order first: `a` against `b` fails. Swapped, the piece `a` must match the last letter of `s2`, which is `a`, and `bc` must match the first two letters of `s2`, which is `bc`. Both pairs match, so the answer is true.

Cost: there are about n cubed piece pairs, each tries up to n cuts, and each check sorts a piece, so the time is O(n^4 log n). The stored answers take O(n^3) space. For strings of length up to 30 this is small.
