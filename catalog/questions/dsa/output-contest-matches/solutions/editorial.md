## Search for each match

The rule for one match is short: strongest against weakest. The hard part is the later rounds, where a unit is no longer a number but a piece of text such as `(1,8)`.

The simplest way is to follow the rule word for word. Beside each unit's text, keep the number of its strongest team. For every match, read the whole list and find the strongest and the weakest unit not taken yet. Write them as `(strongest,weakest)`. When every unit has a match, the matches become the new list.

The picture below plays 8 teams, the second example. Watch the grey: it shows every place read to make one match.

<figure data-figure="search"></figure>

It is correct, because it does what the statement says. But each match reads a whole list. In the first round, `n / 2` matches read `n` places each. For 65,536 teams that is about 2 billion reads in round one alone, so this is O(n²) time. The lists hold every team once in each round, with brackets around them, so the space is O(n log n).

## Pair round by round

Look at where the search found its units. It was always the first place still free and the last place still free.

In round one that is easy to see: the list is 1, 2, 3, up to `n`. The next list keeps the same order. The strongest unit makes the first match, the next strongest makes the second, and so on. So the matches come out strongest first, with nothing to sort. The picture below writes each unit's strongest team under it, round by round.

<figure data-figure="order"></figure>

So nothing has to be searched. In a list of `m` units, match place `i` with place `m - 1 - i`, for every `i` in the first half. Those matches are the next list. Moving inward from the two ends of a list like this is called two pointers.

The picture below plays the same 8 teams. Each step now touches two places.

<figure data-figure="ends"></figure>

### Why it is correct

When we reach place `i`, every place before it is taken, and so is every place after `m - 1 - i`. The list runs from strongest to weakest, so these two are the strongest and the weakest unit left. The left one is stronger, so writing it first also puts the right team on the left.

### Two easy mistakes

Pairing neighbours, first with second, makes the two strongest units meet at once. With 4 teams it returns `((1,2),(3,4))`, but the answer is `((1,4),(2,3))`.

Sorting the units each round looks careful, but they are text. As text, `10` comes before `2`. With 16 teams, team 1 then meets team 9 instead of team 16. The list is in order already, so leave it alone.

### Cost

The rounds have `n / 2`, then `n / 4`, then `n / 8` matches, `n - 1` in all. But a match is not constant work, because it copies the text of both units.

One round copies every team number once, plus the brackets and commas. A number has up to log n digits, so a round copies O(n log n) characters. There are log n rounds, which gives O(n log² n) time. The answer itself has O(n log n) characters, and we keep only two lists at a time, so the space is O(n log n).
