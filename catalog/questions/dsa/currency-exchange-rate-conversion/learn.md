## Pattern

Graph search from the source, with an amount carried along the way. Currencies are points, and each quote is an arrow in both directions.

## Key insight

A chain of quotes gives a rate: multiply once for each quote. The quotes agree, so every chain to a currency brings the same amount. The first one to arrive settles it, and each currency is worked out once.

## Questions that lead there

1. Show `question`. Which quote says what the source buys of the target? If none does, which ones could help?
2. One unit of A buys 2 of B, and one unit of B buys 10 of C. What does one unit of A buy of C?
3. Draw each quote as an arrow. Show `one-way`, then step through it. Where does the walk get stuck, and which quote would help?
4. One unit of 4 buys 0.4 of 3. What does one unit of 3 buy of 4?
5. Show `both-ways`, then step through it. Which new arrow fixes the stuck walk?
6. You start with one unit of the source. What do you do to the amount when you follow an arrow?
7. Show `carry`, then stop when currency 2 is taken. What amount does it bring to currency 3? Why is it safe to skip it?
8. What does it mean when no currency is left waiting and you never took the target? Show `no-chain`. Could a target that has a quote also be out of reach?
9. How do you know, at the end, that no chain was missed?

## Traps

- **Using each quote one way only.** Ask: "Could you leave the source if its only quote points at it?" Let them run `reverse-trap`.
- **Multiplying by the same rate when going back.** Ask: "If one unit buys 4, what does the other side get for one of theirs?" Let them run `min-size`.
- **Never skipping a currency that has its amount.** Two linked currencies then add each other for ever. Let them run `no-path`.
- **Looking only for one quote that names both currencies.** Ask what to do when no quote does. Let them run `chain-deep`.
- **Returning 0 when no chain exists.** Let them run `example-3`.

## Prerequisites

- A graph stored as a list of links for each point, and a walk that visits each point once.
- Dividing one by a number to turn a rate over.
