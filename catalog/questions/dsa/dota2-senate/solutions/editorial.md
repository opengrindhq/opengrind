## Play the rounds one by one

A party can have more senators and still lose. What matters is who votes before whom, because a banned senator never gets to act.

So whom should a senator ban? The best choice is the next opponent due to vote. That opponent is the first who could ban one of the voter's party. Any other opponent votes later, so he can be dealt with later. If no opponent is left after him in this round, he bans the first one of the next round.

With that rule, we can play the game exactly as written. Keep a list of the senators who still have a vote. On each turn, search the seats after the voter, wrapping round to the start, and ban the first opponent found.

The picture below plays `DDRRRR`. Watch seats 2 and 3: they are banned before their turn, so they are skipped.

<figure data-figure="one-round"></figure>

One round is enough here. The two Dire senators ban two opponents, but two more Radiant senators are waiting behind them.

It is correct, because it is the game itself. The slow part is the search. Take one `D` followed by 9,999 `R`s. The first `R` still voting bans the `D`. Every `R` after him then looks at all the seats and finds nobody, which adds up to about 100 million looks.

Each round bans at least half of the senators unless it ends the game, so the list shrinks fast. The first round costs the most, at O(n²) time. The list takes O(n) space.

## Two lines of senators, pair the fronts

The search always finds the same person: the first opponent still waiting to vote. So don't search for him. Keep each party in its own line, in voting order, and he is always at the front.

Now compare the two fronts. The one with the earlier turn votes first, and he bans the other. The banned senator leaves for good. The winner has used his vote, so he goes to the back of his own line.

He also needs a new turn number. The first round uses turns `0` to `n - 1`, and the next round carries on from `n`. So a senator who votes at turn `r` votes again at turn `r + n`. That number is later than every turn already in line.

The picture below runs this on the same `DDRRRR`. Watch the third step. Dire's front senator now holds turn 6, so Radiant's turn 4 comes first.

<figure data-figure="fronts"></figure>

Each line is a queue: senators leave at the front and join at the back. When one line is empty, the other party has won.

### Why the earlier front always wins

Every senator ahead of the two fronts has already voted or been banned. So the earlier front really is the next to vote in the whole senate. The other front is the next opponent due to vote, which makes him the best one to ban.

### The trap: keeping the old number

Suppose the winner goes back with the number he just used. The picture below shows what happens to the same senators.

<figure data-figure="old-number"></figure>

The two Dire senators vote twice before seats 4 and 5 vote once. That version returns `"Dire"`, but the answer is `"Radiant"`. Adding `n` puts the winner behind everyone who has not voted yet.

### Cost

Each meeting bans one senator, so there are at most `n - 1` of them. Each takes constant work, so this is O(n) time. The two lines hold each senator at most once, so it is O(n) space.
