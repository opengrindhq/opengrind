## Recursive reader with a stack of scopes

The same name can have two values in one expression. In `(let x 2 (add (let x 3 x) x))`, the `x` inside the inner `let` is 3, and the `x` after it is 2. So each time we meet a name, we must know which value counts there.

### One function reads one expression

First forget the names. An `add` can't be worked out until both its values are known, and each value may be a long expression itself.

But every part follows the same rules as the whole. So we write one function that reads exactly one expression, from the current place in the text, and returns its value:

- **An integer:** return it.
- **A name:** look it up and return its value.
- **An `add` or `mult`:** call the same function twice, then combine the two values.
- **A `let`:** call the function for each pair, then for the body, and return the body's value.

Each call stops right after its own expression, so the next call starts in the right place. A reader built this way is called a recursive descent parser.

One spot needs care. Inside a `let`, a name can start a new pair, or it can be the body. If the next part is `)`, nothing follows the name, so it is the body.

### Where the names live

The first idea is one table that maps each name to its value. A `let` writes its names there, and a read looks them up. The picture below runs it on the third example. Watch the first value of `x`.

<figure data-figure="shared"></figure>

The inner `let` wrote over a value that was still needed. So this run returns 6, but the answer is 5.

So give each `let` a table of its own. When a `let` opens, its empty table goes on top of the others. When it ends, that table goes, and everything below it is just as it was. The part of the text where a name has its value is called its scope, so this pile is a stack of scopes.

The picture below runs the same example. Watch the top table when the last `x` is read.

<figure data-figure="tables"></figure>

The code never has to remove a table by hand. Each `let` makes a new list, the old tables plus its own, and passes that list to the calls inside it. When its call returns, the list goes too.

### Looking up a name

A name may have been set by a `let` further out. So check the top table first, then the one below it, and stop at the first table that has the name. The picture below does this on the fourth example.

<figure data-figure="outward"></figure>

### Why it is correct

At every moment, the pile holds one table for each open `let`, the innermost on top. So the first table that has the name belongs to the innermost open `let` that set it. That is the rule in the question.

The order matters. Start from the bottom table instead, and on `(let a 1 (let a (add a 1) (let a (mult a 10) a)))` every `a` reads as 1. That returns 1, and the answer is 20.

The pairs need the same care. Each one must be in the table before the next expression is read. In `(let u 5 v (mult u 2) w (add u v) w)`, `v` needs `u`, and `w` needs both.

### Cost

Say the text has `n` characters, and at most `d` `let`s are open at once. Each part of the text is read once. Reading a name checks up to `d` tables, and opening a `let` copies a list of up to `d` tables. So the time is O(n × d).

The space is O(n × d) at most, because each open `let` keeps its own copy of the list. The C++ version copies the tables' contents too, so it also pays for every name they hold. With 2,000 characters, about 200 `let`s can be open at once, so both stay small.
