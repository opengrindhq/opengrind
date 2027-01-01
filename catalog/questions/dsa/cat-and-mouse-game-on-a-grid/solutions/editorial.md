## Check every position again and again

Each animal's best move depends on what the other does next. And since both may stay put, a game can go on for a very long time.

It is tempting to compare distances: count the moves each animal needs to reach the food, and let the lower count win. The picture below shows why that fails, on the `race-trap` test.

<figure data-figure="race"></figure>

So the answer needs the whole game. Playing every line of it forward is hopeless, because each line branches at every move. But the same situations keep coming back, and there are not many of them. All that matters is the mouse's cell, the cat's cell, and who moves next. Call that a **position**. An 8 by 8 grid has at most 64 × 64 × 2 = 8,192.

Some positions are over already. For the others, two rules say who wins. The picture below shows them on the fourth example, a row of four cells numbered from 0.

<figure data-figure="two-rules"></figure>

Now sweep. Mark the positions where the mouse is on the food as won. Go over all the others, and mark every one that the two rules now settle for the mouse. Repeat until a sweep finds nothing new.

<figure data-figure="sweeps"></figure>

A position still holding 0 at the end is a cat win. The mouse has no move into a won position, or a sweep would have found it. On the cat's turn, at least one cat move ends on a 0 or on a cat win. So the mouse never forces its way to the food, and the turn limit gives the game to the cat.

The limit never cuts a real win short. A win found in sweep `k` takes at most `k` turns. In 2,000 random grids of up to 8 by 8, none needed more than 50 sweeps.

### Cost

Say the grid has `n` cells. There are about 2n² positions, and each has at most `rows + cols` moves. With `k` sweeps, that is O(k · n² · (rows + cols)) time. The results take O(n²) space.

Most of it is wasted. On the fourth example, the last three sweeps find two positions between them, yet each looks at nearly all of them again.

## Work backwards from the finished positions

A position can only change when one of its own moves leads to a position that has just been settled. So don't search for it. Go to it: every move can be undone, so the cells an animal could have come from are the cells it could move to.

Start from every finished position, where the cat or the mouse has already won, and put them all in a queue. Take one out, and step back to each position that could have led into it. The two rules become:

- If the settled result is good for the animal that made the move, the earlier position is settled the same way at once.
- If it is bad for that animal, take one off the earlier position's count of open moves. When the count reaches 0, every move loses, and the position is lost.

Each newly settled position joins the queue. The picture below runs this on the fourth example. Each step settles one position, tinted green, and the tinted cell in the other grid shows where the deciding move ends. Watch the start, row 2 and column 3 of the left grid: it is the last one settled.

<figure data-figure="backwards"></figure>

Walking a game backwards like this is called retrograde analysis. The walk is a breadth-first search that starts from many positions at once.

### Why it is correct

A result is written only when a rule proves it, so it is never changed. One good move proves a win, since the animal to move will pick it. Only a count of 0 proves a loss. Calling a position lost after its first bad move returns `false` on the fourth example, where the mouse wins.

Some positions may never be settled. On the `nobody-can-move` test, walls close in all three cells, so both animals can only stay. The queue runs empty and the start is still undecided. The mouse never reaches the food, so the answer is `false`.

Staying is a move, and the count must include it. Leave it out, and a count can reach 0 while the cat still has a safe choice.

### Cost

Each position enters the queue at most once, and taking it out walks at most `rows + cols` moves. That is O(n² · (rows + cols)) time, with no factor for sweeps. For an 8 by 8 grid it is about 8,192 × 15, or 120,000 steps. The results, the counts and the queue take O(n²) space.
