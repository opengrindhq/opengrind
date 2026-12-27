## Split the lines, then pair each row with the header

Each name is written once, at the top of the text. The JSON needs it again in every object. So each field has to find its name, and the text gives only one clue: where the field stands in its row.

Start with the lines. Cutting the text at every newline looks like enough: the first piece is the header, and the rest are rows. The picture below runs that wrong version on the fourth example. Watch what the empty pieces turn into.

<figure data-figure="blank-rows"></figure>

An empty piece still gives one empty field when it is cut at commas. So a blank line becomes an object, and so does the nothing after the last newline. The fix belongs before any row is built: keep only the pieces that hold at least one character.

The picture below does that. Compare the blank line with `cup,`. Both have something missing, but only one of them is a row.

<figure data-figure="keep-lines"></figure>

Now the names. Every row lists its fields in the header's order. So the field at place 1 always belongs to the name at place 1. Cut the header at its commas once. Then cut each row the same way, and walk the two lists side by side. This walk is often called a zip.

The picture below builds both objects. Watch the last step, where the field is empty but still has its place.

<figure data-figure="pair-up"></figure>

The pairs, and then the objects, go into lists. The commas are added at the end, by joining each list. A join puts commas only between items, so no comma is left over, and an empty list gives `[]`.

### Why it is correct

The filter removes only pieces with no characters, and those are exactly the blank lines. Every other line after the header is a row, and each gives one object, in order. Inside a row, place decides the name, and both lists have the same length. So every field gets its own name, and the keys come out in header order.

### Two traps

**Losing empty fields.** Some split calls drop empty pieces at the end of a line. In Java, `"cup,".split(",")` gives one field, not two, so `qty` has no value. Passing `-1` as a second argument keeps them. Test `empty-edges` has one row that starts with an empty field and one that ends with one.

**Writing numbers without quotes.** Every value is a string. In test `leading-zeros`, the code `007` would lose its zeros if it were turned into a number.

### Cost

Let `n` be the length of the text and `m` the length of the answer. Cutting reads each character a fixed number of times, and building writes each character of the answer a fixed number of times. That is O(n + m) time.

The two are counted apart because names repeat. A long name in the header is written again for every row, so `m` can be much larger than `n`.

The pieces and the objects are all stored before the final join, so the space is O(n + m) too.
