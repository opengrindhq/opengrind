## Pick one letter at a time

Each place in the answer follows two rules at once. The cases must take turns, and each case must be in alphabetical order.

Start with one place. Its number decides the case: places 0, 2, 4 want lowercase, and places 1, 3, 5 want uppercase. The order decides the letter: the smallest unused one of that case. If that case has run out, take the smallest unused letter of the other case.

So fill the answer from left to right and search for each letter. The picture below does this on `gTcRad`.

<figure data-figure="pick"></figure>

Every place gets the only letter it can have, so this is correct. But each of the `n` places costs a search of the whole string. That is O(n²) time. For 100,000 letters it is about 10 billion looks, which is too slow. The marks for used letters and the answer take O(n) space.

## Split by case and merge

The slow version asks the same question again and again: which letter comes next in this case? Sorting answers it once for all places.

Look at who has to be in order with whom. Lowercase letters are only ordered against lowercase letters, and uppercase against uppercase. The two cases never affect each other's order. So put each case in a list of its own, and sort each list.

<figure data-figure="split"></figure>

Now the next letter of either case is always at the front of what is left. No search is needed. Read both lists from the front with one position `i`. Add the lowercase letter at `i`, then the uppercase one, and move on.

Watch what happens in the picture below when the uppercase list ends.

<figure data-figure="merge"></figure>

When one list runs out, the turns are over. The rest of the other list is already sorted, so it follows as it is. At most one list has letters left, so the code needs no check for which one. The loop for the finished list simply does nothing. Joining two sorted lists by reading both from the front is called merging. Here we take turns instead of comparing the two front letters.

### Why it's correct

Every letter goes into exactly one list, and every item of both lists is added once. So no letter is lost or repeated. Each list is read from front to back, so each case stays in order. And each pass adds lowercase first, so the turns are right.

The common mistake is to stop when the shorter list ends. In Python, `zip` does exactly that. On `abcAB` it returns `aAbB`, and the `c` is gone.

### Cost

Splitting and merging each touch every letter once. Sorting the two lists costs the most, so the whole thing is O(n log n) time. The two lists hold `n` letters between them, and so does the answer, so it is O(n) space.

Only 26 different letters exist in each case, so we could count each letter instead of sorting. That brings the time down to O(n). With 100,000 letters, sorting is already fast enough.
