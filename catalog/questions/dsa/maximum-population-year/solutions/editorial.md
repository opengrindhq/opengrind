## Count each year

Everyone has their own birth and death year, so no single entry tells you when the most people were alive together.

The simplest way is to take one year and ask everyone: are you counted here? A person is counted if they were born in that year or before, and die after it. The number who say yes is the population. Do this for every year from 1950 to 2050. Keep a year only when its population beats the best so far, so a tie keeps the earlier one.

The picture below runs this on the first example, `logs = [[1975, 1980], [1977, 1982], [1981, 1985]]`. Each green or grey cell is one question, and the first column stands for every year up to 1974. Watch 1978 and 1979.

<figure data-figure="count-each"></figure>

No year is skipped, so the answer is right. The cost is O(Y × n) time, where `Y` is the 101 years and `n` the number of people, and O(1) space. At the limits that is about ten thousand questions, which is fast enough. An interviewer will still ask you to do better.

## Write down only the changes

In 1978 and 1979 nobody was born and nobody died. We asked everyone again and learned nothing. The population changes only in a birth year or a death year.

So keep an array `change` with one number for each year. For each person, add 1 in the birth year and take 1 away in the death year. The picture below does this for the same three people.

<figure data-figure="record"></figure>

Now go through the years in order with a running total that starts at 0. Add each year's change to it, and you have that year's population. Watch the last row turn orange: each change is added once.

<figure data-figure="total"></figure>

The populations match the ones we counted year by year, but no person was asked about any year.

An array of changes like this is called a difference array. The running total over it is a prefix sum: the sum of every number up to this one.

### Why the total is right

Take one person and one year. Before the birth year, they have added nothing to the total. From the birth year on, they have added 1. From the death year on, they have added 1 and taken it away, which makes 0. So the total counts exactly the people alive in that year.

### The two traps

The first trap is the death year. The picture below shows code that counts people in the year they die, on `logs = [[1980, 1990], [1990, 2000]]`. Watch 1990.

<figure data-figure="death-year"></figure>

It returns 1990 instead of 1980. In the difference array, taking 1 away one year after the death makes the same mistake. Done right, 1990 gets one death and one birth. Its change is −1 + 1 = 0, so the population stays 1.

The second trap is the tie. If you write `>=` instead of `>`, a later year replaces an equal earlier one. On `[[1960, 1965], [1970, 1975]]` that returns 1974 instead of 1960.

### Cost

Each person writes two numbers, and each year's change is added once. That is O(n + Y) time and O(Y) space for the array. At the limits it is a few hundred steps instead of ten thousand.
