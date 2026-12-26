## The question {#question}

Mira is stuck on a crossword. She sends the letters she has and the gaps between them, and wants the likely words. Theo is playing a letter-tile game. He sends the tiles A, C, R and T, and wants the words they make.

Design the service that answers them both.

{{figure: question}}

Here's one problem to keep in mind. {{fig:corner-ring}} shows a corner of Mira's grid. Four words of four letters stand in a ring, and only the corner squares are blank.

A word's name says where it starts and which way it runs, so 1-Across starts in square 1 and runs across. 1-Down starts in that same square and runs down.

{{figure: corner-ring@blank}}

Plenty of words fit each place on its own. Which four fit together? Steps 4 to 7 work it out.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do people send the clue's words, or only the letters? | Only the letters and the grid's shape. Reading the clue can come later. |
| How many answers should come back? | Up to ten for each gap, the likeliest first. For a grid, one full filling too, if you find one. |
| What if a grid can't be finished in time? | Send what you have, and say it isn't finished. |
| For the tile game, do we pick the best place on the board? | No. They send tiles, and a length pattern if they have one. We send the words, most points first. |
| Is every answer in a dictionary? | No. Crosswords love names and phrases. The tile game takes only its own official words. |

So we're building three things. We fill one gap from a pattern such as ?OO?, where each ? is a missing letter. We find the words that a set of tiles can make. And we fill a whole grid, so that its words agree wherever they cross.

A quick search must stay quick while other people send hard grids. And an answer that isn't complete must say so.

We're not reading the clue's words, reading a photo of the puzzle, or finding the best move on a whole tile-game board.

## The numbers that matter {#numbers}

Four numbers decide this design. All come from assumptions, so agree on them first.

- **{{list_bytes}}.** That's the whole crossword list, {{list_words}} with their scores. It fits in one server's memory many times over.
- **{{goal_ms}}.** That's the longest any answer may take, on a slow day. Most take a small part of it.
- **{{searches_peak}}.** That's single gaps and sets of tiles at the busiest hour. It sounds like the hard part, and turns out to be little work.
- **{{grids_peak}}.** That's whole grids at the busiest hour. They are nearly all the work.

{{all-numbers}}

## Step 1: Find the words that fit one gap {#one-gap}

Mira sends ?OO?: four letters, with the middle two known. She wants the words that fit. Each ? is a **wildcard**, a mark that any letter may fill.

> Think first: The list has half a million words. What's the simplest way to find the ones that fit ?OO?

Read every word of that length, and keep the ones that fit. {{fig:pattern-scan}} holds the pattern against a few of them.

{{figure: pattern-scan}}

That sounds slow, so work it out. The whole list is only {{list_bytes}}. A server loads it into memory when it starts, and groups the words by length.

A search for ?OO? reads the four-letter group and no other. Even the largest group takes about {{scan_ms}} to read from end to end.

| Option | Verdict |
|---|---|
| A database table, searched with `LIKE '_OO_'` | Works at a cost: it still reads every word of that length, over the network, for a list that fits in memory |
| A tree of letters, walked from the first letter | Works at a cost: with a gap in front, it must follow every first letter |
| Read the group for that length, in memory | Our pick |

A database is usually quick because of an index: a sorted copy that finds words by how they start. That doesn't help here, since the first letter is the one Mira doesn't have.

The cost is that every server holds its own copy of the list, and must load it before it can answer.

Far more than ten words fit ?OO?. Which ten does Mira see?

## Step 2: Put the likely words first {#likely-first}

In alphabetical order, the first ten words that fit ?OO? all start with B or C. Mira's answer is DOOR, and she never sees it.

> Think first: Dozens of words fit ?OO?, and Mira sees ten. How do we choose them, without sorting on every search?

Give every word a score for how likely it is to be an answer. A job works the scores out each night, from two counts: how often the word was the answer in past puzzles, and how often people use it in writing. Past answers count for more.

The job then sorts each length group, best first. A search reads down its group, and stops at the tenth word that fits. {{fig:two-orders}} shows the same words in both orders.

{{figure: two-orders}}

