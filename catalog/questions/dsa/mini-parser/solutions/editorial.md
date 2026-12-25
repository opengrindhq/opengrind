## Split the inside at top-level commas, then recurse

A comma separates two items, but of which list? In `[1,[-2,3],4]`, the middle comma belongs to the inner list. The text has to be cut without tearing that list apart.

Take off the outer brackets and read what is left. Add one to a count at each `[`, and take one away at each `]`. A comma cuts the outer list only when the count is zero.

The picture below makes the cuts for that text. Watch the count at each comma.

<figure data-figure="outer-commas"></figure>

Each piece is a complete text for one item. So the same function can parse it: a piece that starts with `[` is cut again, and any other piece is an integer. This is recursion, a function calling itself on a smaller input.

<figure data-figure="pieces"></figure>

One case needs care. For `[]`, nothing is left between the brackets. That means no items, not one empty item, so return an empty list without cutting.

### Cost

Every list copies and scans its own text. A character inside `d` lists is scanned up to `d` times, so the time is O(n · d) for a nesting depth of `d`. The copies waiting in unfinished calls can take O(n · d) space too.

## Read left to right, keeping the open lists

We scan an inner list again because the first scan only looked for its end. Can one scan build it as well?

It can, if we always know which list the next item goes into. That is the list opened last and not yet closed. And a `]` always ends that same list, because an inner list closes before the one around it.

So the last list opened is the first one finished. A stack, where the last thing put on is the first taken off, keeps exactly that order. There are four kinds of character:

- `[` puts a new empty list on the stack.
- A digit or a minus sign joins the number being built.
- `,` completes that number, if there is one, and adds it to the top list.
- `]` does the same, then takes the top list off. That list goes into the one below. If none is below, it is the answer.

The picture below reads the same text. Watch which list is on top when each item arrives.

<figure data-figure="open-lists"></figure>

A text with no bracket is a single integer, so return it before the loop. No list would ever be open to hold it.

### Why it's correct

After each character, the stack holds exactly the lists still open, each with its complete items so far. Every item joins the innermost open list, in the order it is written. When the last `]` comes, the outer list has everything.

The near-miss is adding a number at every comma. A comma after a `]` has no number before it, so an empty text would be turned into an integer. That fails on `[1,[-2,3],4]`. The same mistake at a `]` fails on `[]`.

### Cost

Each character is read once and does constant work, so the time is O(n). The stack holds one entry for each open list, which is O(d) space besides the result.

The C++ version pays a little more. There, `add` stores a copy of the finished list, so an item inside `d` lists is copied about `2d` times. The other three languages add a reference to the same object.
