## Guess the word that splits the rest best

You may get only ten guesses, and the list can hold a hundred words. So each reply has to rule out many words at once.

Start with what a reply says. Guess `gutter` and get 2. The secret then shares exactly 2 places with `gutter`. A word that shares 1 is out. A word that shares 4 is out as well, because as the secret it would have replied 4.

So count how many places each word left shares with the guess, and keep only the words whose count equals the reply. The secret always passes this test, so it is never thrown away. The picture below does this on the fourth example, always guessing the first word left.

<figure data-figure="list-order"></figure>

The replies are used well, but the guesses are chosen badly. `temple` shares no place with any other word, so its reply ruled out only itself. On the hundred words of `greedy-trap`, list order needs 11 guesses, and the limit is 10.

### Choose the guess by its worst case

We can work out what a guess would leave before making it. Take each word left as the secret in turn, and note the reply it would give. Words with the same reply form a group. Whatever reply comes back, its group is what stays possible.

We don't know which reply will come, so plan for the largest group. That is the guess's worst case. Guess the word whose largest group is smallest.

The picture below tries every word as the guess. Watch the orange cells: they are the largest group in each row.

<figure data-figure="choose"></figure>

Planning for the worst outcome like this is called minimax: make the maximum loss as small as possible. Then repeat it on the words left. The picture below plays the whole example.

<figure data-figure="best-split"></figure>

### Why it always ends, and what it doesn't promise

A wrong guess shares all 6 places with itself, and the reply was lower. So it never stays, and the list shrinks each round. The secret always stays, so with enough guesses it is found.

This is a greedy choice: it looks one guess ahead, not at the whole game. So it can't promise ten guesses for every list. Take 26 words where no two share a place. Each guess then rules out only itself. On the tests it fits easily: `greedy-trap` takes 5 guesses.

Keep words by equality, never by "at least the reply". A guessed word shares 6 places with itself, so "at least" keeps it. On `secret-last`, that mistake guesses the same word until the tries run out.

### Cost

With `n` words left, a round compares every pair, and each comparison reads 6 letters. That is O(n²) time per guess, about 10,000 comparisons at first. The list of words left takes O(n) space.