A word's score doesn't depend on the search, so one order serves every pattern. The first ten that fit are the best ten, because every word below them has a lower score.

And nothing is sorted while Mira waits. To **precompute** is to work an answer out before anyone asks for it. Here, we precompute the order.

| Option | Verdict |
|---|---|
| Find every word that fits, then sort by score | Works at a cost: it reads and sorts for every search, to get the same ten words |
| Rank by how common a word is in writing | Works at a cost: crosswords use short words full of vowels, such as ERA, far more often than writers do |
| Score ahead of time, and keep each group best first | Our pick |

How do we know the scores are any good? Take puzzles that are already solved, hide some letters, and count how often the right word is in our ten.

The cost is that a score knows nothing about today's clue. So the right word may sit sixth, as DOOR does. And a new word has no past, so it starts on its use in writing alone.

This works while each letter has a known place. Theo's tiles can go in any order.

## Step 3: Find the words a set of tiles can make {#tiles}

Theo holds A, C, R and T. A word may use any of them, in any order, each tile once. Our search needs to know where the letters stand, and he doesn't.

> Think first: Theo's tiles can go in any order. How do we find his words without trying every order?

The tile game has its own official word list, so keep that list in a **trie**: a tree of letters, where words that start the same share a path. {{fig:letter-tree}} has five words in it, and a double border marks each letter where a word ends.

{{figure: letter-tree}}

Walk the tree from the top, and step only to a letter Theo still holds.

1. Start at C. Theo holds an A, so step to it. He holds no O, so skip that branch, and COT with it.
2. From CA, he can step to R. That ends CAR.
3. From CAR, he can step to T. That ends CART. He holds no E, so CARE is skipped.
4. Back at CA, his T is free again. Stepping to it ends CAT.

Each step uses up a tile, and backing out gives it back. Some sets hold a blank tile, which can stand for any letter but scores nothing. So the walk uses it only for a letter Theo has no tile left for. Where a length pattern gives a letter, only that branch is open, and no tile is used.

Then sort the words by points, counting 0 for a letter played with a blank. C is worth 3 here, and the others 1 each. CART comes first with 6 points, then CAR and CAT with 5.

| Option | Verdict |
|---|---|
| Try every order of the tiles, and look each one up | Works at a cost: thousands of orders for seven tiles, and each blank could be any of 26 letters |
| File each word under its letters in alphabetical order, and look up each set of tiles | Works at a cost: seven tiles make at most 127 different sets, but two blanks make about ten thousand, and a length pattern needs a second check |
| Read every short word, and count its letters | Works at a cost: it reads a large part of the list to find a few hundred words |
| Walk a trie, following only the tiles in hand | Our pick |

The second option is a fair answer in an interview. We pick the trie because the same walk also handles blanks and patterns.

The cost is a second list in memory, about {{tile_bytes}} as a trie. It changes only when the game's official list does.

Both searches answer one word at a time. A grid asks for words that touch.

## Step 4: Make two crossing words agree {#crossing}

Go back to Mira's ring, and take the best word for each place on its own. That's COOL for 1-Across and BEAN for 1-Down. They share a corner square. One wants C there, and the other wants B.

{{figure: corner-ring@best-words}}

{{fig:corner-ring}} does the same for all four places. Three of the four corners clash.

> Think first: 1-Across could be COOL, BOOK or DOOR. 1-Down could be BEAN or DEAL. What can we say about the square they share?

From here on, a **slot** is a place for one word. To keep the ring small, say our list has only twelve words that fit it, best first:

| Slot | Pattern | Words that fit |
|---|---|---|
| 1-Across | ?OO? | COOL, BOOK, DOOR |
| 1-Down | ?EA? | BEAN, DEAL |
| 2-Down | ?IS? | KISS, RISE, LIST |
| 3-Across | ?OS? | NOSE, LOSS, LOSE, LOST |

Look at the corner that 1-Across and 1-Down share. 1-Across can put C, B or D there. 1-Down can put B or D.

Only a letter that both allow can be right, so the square keeps B and D. COOL needs a C there, so COOL goes.

{{figure: shared-square}}

