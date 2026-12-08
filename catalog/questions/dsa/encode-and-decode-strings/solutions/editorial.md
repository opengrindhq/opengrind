## Comma join, then split on commas

Join the strings with commas and split on commas to decode. It is quick and works on plain words, but a comma inside a string is read as a boundary. O(total characters) time and space, but wrong.

## Hash join that drops empty pieces

Join with hashes and drop empty pieces after splitting. An empty string is a real string, so this loses it. Wrong for lists of empty strings.

## Length before each string

Write each string as its length, a colon, then the string. Decoding reads digits up to the colon, takes exactly that many characters, and moves on to the next string. The colon always comes right after the digits, so the first colon after the current position is the one that ends the length.

Walk through the first example, `["hi", "there"]`. Encoding gives `2:hi` and `5:there`, which join to `2:hi5:there`, 11 characters. Decoding starts at position 0, reads 2 up to the colon, takes the next two characters `hi`, then moves to position 4. It reads 5, takes the next five characters `there`, and stops at the end.

Encode and decode each touch every character once, so both cost O(total characters) time, and the encoded text is O(total characters) space.

## Length of one digit

Reading the length as a single character works for short strings and breaks at eleven characters. The length can have as many digits as it needs; the colon marks where those digits end.
