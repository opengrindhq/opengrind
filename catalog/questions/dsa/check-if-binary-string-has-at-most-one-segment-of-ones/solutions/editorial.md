## Watch for a one after a zero

The string starts with `1`, so its first block of ones always exists. Any later block of ones must begin right after a zero. So the question is only whether a one ever appears after a zero.

Walk the string once. Keep a flag that turns on at the first zero. If a one shows up while the flag is on, a second block has started, so return `false`. If the walk ends without that happening, return `true`.

Take `s = "10111"`. The first `1` is seen with the flag off. The `0` turns the flag on. The next `1` appears with the flag on, so the answer is `false` straight away. The two blocks are the lone first one and the run of three ones.

Each character is looked at once, so this is O(n) time and O(1) space.

Counting the zeros does not work, since one zero can sit between two blocks, as in `1101`. Looking only for two zeros in a row does not work either, since `1010` has two separate zeros and still splits the ones.