That's a **constraint**, a rule the two slots must meet together. Look at what the slots pass to each other in {{fig:shared-square}}. It isn't words. It's the letters each could put in the square, and there are never more than 26.

| Option | Verdict |
|---|---|
| Pick the best word for each slot, then fix the clashes | Breaks: changing one word to fix a corner can break the corner at its other end |
| Compare every word of one slot with every word of the other | Works at a cost: with thousands of words in each slot, that's millions of comparisons for one square |
| Compare the letters each slot could put in the square | Our pick |

So a grid needs a new part, a solver. And the solver needs every word that fits a slot, since the five hundredth may be the only one that agrees with its neighbours. Its scan can't stop at ten, even though Mira is shown only ten.

COOL is gone. But 1-Across touches 2-Down too, at its other end.

## Step 5: Let one change travel round the grid {#ripple}

2-Down starts in the square where 1-Across ends. LIST, at 2-Down, needs an L there, and COOL was the only word for 1-Across that ends in L.

> Think first: COOL is gone from 1-Across. What else can no longer be right?

{{fig:ripple-chain}} follows the change round the ring.

{{figure: ripple-chain}}

1. COOL went in step 4, because no word for 1-Down starts with C.
2. Nothing in 1-Across ends in L now, so LIST goes.
3. LIST was the only word for 2-Down that ends in T. So LOST goes from 3-Across.
4. Nothing else needed LOST, so nothing more changes.

The solver does this with a line of slots to recheck. At the start, every slot is in it.

1. Take a slot from the line. Drop its words that use a letter no longer allowed.
2. If one of its squares lost a letter, put the slot that crosses there back in the line.
3. Stop when the line is empty.

This is **constraint propagation**: one change is carried to every slot it touches. We'll call one run of it a ripple. It always stops, because words are only ever dropped, and a grid has only so many of them.

It also never drops a right answer. But that promise has two conditions. Every answer must be in our list, and every letter Mira typed must be right.

The cost is repeated work: in a full grid, a slot is often checked two or three times.

Every word left in the ring fits some word in each slot it crosses. But the first condition is about to fail. Mira's puzzle also has KORVA.

## Step 6: Cope with an answer we don't know {#unknown-answer}

KORVA is a singer who became famous this month, and she's the answer at 9-Across. Mira has three of the letters, and sends K?RV?. No word in our list fits.

> Think first: No word in our list fits 9-Across. By our rule, what happens to the slots that cross it, and what should happen?

A slot with no words allows no letters in its squares. So every word that crosses it goes too. Those slots are now empty, and they empty their neighbours. The ripple clears the grid, and Mira gets nothing for a puzzle that's fine.

But we haven't chosen anything yet. So an empty slot at this point tells us something: our list is missing a word, or a typed letter is wrong.

{{figure: empty-slot}}

So set that slot aside, as on the right of {{fig:empty-slot}}. It stops ruling out letters. Then put back every word that fits the letters Mira typed, and run the ripple again. The answer for 9-Across says "no word fits, check these letters".

Dropping one rule so the rest can still be met is **constraint relaxation**.

| Option | Verdict |
|---|---|
| Tell Mira the grid can't be solved | Breaks: crosswords often hold a new name, so many good puzzles would get no answer |
| Never drop a word, only lower its score | Works at a cost: it copes with any missing word, but the lists stay long and much less is ruled out |
| Set the empty slot aside, and start the ripple again | Our pick |

The cost is that the slot that runs empty isn't always the guilty one. Some wrong word may happen to fit where the missing answer goes. Then it can rule out right words next to it, and nothing tells us. Go deeper shows a case, and what we can do about it.

Mira's corner still has two or three words in every slot. Which ones go together?

## Step 7: Try a word, and take it back if it fails {#guess}

NOSE, at 3-Across, passed the ripple, and it can't be right.

It starts with N, so 1-Down must end in N. That's BEAN, and BEAN's B makes 1-Across BOOK. But NOSE ends in E, so 2-Down must be RISE, and RISE's R makes 1-Across DOOR. It can't be both.

> Think first: Every slot in the ring still has two or three words, and the ripple has stopped. How do we find the ones that go together?

