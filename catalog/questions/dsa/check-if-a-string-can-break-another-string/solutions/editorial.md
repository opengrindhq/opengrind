## Match each letter by searching

Both strings can be rearranged, so any letter may sit opposite any other. Trying every arrangement is hopeless: even ten letters have millions of orders.

But the order itself doesn't matter, only who sits opposite whom. Take one direction at a time. For `s2` to break `s1`, every letter of `s1` needs its own partner in `s2`, the same letter or a later one.

So search for a partner, one letter at a time. Several may do. Take the earliest one that is late enough, because a later letter may be needed for a harder place.

The picture below runs this on the fourth example. It first asks whether `s1` breaks `s2`, then the other way round. Watch the `f`: no letter of `s1` can go opposite it. Then each letter of `s1` fills a whole row of the grid with looks.

<figure data-figure="match-each"></figure>

This gives the right answer, but each letter searches the whole other string. That is O(n²) time. With 100,000 letters it means about 10 billion looks. The marks for used letters take O(n) space.

## Sort both, then compare position by position

The search keeps looking for the earliest letter that will do. If both strings run from earliest letter to latest, that letter needs no search. The earliest letters go opposite each other, then the next earliest, and so on.

So sort both strings and walk them together. At each position, the string with the earlier letter has fallen behind. It can't break the other. Equal letters rule out nobody.

The picture below walks the same example. Watch the two directions on the right: both start out possible, and one is crossed out at position 1.

<figure data-figure="walk"></figure>

One walk checks both directions. The answer is `true` if at least one is still possible at the end.

### Why one bad position is enough

If a string is never behind, the sorted order is itself a rearrangement that breaks the other. That half is easy.

The other half needs a reason. Suppose a sorted string is behind at one position. Could a cleverer arrangement still work? No, and the picture below shows why on `cat` and `dog`. Each grid holds every possible pair for one direction.

<figure data-figure="one-short"></figure>

When one letter is too early, so is every letter before it. And they are too early for every later letter of the other string too. That crosses out a whole block, and the columns it covers are always one row short. No arrangement can fix that.

### Where it goes wrong

- Comparing the strings as given fails on `bead` and `face`. Each has a later letter somewhere, but `face` rearranged does break `bead`.
- Checking only whether `s1` breaks `s2` fails on `ba` and `cd`.
- Checking only the first and last sorted letters fails on `aabc` and `abbb`. The gap is at position 1.

### Cost

Sorting takes O(n log n) time, and the walk after it is O(n). The sorted copies take O(n) space.

There are only 26 letters, so we could count each letter instead of sorting. That brings the time down to O(n), as a follow-up may ask.
