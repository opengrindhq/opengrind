## Pattern

Count everything with a product, then subtract the ones that are too short. Those are counted with dynamic programming over their length.

## Key insight

Each run was typed with any number of letters from one up to all it shows, so the run lengths multiply. Only texts shorter than `k` must go, and they have fewer than 2000 possible lengths. Every run keeps its first letter, so only the extra letters need counting.

## Questions that lead there

1. Show `question`. Why does the lower text fit the screen? Name another one that fits.
2. How would you count with no cleverness at all? Show `every-text`, then step through it.
3. How many texts are there for eeeekk, without writing them out? And for forty runs of two letters?
4. The screen can hold half a million letters, but `k` is at most 2000. Is it easier to count the long texts or the short ones?
5. Which letters are in every text, whatever Riley meant? Show `always-there` up to the green letters.
6. So how many extra letters does a text need? What if there are already `k` runs? Now show the blue letters.
7. You want 2 extra letters after the k run. How many could the text have had before it? Show `window`, then step through it.
8. Why is the first box above left out at the last step?
9. Now pretend a run has no limit. How many ways can two spare letters be shared out? Show `line-up`.
10. Which of those six can't come from the screen? Show `past-limit`, then step through it.
11. Why does the run of four never need anything taken off?
12. Put it together. Show `spread`, then step through it.
13. What if two runs both went past their limits? How often was that text taken off?

## Traps

- **Dropping texts with exactly k letters.** Ask: "Is a text with exactly four letters allowed when we want at least four?" Let them run `stretch-to-k`.
- **Forgetting a run's limit.** Ask: "Can the screen kk come from three k's?" Let them run `example-4`.
- **Letting a run disappear.** Every run keeps at least one letter. Let them run `example-3`.
- **Not putting back what was taken off twice.** Ask what happens to a text where two runs went past their limits. Let them run `ab-repeated-to-2000`.
- **Writing out every text.** Ask how many there are when a thousand runs each have hundreds of letters. Let them run `long-runs-large`.

## Prerequisites

- Counting choices by multiplying.
- Prefix sums over an array.
- Binomial coefficients, for the last approach.
- Taking a remainder after adding and subtracting.