The ripple checks two slots at a time, so it can't see a clash that runs right round the ring. To find those, we have to choose. Pick the slot with the fewest words left, put in its best word, and run the ripple. Three slots have two words left, so take 1-Across.

{{figure: guess-tree}}

1. Try BOOK, its best word. That forces BEAN and KISS. Now 3-Across must start with N and end with S, and none of its words do.
2. Take BOOK back, with everything it forced.
3. Try DOOR. That forces DEAL and RISE. Now 3-Across must start with L and end with E. LOSE fits, and the ring is full.

{{fig:guess-tree}} shows both tries. This is **backtracking**: try a choice, and take it back when it can't work.

In a bigger grid, the solver makes one choice after another. If a slot runs empty, the last choice clashes with the ones before it. So put everything back as it was, and try the next word in the slot we chose for.

When a slot has no words left to try, go back one more choice. When the very first slot has none left, there's no full filling to be had from our list, and the solver says so. When every slot has one word, leaving out any we set aside, the grid is full.

Start with the slot that has the fewest words, because a wrong choice there shows sooner. The other way is to try every mix of the words left. That's only 24 for this ring, but each extra slot multiplies it, and a full grid has dozens.

This has two costs. The first full filling found is often a good one, since each slot tries its best words first. But nothing proves it's the best, or close to it. And a wrong early choice may show only after thousands of later ones.

So nothing here says how long it takes.

## Step 8: Answer in time, even when a grid is hard {#deadline}

Most grids are full in a few dozen milliseconds. A nearly empty one can run for minutes, and we promised an answer within {{goal_ms}}.

> Think first: Some grids would take minutes. What do we send when time runs out, and how do we make sure we have it?

Give the solver a **time budget**, the most time one piece of work may take. Ours is {{solve_budget_ms}}. The solver looks at the clock between rechecks, and stops when the time is gone.

What does it send then? The half-filled grid is a poor answer, since its last choices are often wrong and about to be taken back. But the first ripple finished before any choice was made, and the solver makes its choices on a copy. So the ripple's lists are still whole.

{{figure: partial-answer}}

So Mira gets up to ten words for each slot, best first, and a note that no full grid was found in time. {{fig:partial-answer}} shows both answers. If the solver does fill the grid, it stops at once, and sends the filling with the lists.

Two cases need a note of their own. When the solver has tried everything and nothing fills the grid, the note says that no full grid fits our list. And a huge empty grid may use up the time inside its first ripple. Then Mira gets each slot's best ten by its own letters, marked "not checked against crossings".

Is {{solve_budget_ms}} the right size? The promise covers the whole trip. On a slow day, the network takes up to {{travel_ms}} both ways. A grid may also wait up to {{wait_ms}} for a free core, one of a server's processors.

Add the solving, and the longest trip is {{path_ms}}. {{fig:time-spent}} lays it out against the promise.

{{figure: time-spent}}

| Option | Verdict |
|---|---|
| Run it in the background, and tell her when it's done | Works at a cost: she needs a word or two to get going, not a full grid ten minutes later |
| Send the lists at once, and the filling when it's ready | Works at a cost: it feels quicker, but the app must take two answers to one question. A good next step |
| Keep looking for a better filling until the time is gone | Works at a cost: every easy grid would then cost as much as the hardest one |
| Stop at the time budget, and send the ripple's lists | Our pick |

The cost is a weaker answer. A listed word fits its crossings, but may belong to no full filling, as NOSE did. So the answer has to say which kind it is.

One grid may now hold a core for the whole budget. Theo's search shares that server.

## Step 9: Keep quick searches out of the grids' queue {#two-fleets}

A search needs {{search_ms}} of a core. A hard grid holds one for {{solve_budget_ms}}. When a burst of grids takes every core, Theo's search has to wait behind them.

> Think first: Theo's search takes a fraction of a millisecond. Why might he wait far longer than that, and what do we change?

Any server can answer any request, because each holds the whole list. So growing is easy. Put a load balancer in front, which hands each request to a server, and add servers.

