## Split every timestamp into numbers

Comparing two times is easy. The hard part is the range: `Day` or `Year` changes what counts as inside, at both ends.

Start with the direct way. Split a timestamp at its colons and turn the fields into numbers. Keep only the fields down to the granularity: one for Year, two for Month, up to six for Second.

Then compare the two lists from the largest field down. The first field that differs decides, and the smaller ones no longer matter. That is how we compare dates by hand. A log is inside when its list is at least start's and at most end's.

The picture below asks for a Month range that crosses a new year. Watch log 3: its month is smaller than start's, but its year is later.

<figure data-figure="fields"></figure>

Comparing the fields one by one, each on its own, would drop log 3. The test `month-across-new-year` catches that.

A `retrieve` reads all `n` logs and sorts the `k` ids that match, so it takes O(n + k log k) time. A `put` takes O(1), and the logs take O(n) space. With 500 calls, the worst case is about 250 logs read 250 times, or 62,500 reads. That is fast enough, but every read splits and converts the same timestamp again.

## Shorten each timestamp and compare text

The numbers aren't needed. Every field has a fixed width and leading zeros, so the text is already in time order. The picture below compares two logs one character at a time.

<figure data-figure="order"></figure>

So ignoring the smaller fields means dropping the end of the text. Each granularity stops at a fixed column, with the colons counted:

| Year | Month | Day | Hour | Minute | Second |
|---|---|---|---|---|---|
| 4 | 7 | 10 | 13 | 16 | 19 |

Cut start, end and every log at that column. In the picture below, the first two steps ask about the same start and end. Only the cut moves, and the answer changes.

<figure data-figure="cut"></figure>

The kept part of a timestamp is called a prefix: the first characters of a text.

### Why it's correct

Two kept parts are equal exactly when the times agree in every field that counts. Otherwise the first character that differs lies in the largest field that differs, and the zeros make its digits line up. So text order on the kept parts is time order down to the granularity. Two comparisons, both allowing a tie, then test the range exactly.

The common mistake is to cut only some of the texts. The picture below tries three ways on the first example's Day range. The tests `month-across-new-year` and `year-spans-months` catch the two wrong ones.

<figure data-figure="missed"></figure>

Two smaller traps remain. A strict "less than" for end loses the whole end unit, as `hour-end-inclusive` shows. And logs can arrive in any id order, so sort the ids before returning them. The test `ids-out-of-order` checks that.

### Cost

The growth is the same as before: O(n + k log k) time for a `retrieve`, O(1) for a `put`, and O(n) space. What we save is the splitting and converting on every read, and most of the code.

For far more logs, keep them sorted by timestamp. Binary search, which halves the list at each look, then finds both ends of the range without reading every log.
