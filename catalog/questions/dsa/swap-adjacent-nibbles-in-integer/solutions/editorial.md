## Move the left digits and the right digits as two groups

The digits we must swap are not stored one by one. They are packed into a single integer, and we can't write to one digit alone.

The direct way is to go through text. Write `n` as eight hex digits, zeros included, swap the characters two by two, and read the text back as a number. It is correct. It handles one digit at a time and builds two short texts on the way.

We can do all eight digits at once, because they make only two kinds of move. The left digit of every pair moves one place right. The right digit of every pair moves one place left. So we make two groups, and one shift moves each group.

Start with one pair, seen in bits. A hex digit is exactly four bits wide, so moving it one place is a shift of 4. Before the shift, the other digit must go. AND does that: a 1 keeps a bit, and a 0 clears it. The picture below shows the last pair of the first example, `3D`.

<figure data-figure="one-pair"></figure>

A number used this way, to choose which bits stay, is called a mask. Each hex digit `F` is four 1s, so it keeps a whole digit. `0xF0F0F0F0` keeps every left digit, and `0x0F0F0F0F` keeps every right one. Nothing else changes when we go from one pair to four. Watch the colours in the result: each pair has turned round.

<figure data-figure="all-pairs"></figure>

### Why it's correct

After the two shifts, the left digits stand in positions 1, 3, 5 and 7. The right digits stand in positions 0, 2, 4 and 6. Every other position holds a 0, so each column has one digit and one 0. OR with 0 changes nothing, so every digit arrives as it was.

No digit falls off an end either. The group that moves right starts with position 7 cleared. The group that moves left starts with position 0 cleared.

Small numbers need no special case. `n = 1` is `00000001` in hex, so its last pair `01` becomes `10`, which is 16.

### The shift that leaks

It is tempting to clear only once: keep the left digits for the right shift, then move all of `n` left. The test `low-byte-trap` has `n = 33`, which is `21` in hex.

<figure data-figure="leak"></figure>

The `2` was never cleared, so it moves into the pair before. The result is 530 and not 18.

### One thing to check in your language

Either `n` or the answer can have a 1 as the top bit of its 32. JavaScript's bitwise operators then read the value as negative. So the code shifts right with `>>>`, which fills with zeros. It ends with `>>> 0` to make the answer unsigned. C++ and Java use a 64-bit type here, which has room to spare.

### Cost

Two ANDs, two shifts and one OR, with no loop: O(1) time and O(1) space. The text version is O(1) too, since there are always eight digits. This one saves the texts and the steps through them, not a growing amount of work.