But split them into two fleets. Search servers take gaps and tiles. Grid servers take grids, one at a time on each core that solves, and the rest wait in a short line.

A burst of grids then fills only the grid servers. {{fig:waiting-line}} shows Theo in the same burst, before and after.

{{figure: waiting-line}}

This is a **bulkhead**, named after the walls inside a ship: trouble in one part can't sink the other.

| Option | Verdict |
|---|---|
| One fleet, with more servers | Works at a cost: a half-busy server rarely has every core taken, but in a burst a search still stands behind grids |
| One fleet, with a core on each server kept for searches | Works at a cost: it stops the waiting, but a solver that runs out of memory still takes the searches down with it |
| Save every answer in a cache, a store of recent answers | Works at a cost: a search is as cheap as looking up its saved answer, and two half-filled grids are seldom the same |
| Two fleets, each sized for its own work | Our pick |

The kept core is a fine start. Two fleets buy more: each is sized and released on its own, and a bug in the solver can't reach the searches.

How big is each fleet? A grid takes {{grid_ms}} of one core on average, with the hard ones counted at the full budget. At peak, that keeps {{grid_cores}} busy. All the searches together need {{search_cores}}.

{{figure: work-share}}

The busier the servers, the more often a grid arrives to find every core taken. So we plan for half busy at peak, and add a spare to each fleet. That comes to {{grid_servers}} for grids, and {{search_servers}} for searches.

The cost is two fleets to look after.

And sometimes grids will still come faster than we can solve them. So the line is cut at {{wait_ms}}, and a grid still waiting then gets no solving. It gets each slot's best ten by its own letters, marked as not checked, as in step 8. That's one quick search for each slot, and each grid server keeps one core free for it.

As {{fig:work-share}} shows, nearly the whole bill is grid cores. What are they doing all that time?

## Step 10: Recheck a slot without reading its words {#bitmaps}

Those {{grid_cores}} mostly do one thing. They read a slot's words again, a letter at a time, to see which ones still fit.

> Think first: A recheck asks which of thousands of words have B or D in one square. Can we find out without reading the words?

Turn the check round. Number the words of one length, best first. Then for each letter in each place, keep a **bitmap**: a row of bits, one for each word, set to 1 if the word has that letter there.

{{figure: bit-rows}}

{{fig:bit-rows}} does it for four words: COOL, BOOK, DOOR and BEAN.

1. "B first" is 0 1 0 1, and "D first" is 0 0 1 0.
2. Combine those two with OR, and you get B or D: 0 1 1 1.
3. The words that 1-Across has left are a bitmap too: 1 1 1 0.
4. Combine the two with AND, and you get 0 1 1 0. That's BOOK and DOOR.

A processor combines 64 bits in one step, so it checks 64 words at once, and never looks at a letter. The other direction works too. A square can still hold B if B's bitmap and the slot's own bitmap have a 1 in the same place.

The answers don't change. And because the words are numbered best first, the first ten 1s in a slot's bitmap are its best ten words.

The trie from step 3 wouldn't help here. It skips a branch when an early letter is wrong. A rule about the last square rules nothing out until the end, so the walk visits nearly every branch.

What does it save? A usual grid now takes {{bitmap_easy_ms}}, not {{easy_ms}}. A hard one still uses its whole budget, so its cost doesn't move. {{fig:cores-before-after}} shows the two kinds apart.

{{figure: cores-before-after}}

Together, that takes the busy cores down to {{grid_cores_bits}}, about half. So {{grid_servers_bits}} do the work of {{grid_servers}}. And within its budget, a hard grid now gets to try far more words, so more of them end up full.

The cost is about {{bitmap_bytes}} more memory on each grid server, and a solver that's harder to read. {{grid_servers}} with plain lists would also do. If you skip this step, name the servers it costs you.

The list itself is still the one we started with, and KORVA still isn't in it.

## Step 11: Add this week's words without stopping {#new-list}

KORVA is in every newspaper now, so she should be in tomorrow's list. But grids are being solved all night, and we can't change the list under them.

> Think first: KORVA must be in tomorrow's list. What goes wrong if we add her to the list a solver is using now?

