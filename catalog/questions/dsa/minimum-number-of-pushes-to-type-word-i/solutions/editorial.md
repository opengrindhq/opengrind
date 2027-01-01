## Put each letter on the emptiest key

There are countless ways to lay out the letters, and we need the cheapest. But one fact makes this easier than it looks: all letters in the word are different. Each one is typed exactly once, so no letter deserves a cheap place more than another.

Only the places matter. The first place on a key costs one push, the second costs two, and so on. So take the letters one at a time, and put each on a key that holds the fewest letters. That is the cheapest free place on the whole keypad.

The picture below does this for `zyxwvutsr`. Each column is a key, and each row is a push cost. Watch what happens when the ninth letter arrives.

<figure data-figure="emptiest"></figure>

The first eight letters cost one push each. The ninth finds every key taken and costs two, so the total is 8 + 2 = 10.

Taking the cheapest free place each time is a greedy method: make the best choice now, and never undo it.

### Cost

Each of the `n` letters looks at all eight keys. Eight is fixed, so this is O(n) time. We store one number for each key, which is O(1) space. It is fast enough, but the search through the keys is work we can skip.

## Work out the cost from the letter's position

Look at the order in which the places filled up. The one-push row filled from key 2 to key 9, then the two-push row began. It will always go that way, whatever the letters are.

So each row takes eight letters, and a letter's position in the word tells us its row. Count positions from 0. The letter at position `i` has `i` letters before it, and they fill `i // 8` whole rows. Here `//` divides and drops the remainder. The letter lands in the next row, so it costs `i // 8 + 1` pushes.

The picture below shows this on an 18-letter word, all in a single step. Each place shows the position of its letter. Watch which positions share a row.

<figure data-figure="rows-of-eight"></figure>

The three rows cost 8 × 1, 8 × 2 and 2 × 3 pushes. That makes 8 + 16 + 6 = 30.

### Why no other layout is better

There are eight keys, so at most eight letters can cost one push. At most eight more can cost two, and so on. Our layout uses every place in a row before it starts the next. To move a letter to a cheaper row, another letter would have to come down and pay at least as much.

Swapping two letters changes nothing, because each is typed once. That is why we never need to sort the word or look at its letters.

Two slips break this:

- **Seven keys instead of eight.** Keys 2 to 9 are eight keys. On `hgfedcba` the answer is 8, but rows of seven give 9.
- **Counting positions from 1.** Then the eighth letter costs 8 // 8 + 1 = 2 pushes, one too many. The same word gives 9 again.

### Cost

Each letter takes one division and two additions. That is O(n) time and O(1) space.
