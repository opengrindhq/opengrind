## Keep the definitions, then read the last line by rank

Reading a line from left to right isn't enough. In `2 + 3 * 4`, the `+` comes first but must wait. And a name such as `x` means nothing until a call gives it a value.

A tempting way out is to paste each body into the line that calls it. But the text can double with every call, and brackets go wrong easily. It is simpler to work with values.

### Keep each definition

A body can't be worked out when we meet it, because its names have no values yet. So we store it. The picture below reads the two definitions of the first example. Each one becomes a row of a table: name, parameters, body.

<figure data-figure="kept"></figure>

A **token** is one name, number or sign. Bodies are stored as lists of tokens, so spaces are gone from here on.

### Read a line by rank

A number may join a sum only when no `*` can still claim it. So we write one routine for each rank:

- `expr` adds and subtracts products. It asks `term` for each one.
- `term` multiplies single values. It asks `factor` for each one.
- `factor` reads one value: a number, a name, a call, something in brackets, or a minus sign and the value after it.

`expr` gets a product back only when `term` sees no `*` next. The picture below runs this on a line with both ranks. Watch the sum wait, with its sign, until the product beside it is finished.

<figure data-figure="waits"></figure>

Routines that call each other this way, one for each rank, are called **recursive descent**. Brackets need nothing new: `factor` calls `expr` for what is inside.

The loop in `expr` matters. Suppose that after a minus we called `expr` again for the rest of the line. The picture below shows that version on `10 - 3 - 2 - 1`, where it returns 8 and not 4.

<figure data-figure="right-first"></figure>

### Make a call

When `factor` reads a name with `(` after it, that is a call. It works out the arguments with `expr`, in the line it is already reading. Then it reads the stored body with the same three routines, and the body's value takes the place of the call.

The picture below follows `mix(3, 5)`. Watch the line change to the body of `mix`, and change back when that body ends.

<figure data-figure="arguments"></figure>

The body gets a new map from names to values, never the caller's. In this program both functions have a parameter `x`. The picture below shows the names each body sees, and what is left when `twice` ends.

<figure data-figure="own-names"></figure>

With one shared map, the call to `twice` would set `x` to 5, and the first example would return 5 and not 7.

The same program catches a second mistake. In the body of `mix`, `twice` is both a parameter and a function. So look for the `(` first, and look the name up as a parameter only when there is none.

### Why it is correct

`term` returns only at a token that isn't `*`, so every product is whole before a sum uses it. `expr` applies each sign to everything on its left, so equal ranks run from left to right. A body calls only functions from earlier lines, so the calls always end. Each one runs with exactly its own arguments.

### Cost

Every call reads its body once. With `c` calls and bodies of at most `b` tokens, that is O(c × b) time, plus one pass to cut the lines into tokens.

The stored program takes space for its own length. On top of that, up to `d` calls can be open at once, and each may be inside up to `b` brackets. So the open calls take O(d × b).
