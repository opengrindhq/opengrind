## Try each count in turn

Every km eats bananas, and how many depends on how many trips cross it. But the number of trips depends on how many bananas you carry on.

The tempting plan is to carry the whole stock every time. The picture below walks it on 13 bananas, loads of 4 and 3 km. Watch the first km: the fourth trip carries 1 banana and eats it on the way.

<figure data-figure="take-all"></figure>

So sometimes it pays to leave bananas behind. How many? It is easier to choose how many should *arrive*, then work out what that needs.

Look at one km. Say a known number of bananas must get past it. The picture below counts what each trip drops on the far side.

<figure data-figure="one-km"></figure>

A trip that comes back drops `capacity - 2`. The last one stays, so it drops `capacity - 1`. So `trips` trips drop at most `trips × (capacity - 2) + 1` bananas. To get `need` past the km, divide `need - 1` by `capacity - 2` and round up, with at least one trip.

Each trip crosses out, and all but the last cross back. That eats `2 × trips - 1`. Add it to `need`, and you have the number needed one km earlier. Repeat until you reach the start.

The picture below does this for 3 bananas arriving. Watch the crossings grow towards the start.

<figure data-figure="walk-back"></figure>

Nothing cheaper exists. Fewer trips can't drop enough, and more trips only eat more. Needing fewer bananas past a km never means needing more before it. So the smallest need at each point gives the smallest need at the start.

Now ask for 1, then 2, then 3, until the start needs more than we have. The picture below runs it.

<figure data-figure="every-count"></figure>

Each count walks the whole road, so this takes O(answer × distance) time and O(1) space. With 100,000 bananas, loads of 10,000 and 15,000 km, 6,331 bananas arrive. That is about 95 million steps, which is too slow.

## Walk back from the goal and search the count

A larger count never needs fewer bananas at the start. So the counts split once: those that fit come first, then those that don't. We want the last one that fits.

Try the middle count. If it fits, no smaller count can be the most. If it needs too many, every larger count does too. Either way, one walk settles about half of what is left. This is binary search on the answer.

The picture below runs it on the same 13 bananas. Watch which side each try crosses out.

<figure data-figure="halve-counts"></figure>

The walk can stop as soon as the need passes the stock. That is why the second row may show a number reached before the start.

### Why it's correct

The answer is always between `low` and `high`. 0 can always arrive, and no more than `bananas` can. A middle count that fits stays in the range, and one that doesn't is removed.

Since `low` can stay on `mid`, round the middle up. With `low = 1` and `high = 2`, rounding down tries 1 again and again, and the loop never ends.

The return trips are easy to forget. Counting only the trips out gives 5 instead of 3 on the first example.

### Cost

The search makes about log₂(bananas) tries, at most 17 for 100,000 bananas. Each walks up to `distance` km, so this is O(distance log bananas) time. Only a few numbers are stored, so it is O(1) space.

### One walk is enough

Carrying everything fails only on a small last load. Go from the start, fill every full load, and take a last partial load only if it holds more than 2 bananas. If the stock is less than one load, take it all. That leaves the most bananas after every km, so one pass gives the answer in O(distance) time.
