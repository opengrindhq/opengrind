## Pattern

Count what each side holds to find the items that must move, then a greedy choice: sort them and pay only for the cheaper half.

## Key insight

Every swap settles two crossing fruits but charges only for the cheaper one. So pair cheap with dear, and never pay more than two swaps with the cheapest fruit.

## Questions that lead there

1. Show `question`. After any number of swaps, what stays the same about the two baskets together?
2. How many copies of each cost must each basket end with? Show `who-crosses`, then step through it.
3. What if a cost has an odd number of copies in all? Show `odd-copy`, then step through it.
4. Why do equal numbers of fruits cross each way?
5. An 8 must swap with a 3, and there is a 1 in a basket. Is paying 3 the best we can do? Show `round-trip` at the start, then its two swaps.
6. So what does one pair cost, whoever is in it?
7. How would you find the best pairs with no cleverness? Show `pairings`, then step through it.
8. Which pairings came out worse, and what do they share?
9. If no two cheap fruits share a swap, which fruits are paid for? Show `cheaper-half`, then step through it.
10. Can you always pair a cheap fruit with a dear one from the other basket?

## Traps

- **Paying only direct swaps.** Ask whether a cheap fruit could help two dear ones cross. Let them run `route-trap`.
- **Pairing the cheapest with the cheapest.** Ask which costs a swap never charges for. Let them run `example-4`.
- **Looking for the cheapest fruit only among those that cross.** A fruit that stays can still make the round trip. Let them run `example-1`.
- **Moving the whole difference, not half of it.** Ask what the gap is after one copy crosses. Let them run `one-cheap-swap`.
- **A 32-bit total.** Let them run `long-paired`.

## Prerequisites

- Counting with a hash map.
- Sorting, and adding up part of a sorted list.
