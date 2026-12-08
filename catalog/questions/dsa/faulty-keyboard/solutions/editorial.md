## Track the direction, reverse once at the end

The screen is a line of letters. A faulty press reverses that line, and a normal key adds a letter to its end. Reversing the line is the costly part if you do it letter by letter, but there is a shortcut: keep the letters in a fixed order and remember only whether the screen currently shows them reversed.

Use a double-ended queue for the letters, and a flag that is set when the screen shows them reversed. While the flag is clear, a letter goes to the back of the queue, which is the end of the screen. While the flag is set, the screen's end is the queue's front, so the letter goes to the front. A faulty press flips the flag and changes nothing else.

At the end, if the flag is set, reverse the queue to read the screen.

Walk through `dgiyrn`. The first two letters go to the back: the queue holds `d, g` and the flag is clear. The `i` sets the flag. Now `y`, `r` and `n` go to the front, giving `n, r, y, d, g`. The flag is set, so reverse the queue to read `g, d, y, r, n`. The answer is `gdyrn`.

Each letter is handled once, and the final reversal is one more pass, so the method is O(n) time and O(n) space. The limit is only 100 characters, so reversing the whole screen on every faulty press would also be fast enough. This method is simpler to trust, and it doesn't rely on the length being small.
