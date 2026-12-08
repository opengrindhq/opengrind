## Rescan for each value

Take each value in turn and count its appearances by scanning the whole list. The value that shows up once is the answer. The scans make this O(n²) time for 30,000 values, which is too slow for the largest lists. It uses O(1) extra space.

## Count in a map

Count every value once in a map, then return the value whose count is one. This is O(n) time. The map can hold up to n values, so it uses O(n) extra space. The statement asks for a fixed amount of memory, so this is a step on the way, not the answer.

## Count the bits modulo three

Look at one bit position at a time. Add up how many values have a 1 in that position. A value that appears three times adds 0 or 3 to the count, so only the single value can change the remainder after dividing by three. If the remainder is 1, the answer has a 1 in that position. Do this for all 32 positions and build the answer from them. That is O(32n) time, which is linear, and O(1) extra space.

Take `[7, 7, 7, 4]`. In binary, 7 is `111` and 4 is `100`.

| Bit | Ones from the three 7s | Ones from the 4 | Total | Remainder mod 3 | Set in answer? |
|---|---|---|---|---|---|
| 0 | 3 | 0 | 3 | 0 | no |
| 1 | 3 | 0 | 3 | 0 | no |
| 2 | 3 | 1 | 4 | 1 | yes |

Only bit 2 is set, so the answer is `100` in binary, which is 4. For negative values, the 32 bits are the two's complement pattern, and the last step turns that pattern back into a signed number.
