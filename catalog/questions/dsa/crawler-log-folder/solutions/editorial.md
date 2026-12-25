## Track the depth

The log is full of folder names, and it is tempting to remember them all. We could keep the whole path: add each name on the way down, and drop the last one on each move up. The answer is then how many names are left.

That works, but look at what we use at the end. Not the names, only how many there are. That number is the depth: how many folders below the main folder the user is.

So we keep the depth and nothing else. It starts at 0, and each move changes it by at most one:

- A name such as `b/` goes one folder deeper, so add one.
- `./` stays in the same folder, so change nothing.
- `../` goes up one folder, so take one away. In the main folder it does nothing, so the depth stays at 0.

The picture below runs this on eight moves. The main folder is the top row, and each move adds a column. Watch the second `../`: the user is already at the top, so the path stays level.

<figure data-figure="walk"></figure>

### Why it's correct

The depth starts right, and each kind of move changes it exactly as it changes the user's place. So it is right after every move, and at the end too.

The way back takes exactly that many moves. No move climbs more than one folder, so fewer can't be enough. And `../` climbs one each time, so that many always do it.

### Two ways to get it wrong

**Taking one away in the main folder.** The count goes to -1, a folder that doesn't exist. From then on it is too low. The picture below runs this slip on the second example.

<figure data-figure="above-main"></figure>

It returns 0, but the user is inside `b/`, so the answer is 1.

It doesn't help to fix a negative count at the end. Here the final count is 0, which looks fine. The check belongs inside the loop, at each `../`.

**Treating `./` as a folder.** It ends in a slash like a name does, so "anything but `../` goes down" counts it. On `d1/`, `./` that returns 2, but the answer is 1.

### Cost

Each move is read once and takes constant work, because a move has at most 10 characters. That is O(n) time for `n` moves. We store one number, so it is O(1) space. Keeping the whole path would take O(n) space.
