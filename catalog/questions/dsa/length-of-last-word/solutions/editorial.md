## Scan from the end

Start at the last character. Skip spaces until you reach a letter; that letter belongs to the final word. Then keep moving left while the characters are letters. The scan stops at the first space before the word, or before the start of the line. The answer is the distance from the last letter to that stopping point.

Take `"  ab cde  "`, which has 10 characters. Indices 8 and 9 are spaces, so the scan moves to index 7, the `e`. Moving left over `d` and `c` reaches index 4, a space. The distance from index 7 to index 4 is 3, and that is the length of `cde`.

Each character is read at most once, so the time is O(n). The scan keeps only two positions, so the space is O(1).

Splitting the line into words also gives the right answer, but it builds a list of every word first. A line that ends in spaces needs care there, as the empty piece after the last space is not a word.
