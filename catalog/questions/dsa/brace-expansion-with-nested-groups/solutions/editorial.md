## Rewrite one group at a time

A comma means "or", and side by side means "and then". The hard part is that groups sit inside groups, so we can't cut the string at every comma.

The first closing brace helps. Go back from it to the nearest opening brace, and the group between them has no group inside it. Its commas are easy to split.

So write a copy of the whole expression for each option, with the option in place of the group. Then do the same to every copy. A copy with no braces left is a word. Put it in a set, which keeps each word once, and sort at the end.

The picture below runs this on `{a{b,c},ab}d`. Watch how often `abd` turns up.

<figure data-figure="copies"></figure>

It is correct, because every option of every group gets its copy. But the option `ab` was copied for `b` and again for `c`, though that choice changes nothing in it.

Nesting makes this much worse. With fourteen groups inside each other, each adding one letter, it finishes 16,384 copies to find at most 15 words. If it writes C copies, each up to `n` characters long, the time is O(C × n). The words take O(W × n) space for W distinct words, and the copies waiting at each level add O(n²).

## Parse with recursive descent, keeping sets

Options of a group don't affect each other. So work out the words of each part once, and combine finished sets:

- Parts side by side are **joined**: every word of the front with every word of the back. This is called a Cartesian product.
- The options of a group are **put together** into one set. This is a union.

The code needs one function for each rule. `parse_union` reads options until the commas stop. `parse_product` reads the parts of one option, left to right. When it meets an opening brace, it calls `parse_union` for the inside of the group and waits for the set that comes back. Functions that call each other to follow the shape of the input are called a recursive descent parser.

The picture below reads the same expression. Each box is a part, and it fills with its words once that part has been read. Watch what a comma does, and what its absence does.

<figure data-figure="each-part"></figure>

### Why it's correct

A letter stands for itself. Each bigger part is built from smaller parts by exactly the rule in the statement: join or put together. So if the smaller sets are right, the bigger one is right, all the way up to the whole expression.

`parse_product` starts with one empty word, so the first part has something to join. Starting with no words at all would give no words forever.

### The trap

Two options can give the same word. The run below keeps lists in place of sets, and nothing notices.

<figure data-figure="kept-twice"></figure>

The test `same-twice-then-letter` checks this on `{a,a}b`: lists return `ab` twice. Sets drop the repeat as soon as the options are put together.

### The cost

Reading takes one pass over the string. The real work is making words, and the answer itself can be long: `{a,b,c}` written eight times stands for 6,561 words.

If P words are made by all the joins and unions, each at most `n` letters long, the time is O(P × n), plus the cost of keeping words sorted. The space is O(S × n), where S is the most words held at once.
