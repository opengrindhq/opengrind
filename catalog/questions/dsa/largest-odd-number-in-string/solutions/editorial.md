## Check every piece

Look at every piece of the string: every start position, every end position. Skip the pieces whose last digit is even. Of the rest, keep the one with the largest value. Compare two pieces by their digits with leading zeros removed: a longer piece is bigger, and equal lengths compare digit by digit. This is correct, but the string has about n²/2 pieces, so the work grows with the square of its length, and comparing pieces adds more. It is the right approach to check against, not the one to ship.

## Cut after the last odd digit

Look at the string from the right. The first odd digit you meet is the last odd digit in the string. Return everything from the front up to and including it.

Why is that the largest? The string has no leading zero, so the piece that starts at the front is the longest possible piece ending at that digit, and a longer piece with no leading zero is a bigger number. Any piece that starts later is shorter, so it is smaller.

Walk through `num = "90210"`. From the right: the digit at position 4 is `0`, which is even. The digit at position 3 is `1`, which is odd. Return the first 4 digits: `"9021"`.

The scan reads each digit at most once, so the work is O(n) time and O(1) extra space, apart from the output string.
