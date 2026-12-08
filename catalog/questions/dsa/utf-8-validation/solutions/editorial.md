## Count the bytes still owed

Walk the bytes once, keeping one number: how many more bytes the current character still needs.

When nothing is owed, the byte starts a new character. Its leading bits decide the length. A leading 0 bit means a one-byte character, and nothing is owed. A leading `110` means two bytes, `1110` means three, and `11110` means four. Any other start, such as `10` or `11111`, cannot begin a character, so the answer is false.

When bytes are owed, the byte must start with `10`. If it does not, the answer is false. Otherwise one more byte is paid off.

At the end, the list is valid only if nothing is owed. A character cut off by the end of the list makes the answer false.

Each byte is handled once with a constant amount of work, so the time is O(n). The only state is one number, so the space is O(1).

Take `data = [240, 159, 152, 128]`. The table shows the bytes still owed after each byte:

| Byte | Binary | Meaning | Owed after |
|---|---|---|---|
| 240 | 11110000 | leads a four-byte character | 3 |
| 159 | 10011111 | continuation | 2 |
| 152 | 10011000 | continuation | 1 |
| 128 | 10000000 | continuation | 0 |

Nothing is owed at the end, so the answer is true.
