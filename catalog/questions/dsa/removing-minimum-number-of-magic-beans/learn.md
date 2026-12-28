## Pattern

Sort, then try each item as the target in one pass. The order tells you how many items reach the target, so each cost is one multiplication and one subtraction.

## Key insight

Count the beans that stay, not the ones that come out. With the bags in size order, the target bag and every bag after it stay, all with the same number. So the beans that stay are a block: bags kept times the target.

## Questions that lead there

1. Show `question`. If every kept bag must hold 4 beans, what happens to the bag of 1? What happens to the bag of 7?
2. So once the target is fixed, is there anything left to choose?
3. Would a target of 5 ever beat a target of 6 here? Which bags does each one keep?
4. So which targets are worth trying? Show `every-target`, then step through it.
5. How much work is that for 100,000 bags of different sizes?
6. Look at the green beans in one step. How many are in each kept bag? What is the quickest way to count them all?
7. What do you need to know about the bags to say how many are kept, without looking at each one?
8. How could you arrange the bags so that count is free? Show `kept-block`, then step through it.
9. The size 4 comes up twice in `kept-block`. Why is the second cost higher, and why does it do no harm?

## Traps

- **Cutting every bag to the smallest size.** Ask: "Must a tiny bag stay in the game?" Let them run `smallest-target-trap`.
- **Keeping only the largest size.** Ask what trimming one big bag would save. Let them run `example-1`.
- **Emptying the small bags but not trimming the big ones.** Then the smallest target looks free. Let them run `example-2`, where the answer comes out as 0.
- **Leaving the target bag out of the count.** One bag alone should cost nothing. Let them run `lone-bag`.
- **Skipping the sort.** Ask whether the bags after this one are really big enough. Let them run `falling-ladder`, where the answer comes out negative.
- **A 32-bit total.** Ask how many beans 100,000 full bags hold. Let them run `random-large`.

## Prerequisites

- Sorting a list.
- Adding up a list once and reusing the total.
