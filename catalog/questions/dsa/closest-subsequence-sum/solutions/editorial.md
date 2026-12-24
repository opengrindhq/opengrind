## Subset sums of two halves, then two pointers

Every number is either kept or left out, and no rule tells us which. A number that overshoots the goal may be saved by a negative one later on.

The simplest way is to try every choice. That is always correct. But each number doubles the choices, so 40 numbers give 2^40, about a trillion sums. We need to avoid making most of them.

### Cut the list in the middle

Whatever you keep, part of it comes from the left half of the list and the rest from the right half. So its sum is one left sum plus one right sum. The picture below cuts the fourth example in two and lays out every choice.

<figure data-figure="two-parts"></figure>

The grid holds every choice, but its two sides are short. For 40 numbers, each half has 20, so each side has at most 2^20 sums, about a million. Two million sums are easy to list. The trillion cells between them are the part to avoid.

### List the sums of each half

Start each half with one sum, 0, for keeping nothing. Then take its numbers one at a time. Keep every sum you have, and add a copy of each with the new number in it.

<figure data-figure="half-sums"></figure>

### Walk the two lists

Now sort both lists. Start with the smallest left sum and the largest right sum, and compare their total with the goal:

- **Below the goal:** this left sum already has its largest partner. Any other partner gives a total no higher, so no closer. Move `i` up to the next left sum.
- **Above the goal:** this right sum already has its smallest partner. Any other gives a total no lower. Move `j` down to the next right sum.
- **Equal to the goal:** the gap is 0, and nothing beats that. Stop.

Watch what each total crosses out. The totals go up and down, and so do their gaps, so remember the smallest gap seen.

<figure data-figure="walk"></figure>

Seven totals settled sixteen choices. When a total lands on the goal, the walk ends even sooner, as it does on the first example.

<figure data-figure="exact"></figure>

Splitting the problem in two and joining the halves like this is called **meet in the middle**. The walk that joins them is the two pointers technique.

### Why nothing is missed

Each step drops one left sum or one right sum. It does so only when every pair that sum still has is no closer than the total just measured. So the closest pair is either measured or tied with one that was.

It's tempting to look up a partner for each left sum instead, and stop at the first right sum that is big enough. The best partner may be just below it. The test `neighbour-below-trap` catches this:

<figure data-figure="one-side"></figure>

A lookup does work if it checks both neighbours. With a binary search for each left sum, that costs about the same as the sorting.

### Cost

With `n` numbers, each half has about 2^(n/2) sums. Listing them takes O(2^(n/2)) time. Sorting a list of that length adds a factor of `n`, so the total is O(2^(n/2) × n). The walk drops one sum at each step, so it takes at most about two million steps for 40 numbers.

Both lists are stored, which takes O(2^(n/2)) space. That is the price of the speed: trying every choice one by one needs almost no memory.