A bit in a bitmap stands for a place in the list. Put KORVA in the middle, and every word after her moves down one. A grid that's half solved would then read the wrong words.

So never change a list. Replace it. Each night, the job builds a complete new list, with yesterday's published answers and the names our editors approve.

It saves the list as a file with a version number. A saved copy that's never changed, only replaced, is a **snapshot**. The tile game's list is kept apart, so KORVA never reaches it.

Every few minutes, and when it starts, each server looks for the newest approved list. When there's a new one, the server changes over on its own, as {{fig:list-switch}} shows.

{{figure: list-switch}}

1. The server loads the new list beside the old one. A grid server also builds its bitmaps.
2. It points new requests at the new list, in one move.
3. A grid already being solved finishes on the list it began with.
4. When the last of those is done, the old list is dropped.

| Option | Verdict |
|---|---|
| Add the word to the list in use | Breaks: the bits stand for places in the list, so a half-solved grid would read the wrong words |
| Restart each server on the new list | Works at a cost: each one is out of use while it loads, and the grids it held are lost |
| Load the new list beside the old, then switch | Our pick |

The cost is room for two lists while a server switches, which is small. For a few minutes, two servers may also give different answers, so each answer carries its list's version.

A bad list would reach every server, so a new list isn't approved yet. One server loads it on trial, still answering from the old one. It solves a few hundred finished puzzles with letters hidden, and counts how often the right word is in its ten. If that's about as often as with the old list, or better, the list is marked approved.

If not, no other server loads it. The last few lists are kept, so going back is the same switch.

If the night job fails, nothing breaks. The servers keep yesterday's list, and we're a day late with new names.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. {{fig:flow-search}} follows Theo's tiles.

{{figure: flow-search}}

{{fig:flow-grid}} follows Mira's grid.

{{figure: flow-grid}}

And {{fig:flow-list}} follows a new list to the servers.

{{figure: flow-list}}

Each request brings its whole puzzle, so any server of the right kind can take it. All we keep about a player is a count of their requests this minute, in the load balancer. {{fig:stores}} lists what each part does keep.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the grid. The quick searches are easy to finish and easy to overbuild. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what comes in, how many answers, what happens when time runs out |
| 9 | Steps 1 to 3: one gap, ranking, tiles |
| 14 | Steps 4 to 7: crossing words, the ripple, a missing word, trying and taking back |
| 10 | Steps 8 and 9: the time budget and the two fleets |
| 7 | Steps 10 and 11: bitmaps, and a new list each night |

Work the list's size out early. It's the sum that shows storage isn't the problem. Save the cores for step 9, where they decide something.

Expect a push on one of these. Each is answered under Go deeper.

- Is the filling you found the best one?
- What if a wrong word happens to fit where the missing one goes?
- How would you use the clue's words?
- What if thousands of people send the same grid at once?
- What happens when more grids come than you can solve?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one gap, and added one need at a time.

