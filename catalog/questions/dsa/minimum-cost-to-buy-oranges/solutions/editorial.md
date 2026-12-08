## Try every order

Buy packets one at a time. For the weight still to fill, try every sold packet as the next one, and recurse on what is left. This is correct, but the same smaller weights get priced again and again, so the time grows exponentially with `w`. The recursion uses O(w) space.

## Cheapest price for each weight

Let `best[x]` be the cheapest total for exactly `x` kg, with `best[0]` equal to 0. The last packet in a cheapest purchase of `x` kg is some sold packet of size `s`, and the rest is an exact purchase of `x - s` kg. So `best[x]` is the minimum, over sold packets, of `best[x - s]` plus that packet's price. Packets can repeat, so this covers every combination. Fill the table from 0 up to `w`. An entry that is never reached means that weight can't be bought, and the answer is -1.

Time is `O(n * w)` and space is `O(w)`.

On the first example, `cost = [4, 7, 9]` and `w = 5`:

| Weight x | Last packet options | best[x] |
|---|---|---|
| 0 | none | 0 |
| 1 | 1 kg: 0 + 4 | 4 |
| 2 | 1 kg: 4 + 4 = 8; 2 kg: 0 + 7 | 7 |
| 3 | 1 kg: 7 + 4 = 11; 2 kg: 4 + 7 = 11; 3 kg: 0 + 9 | 9 |
| 4 | 1 kg: 9 + 4 = 13; 2 kg: 7 + 7 = 14; 3 kg: 4 + 9 = 13 | 13 |
| 5 | 1 kg: 13 + 4 = 17; 2 kg: 9 + 7 = 16; 3 kg: 7 + 9 = 16 | 16 |

The answer for 5 kg is 16, from a 2 kg packet and a 3 kg packet. Going upward lets each weight reuse packets it already used, which is what unlimited supply needs.
