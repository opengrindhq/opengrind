## Sort, then count the changes

There are many ways to pick half of the candies, and trying them all is hopeless. We don't have to. We only need how many types she can taste, and two things limit that.

- **The bag.** She can't taste more types than it holds.
- **Her half.** Each candy she eats gives her one type, so `half` candies give at most `half` types.

She can always reach the smaller of the two. She takes one candy of each type until she runs out of types or out of candies. If types run out first, repeats fill the rest of her half.

Half of the candies is a division. The work left is counting the types.

Equal types can be scattered across the bag. Sort a copy, and they sit side by side. The first candy starts one type. After that, a new type starts exactly where a value differs from the one before it.

The picture below walks the fourth example, `candy_type = [4, 6, 4, 4, 9, 6, 4, 9]`. The dots are the four candies she eats. A dot turns green when a type gets it.

<figure data-figure="count-changes"></figure>

There are four 4s but only two 9s, and it makes no difference. The size of a pile never matters, only that the pile is there.

Start the count at 1, not 0. A bag of one type has no changes at all, and the test `all-equal` catches a count that starts at 0.

Sorting takes O(n log n) time, and the walk after it O(n). The sorted copy takes O(n) space. That is fast enough here, but the order itself is never used. We only want to know which types we have met.

## Hash set of types

To count types without sorting, keep a collection that holds each value once. Adding a value that is already there changes nothing. When the pass ends, its size is the number of types.

A collection like this, which finds a value by a number worked out from it, is called a hash set.

The picture below runs it on the first example, `candy_type = [5, 5, 8, 1, 8, 3]`. Each type in the set stands over one of the three candies she eats. Watch the last step: a fourth type arrives, and there is no candy under it.

<figure data-figure="collect-types"></figure>

So the answer is `min(number of types, half)`. In this bag her half is the limit. In the picture before it, the types were.

### Why it's correct

She can't do better than either limit, so the answer is at most the smaller one. Taking one candy of each type reaches it. So the smaller number is exactly the answer.

Both numbers are needed. Return only the number of types, and a bag of six different candies gives 6, though she eats three. The test `cap-at-half` catches it.

She may use her whole half. With two different candies she eats one and tastes one type. Taking one off the limit returns 0, and the test `two-candies-different` catches it.

### Cost

Each candy is added to the set once. An add takes constant time on average, so this is O(n) time. The set can hold every type in the bag, so it is O(n) space.
