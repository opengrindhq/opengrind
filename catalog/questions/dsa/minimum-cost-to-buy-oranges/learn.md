## Pattern

Dynamic programming over weights. Find the lowest price for each weight, from light to heavy, and reuse the lighter answers.

## Key insight

The lowest price for a weight is the last packet's price plus the lowest price for the kilos before it. That lighter weight is already worked out. It may hold the same packet, so a type can repeat.

## Questions that lead there

1. Show `question`. Which packets can we buy, and how many of each?
2. Which packet would you buy first, and why? Show `gap` and step through it. What went wrong with that plan?
3. If no packet is a safe first pick, what do you have to try?
4. After the first packet, what question is left?
5. Show `tries` and step through it. At each step, what do the kilos left cost, and what does this packet add? Which weight comes up again in orange? What does that suggest?
6. Does the lowest price for 4 kg depend on how we came to need 4 kg?
7. Show `boxes` and step through it. Which boxes does each new box read? Why are they always final by then?
8. Why do the odd weights get a cross? What should the code return for one of them?
9. Stop at box 8. What does box 4 already hold? Why may the same packet be bought again?

## Traps

- **Buying each type once.** Ask: "Can you buy two of the same packet?" Let them run `reuse-trap`.
- **Lowest price for each kilo first.** Ask: "What does that packet leave, and what does the gap cost?" Let them run `ratio-greedy-trap`.
- **Reading -1 as a price.** Ask: "What does -1 say about that packet?" Let them run `unavailable-trap`.
- **Forgetting that a weight may be impossible.** The answer is then -1, not the huge number that marks the box. Let them run `odd-weight-no-answer`.
- **Skipping a price of 0.** A free packet is still sold. Let them run `free-kilo`.

## Prerequisites

- Recursion: solving a problem through a smaller one of the same kind.
- Filling a row of boxes from left to right using earlier boxes.
- Finding a small example where a tempting rule fails.
