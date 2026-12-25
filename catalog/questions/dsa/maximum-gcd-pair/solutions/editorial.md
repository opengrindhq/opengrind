## Try every pair

The largest GCD can hide in any two elements, near or far apart, large or small. So the simplest way is to work out the GCD of every pair and keep the largest.

The picture below does this on the first example. Each cell of the grid is one pair of positions.

<figure data-figure="every-pair"></figure>

Every pair gets a cell, so none is missed. Two equal elements at different positions are a pair like any other.

A list of 10,000 elements has about 50 million pairs. Each GCD takes a few divisions of its own, at most about log V, where V is the largest value. That is O(n² log V) time, which is too slow. The space is O(1).

## Try each answer from the top down

Most of that work goes into pairs with a small GCD. We only want the largest one.

So turn the question round. Don't ask each pair for its GCD. Ask each possible answer whether it has a pair.

Call that possible answer a candidate, `d`. **If two elements are both multiples of `d`, then `d` divides both, so their GCD is at least `d`.** We need no GCD at all, only the number of elements that are multiples of `d`.

Finding them is quick. First count how many elements have each value. Then look up `d`, `2d`, `3d` and so on, up to the largest value, and add up those counts. This is known as counting multiples.

Start at the largest value, since a GCD is never larger than either element. Walk down, and stop at the first candidate with two elements.

The picture below runs this on `[7, 9, 10, 12, 13]`. Watch the blue cells spread out as `d` gets smaller.

<figure data-figure="walk-down"></figure>

### Why it's correct

Say the walk stops at `d`. Two elements are multiples of `d`, so some pair has a GCD of at least `d`. Could a pair have a larger GCD, `g`? Then `g` divides both its elements, and the walk would have stopped at `g` first. So `d` is the answer.

The walk always stops. Every element is a multiple of 1, and the list has at least two.

### Where it goes wrong

**Taking the two largest values.** They may share nothing but 1, as the picture below shows.

<figure data-figure="top-two"></figure>

**Dropping equal elements.** In `[6, 6, 1]` the two 6s are a pair, and their GCD is 6. The count for 6 is 2, so the walk stops at once. Without the second 6, the answer comes out as 1.

**Comparing neighbours only.** In `[4, 3, 8]` both neighbouring pairs give 1. The best pair is 4 and 8, with GCD 4.

### Cost

Candidate `d` looks up at most `V / d` values. Added up over every candidate, `V + V/2 + V/3 + …` is about V log V. For V = 100,000 that is about 1.2 million lookups, against 50 million GCDs.

Counting the elements takes one pass, so the time is O(n + V log V). The counts take O(V) space. That is the price, and it only pays while the values stay small.
