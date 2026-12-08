## Count, divide and join

Start by counting every space in the line and splitting the line into words. With `w` words there are `w - 1` gaps between them.

Divide the total spaces by the number of gaps. The quotient is how many spaces go in each gap. The remainder is how many are left over, and those go at the end of the line.

Take `"ab cd  e  f"`. It has 5 spaces and 4 words, so 3 gaps. Five divided by three is 1 with 2 left over. Join the words with one space each: `"ab cd e f"`. Then add the 2 leftover spaces at the end: `"ab cd e f  "`. That is still 11 characters, the same as the input.

A single word has no gaps, so there is nothing to divide. All of its spaces go after it.

Counting and splitting take one pass over the line, and joining takes one more pass over the words. The time is O(n), where n is the length of the line. The space is O(n) for the list of words and the answer.