1. One gap: read the words of that length, best first, in memory.
2. Tiles in any order: walk a tree of letters.
3. Words that cross: compare letters, let each change ripple, then try a word and take it back.
4. A word we don't have: set its slot aside.
5. A grid that takes too long: stop on time, and send the ripple's lists.
6. Grids that crowd out searches: two fleets, then bitmaps to halve the work.
7. New words: a whole new list each night, loaded beside the old.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Looking for the best filling, not the first {#best-filling}

Give a filling the sum of its words' scores. The solver stops at the first full filling. That's often a good one, but nothing says how far it is from the best.

To look for the best one, keep going after the first, but drop choices that can't win. After each choice, add up what the filling has so far, and the best score still left in every open slot. That's the most this choice could ever reach.

{{figure: cut-branch}}

In {{fig:cut-branch}}, a filling worth 31 is already in hand. COOK can reach 29 at most, so everything under it is dropped. ROOF could reach 34, so it's worth a look. Dropping a choice whose best ending can't win is **branch and bound**.

We leave this off by default. It makes easy grids cost more, for a score that is only a guess anyway.

One rule we do keep on. Crosswords rarely use a word twice, so when the solver tries a word in one slot, it drops that word from every other.

### When a wrong word hides a missing one {#hidden-gap}

Step 6 works when the missing answer's slot runs empty. {{fig:hidden-gap}} shows a slot that doesn't.

{{figure: hidden-gap}}

The true answer is JAZZO, a new band that isn't on our list. But JAZZY fits JAZZ?, so the slot isn't empty. It allows only Y in the shared square. So DOE goes from the slot that crosses it, and DOE was right.

We can't prove this has happened, but we can soften it. For each slot, the answer can also show a few words that fit the letters and not the crossings, marked as such. DOE is then still on the screen.

A wrong letter that Mira typed does the same harm. So the note on an empty slot also names the letters to check.

There's a limit on how many slots we set aside, say four, since each one starts the ripple again. Past it, we send each slot's best ten by its own letters.

### Using the clue's words {#clue-words}

The clue is the best evidence we don't use. It changes one thing in the design: the score of each word in a slot, before the ripple starts.

Look first in past clues. The same clue, or nearly the same, often had the same answer. Search the old clues for the closest few, and raise the score of any of their answers that fit the pattern.

For the rest, a language model can propose words from the clue. That takes far longer than our whole time budget for a grid of clues. So run it on its own, after the first answer has gone out, and send better lists when it's done. Its words are only suggestions: each must still fit the letters.

The rest of the design stays, since the solver doesn't care where a score came from.

### When thousands send the same grid {#same-grid}

Step 9 turned down a cache, since half-filled grids are seldom the same. One case is different. When a popular puzzle comes out in the morning, many people send it with only a few letters in, and those grids do repeat.

So keep a small cache of recent grid answers on each grid server. Its key, what we look an answer up by, is the grid's squares, its letters and the list's version. A new list then never returns an old list's answer.

Save only answers that had the full time budget. On a busy morning, some are cut short, as the next part shows. Save one of those, and everyone would get the weaker answer until the next list.

The load balancer picks the server from that same key, so equal grids meet on one server. If that server's line is long, it hands the grid to another one.

{{figure: same-grid}}

A cache doesn't help the first rush, though. Thousands ask before the first answer is saved. So when a grid arrives and the same one is already being solved, it waits for that solve. Letting one piece of work answer everyone who's waiting for it is **request coalescing**.

### More grids than we can solve {#overload}

A big puzzle day may bring twice the grids we planned for. Give up the least useful work first.

1. **Shorten the time budget.** When grids start to wait, cut it to a quarter. Usual grids still finish. Some hard ones get only lists.
2. **Skip the solving.** A grid that has waited {{wait_ms}} gets each slot's best ten by its own letters. The core that each grid server keeps free does it, so the line can't block it.
3. **Limit each player.** The load balancer counts each player's requests this minute. Past a set number, a program sending grids all day is told to slow down.

In every case Mira gets words, and a line that says how far they were checked.

Then add servers. Watch how long grids wait, not how busy the cores are, since the wait is what people feel. A new server must load its list and build its bitmaps before it takes a grid, so start before the line is long.

A grid server can also die halfway through. It holds nothing that matters but the work. The load balancer sees the broken connection, and tries one other server, in what's left of the time. If that one dies too, the grid itself may be the cause. Then the app says it couldn't solve this one, and that looking up a single gap still works.

A server can also hang, with its connection still open. So the load balancer waits {{hang_ms}} at most, which is all the promise leaves after the network. That's too late to try another server, so the app says the same. And the load balancer sends that server nothing more until it answers a test request.

### Two blank tiles, and a smaller tree {#blank-tiles}

A blank may step to any letter, so each one widens the walk. With two, most branches are open near the top of the tree. They close again once both blanks are used. It's still our longest search, so measure it.

The words found can run to thousands, so keep the best ten as the walk goes, rather than sort them all.

Many words end alike: -ING, -ED, -ER. A trie stores each of those endings again and again. A **word graph** stores each shared ending once, and the walk stays the same. It takes much less memory, but {{tile_bytes}} is small already.

Another language is another pair of lists, with its own scores and its own letters. One tile there may hold two signs, so store a word as a list of tiles, not of characters.
