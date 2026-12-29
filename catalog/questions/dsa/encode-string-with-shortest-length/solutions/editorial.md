## Try every cut and every repeat

A repeat can hide anywhere in the string, and there can be another one inside it. We can't tell from the letters alone which ones to use.

The picture below shortens the fourth example, `aaaaabaaaaab`. Watch how the part inside the brackets becomes a question of its own.

<figure data-figure="two-ways"></figure>

Call any run of neighbouring letters a piece. There are only three ways to write one:

- **Plain letters.** This is always allowed.
- **Two sides joined.** Cut the piece somewhere, and write each side in its shortest form.
- **One repeat.** If a shorter part fills the piece exactly, write the count, then the part's shortest form in brackets.

The sides and the part are smaller pieces, so the same function solves them. Try every cut and every repeat, and keep the shortest result.

This is correct, because every encoding has one of those three forms. The picture below runs it on just three letters, `aab`. Watch how often the single letters come back.

<figure data-figure="every-cut"></figure>

Each extra letter about triples the calls, so this takes O(3^n) time. That is hopeless for 100 letters. The calls go at most `n` deep, and each holds a few strings, so the space is O(n²).

## Fill a table of answers for every piece

The calls repeat because there are so few different questions. A piece is fixed by its first and last place, and 100 letters have only 5,050 pieces. So solve each piece once, and keep its answer in a table.

For the repeat, we need the shortest part that fills a piece exactly. The picture below finds it for `abab`, with one text search.

<figure data-figure="double"></figure>

If the copy only matches after sliding the full length of the piece, no shorter part fills it.

The shortest part is enough. A longer one, such as `abab` twice, is that same part repeated. Putting more copies inside the brackets never makes the answer shorter.

Now fill the table. Take the letters one at a time as the last letter, and start with the shortest piece that ends there. Every smaller piece we need is then already in the table.

The picture below does this for `aaaaab`, the part we met inside the fourth example. From the second letter to the fifth, each step has a repeat to try. Watch when it starts to pay.

<figure data-figure="pieces"></figure>

Solving every piece of a string from the smaller pieces inside it is called interval dynamic programming.

### Why it is correct

Each piece takes the shortest of the same three forms, with every cut tried. The two sides of a cut don't affect each other, so the best join uses the best form of each. The same holds for the part inside the brackets.

Three near-misses are common:

- **Only looking at the whole string.** `aaaaaaaaaabxyz` doesn't repeat as a whole, but its first ten letters do.
- **Leaving the part in plain letters.** On `aaaaabaaaaab` that gives `2[aaaaab]`, 9 characters. The answer has 8.
- **Taking every repeat.** `2[a]` is longer than `aa`. A repeat has to win on length.

### Cost

There are about `n²/2` pieces, and each has up to `n` cuts. Joining two strings takes up to `n` steps more, so the time is O(n⁴). The search for the repeating part stays within that. The table holds about `n²/2` strings of up to `n` letters, which is O(n³) space.

We could store only lengths and the winning choice, and build one string at the end. That saves the joins, but it isn't needed for 100 letters.
