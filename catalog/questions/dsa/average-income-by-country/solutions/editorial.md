## Read everyone again for each country

One country's average is easy: add its incomes, count its people, divide. The hard part is that the people of every country are mixed together.

So take the countries one at a time. List the different names in order. For each name, read all the people and use only those who belong to it.

The picture below runs this on the first example. Watch the grid: every country costs a whole row of reads.

<figure data-figure="reread"></figure>

It is correct, because every country sees all of its people. But with `n` people and `k` countries it reads `n · k` people. In the largest test, 100,000 people share about 43,000 countries, so that is over 4 billion reads. The time is O(n · k + k log k), where sorting the names is the second part. The space is O(k).

Most of those reads are wasted. We look at a person from `pe` while working on `ch`, and throw the income away.

## Tally each country once

When we read a person, we already know which country they belong to. So use the income right then, whoever's turn it is.

An average needs only two numbers: a total and a count. Both are easy to update when one more person arrives. So keep both for every country at once, and one pass over the people is enough.

A hash map stores them. It goes straight from a country's name to its number, with no search. We use one map for the totals and one for the counts.

In the picture below, watch the two entries that change at each step.

<figure data-figure="tally"></figure>

Now each country has its two numbers. Sort the names, then divide each total by its count. The next picture starts where the last one ended.

<figure data-figure="divide"></figure>

### Why it's correct

Each person is added to one country's total and count, and to no other. So after the pass, each pair of numbers covers exactly that country's people. We divide only then, when nobody is left to add.

Division must wait because a stored average forgets how many people it stands for. The picture below shows a shortcut that keeps only averages, on the test `two-countries-typical`. Watch the third person from `ua`.

<figure data-figure="only-averages"></figure>

Three more things can go wrong:

- **Rounding.** The average is rounded down, never to the nearest. On `rounding-trap`, 5 / 2 must give 2.
- **Overflow.** In `one-country-big`, the incomes add up to almost 10¹⁴. That is far past a 32-bit integer, so C++ and Java keep the totals in a 64-bit one.
- **Order.** Sort the names themselves, not the finished strings. A space comes before `=`, so sorting the strings would put `new zealand=5` ahead of `new=5`. The name `new` should come first.

### Cost

The pass does constant work for each person, which is O(n). Sorting `k` names takes O(k log k), so the time is O(n + k log k). Names have at most 20 characters, so comparing or looking one up counts as constant work. The maps and the answer hold one entry for each country, which is O(k) space.
