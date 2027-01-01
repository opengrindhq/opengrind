## Search the list for every day

The answer needs a token for every day, but the list only names the blocked ones. It is in no order, and it may repeat a day.

So ask about each day in turn. Search the list for it. If it is there, the day is blocked and shows its number. If it isn't, the day is free, and it gets an `X` while bookings are still wanted.

The picture below runs this on the fourth example, `occupied = [5, 2, 2, 7]` with `m = 3`. Each column is one day, and each tinted cell is one comparison. Watch the free days: their columns are always tinted to the bottom.

<figure data-figure="search-list"></figure>

It is correct, because every day is checked against the list. If the days run out before `m` are booked, the answer is `No schedule`.

But a free day costs a search of the whole list. With `n` entries and `D` days, this takes O(n × D) time. At 100,000 of each, that can reach billions of comparisons. The tokens take O(D) space.

## Mark the blocked days, then scan once

Each search asks the same kind of question: is this day blocked? Read the list once and write the answers down, and no day needs a search again.

Keep the blocked days in a hash set, a collection that says whether it holds a value in one quick lookup. A yes/no array with a slot per day works just as well.

Count the free days on the way. Start with every day free, and take one off each time a **new** day is blocked. The picture below does this. Watch the second 2.

<figure data-figure="mark-days"></figure>

Now we know whether a schedule exists before writing anything. If fewer than `m` days are free, return `No schedule`.

Otherwise, walk the days from 1 to the last. A free day gets an `X` while fewer than `m` are booked. Every other day shows its number. The next picture starts from the marked calendar. Watch day 6: it is free, but no booking is left for it.

<figure data-figure="book-days"></figure>

Taking each free day as it comes, without looking ahead, is called a greedy scan.

### Why it's correct

The question asks for the first `m` free days. The walk meets the days in order, so the free days it books are exactly those. The count was checked first, so the walk always finds all `m`.

The trap is the repeated day. Taking the list's length as the number of blocked days counts it twice. On `occupied = [3, 3, 3, 6]` with `m = 4`, that leaves 6 − 4 = 2 free days, and a valid request is refused. Days 1, 2, 4 and 5 are really free.

### Cost

Each list entry is read once and each day is visited once, so this is O(n + D) time on average. The blocked days and the tokens take O(D) space.
