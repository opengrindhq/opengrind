## Play the rounds

Counting one round is easy: it plays one match for every pair of teams. The hard part is that every round has a different size, and some rounds have a bye.

The simplest way is to do what the question says. Add half the teams, rounded down, to the total. Then work out how many teams start the next round, and repeat until one is left.

The picture below plays the second example, 11 teams. Watch how the coloured boxes of one row become the number of teams in the next.

<figure data-figure="rounds"></figure>

It is correct because it follows the rules one by one. Each round has `n // 2` matches. Then the winners move on, and the team with the bye joins them if there is one.

**The trap is forgetting the bye.** The next picture plays 9 teams and keeps only the winners. It finds 7 matches instead of 8.

<figure data-figure="lost-bye"></figure>

**Another trap is counting rounds.** With 5 teams there are 3 rounds, but 4 matches, because the first round has two.

Each round leaves about half the teams. That is about log n rounds of constant work, so O(log n) time and O(1) space. The largest cup, 200 teams, takes only 8 rounds.

## Skip the rounds

The rounds make this look harder than it is. Stop asking how many matches each round has. Ask what one match does to the cup.

A match has two teams and one loser, and the loser is out. So **every match puts exactly one team out**, in any round, whether or not there is a bye.

The picture below plays the 9 teams again, with every bye kept. Watch the columns: each match writes its number in the column of the team that lost it.

<figure data-figure="loser"></figure>

At the end, 8 teams are out, so there were 8 matches. The version that forgot the bye missed match 8, the one team 9 lost. With `n` teams, the answer is `n - 1`.

### Why it is exact

No match is left out, because each one has a loser. No team is counted twice, because a team that has lost never plays again. And only the champion never loses. So matches and teams put out pair up exactly, one to one.

A bye changes nothing: no match is played, and no team is put out. It doesn't matter who wins or who gets the bye, either. That is why the question can leave them out.

With one team, nobody has to be put out. The answer is `1 - 1 = 0`, and returning `n` itself would be wrong there.

### Cost

One subtraction, whatever the input: O(1) time and O(1) space. For 200 teams the time saved is tiny. What we really save is the work of getting odd and even rounds right.
