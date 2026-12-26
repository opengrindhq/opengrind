## The question {#question}

A shop's analysts share one price table. Several teams edit it every day. Design the system that records every change, so any past version can be given back exactly. When two teams' edits are combined, no edit may be lost without someone being told.

{{figure: question}}

Here's one problem to keep in mind. The Lamp costs 40. Mira works in Costs, and raises it to 44 because the supplier did. Tom works in Promotions, and cuts it to 36 for his spring sale.

Both press Save. What should the Lamp cost now, and who should hear about it? Steps 8 and 9 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the table, and how much does a save change? | {{rows}}, about {{table_bytes}}. A save changes about {{rows_per_save}}. |
| What does "exactly" mean for a past version? | The same rows and values, however long ago. A report must be able to say which version it used. |
| Does every row have a key that never changes? | Yes, an item code. We'll use the item's name. |
| May the system settle a clash between two teams? | No. It shows both values, and a person decides. |
| Do teams see each other's edits as they type? | No. They see them only when someone brings them in. |
| Does the price table stand alone? | Start with one table. Later, several may change together. |

So the system records every save, with who made it, when and why. It gives back any past version exactly, and lets each team work apart from the others. And it combines two teams' edits, and shows every clash to a person.

Combining two teams' work may take minutes, or wait a day for a person.

We're not building live typing in the same cell, fast sums over the prices, or a way to work out what a price should be.

## The numbers that matter {#numbers}

The table is {{table_bytes}}. We can't copy all of it at every save, or read all of it to see what changed.

There are {{saves_per_day}}. What each save writes adds up. But it's a small rate for a database, so one database can put every save in order.

A save changes {{rows_per_save}}. Nearly all of the table is the same from one version to the next, so versions should share it.

{{all-numbers}}

## Step 1: Share one price table {#one-table}

Several teams read and change the same prices. Start with the simplest design that lets them.

> Think first: What's the simplest way for several teams to share and edit one price table?

Keep one database table with a row for each item, behind a price service. An analyst opens the prices, edits them, and presses Save. The service writes the changed rows in place.

Now run the Lamp through it.

1. Mira opens the table. The Lamp is 40.
2. Tom opens it too, and also sees 40.
3. Mira saves 44.
4. Tom, still looking at 40, saves 36.

```sql
UPDATE prices SET price = 44 WHERE item = 'Lamp';  -- Mira
UPDATE prices SET price = 36 WHERE item = 'Lamp';  -- Tom, a minute later
```

Mira's edit is gone, and nobody was warned. This is a **lost update**: a saved edit that a later save writes over.

Three quick fixes come to mind.

| Option | Verdict |
|---|---|
| Email a spreadsheet around | Breaks: each team soon has its own table, and nobody knows which is right |
| Lock the table while someone edits | Works at a cost: Tom's sale takes two weeks to prepare, and everyone else would wait |
| Give each row a version number, and refuse a save made from an old one | Works at a cost: no edit is lost in silence, but the old price still is |

The version number is a good answer to the lost edit. Tom's save is refused, because the Lamp has changed since he opened it. We'll use the same idea in step 11.

It leaves two gaps, though. Mira's 44 still destroyed the 40, so nobody can look back. And Tom can't prepare two weeks of sale prices, because every save is live at once. Both need more than one version of the table, so we start by keeping old ones.

## Step 2: Reproduce Monday's prices {#full-copy}

On Monday, a customer was quoted 120 for 10 mugs, at 12 each. On Tuesday, Mira raised the Mug to 14. On Friday, the customer asks where 120 came from, and the same sum now gives 140.

> Think first: The Mug was 12 on Monday and is 14 now. What must we stop doing, so Monday's quote can be worked out again?

Stop changing a version once it's saved. A save writes a whole new copy of the table to a new file, and marks that file as the latest. Such a copy, fixed forever, is a **snapshot**.

{{figure: monday-quote}}

{{fig:monday-quote}} shows both ways on Friday. Monday's file still says 12, so the quote comes out at 120 again. Getting an old version back is just reading its file.

For now, the service takes one save at a time. If two started from the same file, the second's copy would lack the first's edits. The service puts the changed rows on top of the latest file, and writes the result as the next one.

Nightly backups wouldn't do. A price saved at ten in the morning and changed again at three is in none of them. A log of changes beside the table can work, if every change is in it. But an old price then has to be worked out by undoing changes one by one.

The cost is size. Every save writes the whole table again: {{table_bytes}}, to change a few rows. And there are {{saves_per_day}}.

## Step 3: Store only what changed {#chunks}

Full copies come to {{copies_per_day}} a day. Nearly every row in them is the same as before.

> Think first: Tuesday's table differs from Monday's by one row. How can we keep both without storing the table twice?

Sort the rows by key, and cut the table into chunks. A chunk is a run of neighbouring rows, about {{chunk_bytes}} long. A version is now a short file: the list of its chunks, in order. The chunks live in a chunk store: a store that hands back a piece of data when you give its name, such as an object store.

A save writes a new chunk only where a row changed, and a new list. For everything else, the new list points at the old chunks. This is **copy-on-write**: write a new piece where something changed, and share the rest.

{{figure: shared-chunks}}

{{fig:shared-chunks}} follows a table of eight rows, two to a chunk, so that it fits on the page. On Tuesday only the Mug changed, so we wrote one new chunk and a new list. Both days share the other three chunks. Monday's list still gives Monday's table, because no old chunk was touched.

| Option | Verdict |
|---|---|
| Keep one full copy and every change since, and replay them | Works at a cost: the smallest to store, but getting a version back, or comparing two, means a replay |
| Keep every old row in the table, with the dates it was valid | Works at a cost: good for one line of history, but each team needs its own line |
| Share unchanged chunks between versions | Our pick: old and new versions are read the same way |

Where a chunk ends matters. If we cut after every {{rows_per_chunk}}, one new item near the top would push a row out of every later chunk into the next, and all of them would change. So a chunk ends where a row's key says so, and a new item rarely changes more than the chunk it falls in. Go deeper shows how.

The cost is that one changed row rewrites its whole chunk. Chunks vary in size, and a changed row is likelier to sit in a long one, because long ones hold more rows. So a save of {{rows_per_save}}, spread over the table, writes about {{save_chunk_bytes}}. Reading a whole version also takes many small reads now, instead of one big one.

There's a new danger, too. One chunk now serves hundreds of versions. If anything ever changes that chunk, it changes all of them.

## Step 4: Name each piece by its content {#hash-names}

Someone runs a clean-up script. It rewrites the second chunk in place, and sets the Mug to 13. Every version that shares that chunk now says 13. Monday's quote comes to 130, and nothing shows that anything happened.

> Think first: One chunk serves hundreds of versions. How would we know if somebody had changed it?

Stop numbering the chunks. Let each one's content decide its name.

> Know first: a hash function, such as SHA-256, turns any content into a short name of fixed length. The same content always gives the same name. Change one digit, and the name comes out completely different. Two contents with one name are so unlikely that we can ignore it.

Run each chunk's bytes through the hash function, and store the chunk under the result. "Lamp 40, Mug 12" is stored as `796d`, and with Mug 14 it's `ba1b`. Nobody picks these names; they're what the function gives back. Real ones are 64 letters and digits long, and we show the first four.

Do the same to the list. Its content is the chunks' names, so its own name covers every row in the table.

Now reading comes with a check. When we fetch a piece, we hash it again. If the result isn't the name we asked for, the piece is damaged. We say so instead of returning it.

{{figure: tampered}}

{{fig:tampered}} shows the script's change both ways. Stored by number, the change goes unseen. Stored by hash, the content now hashes to `86e2`, and the list asked for `796d`. The reader refuses it.

Storing a piece under a name worked out from its bytes is **content addressing**. Two more things come with it: equal chunks are stored once, and writing the same chunk twice does no harm.

| Option | Verdict |
|---|---|
| Make the files read-only | Breaks: a permission can be lifted and a disk can go bad, and neither leaves a sign |
| Number the chunks, and keep a checksum (a short number worked out from the content) beside each | Works at a cost: it catches a bad disk, but a script can rewrite the chunk and its checksum together |
| Name each chunk by its hash, and keep the names in the list | Our pick |

A hash only detects damage. Repairing it takes a good copy. So the store keeps each piece on several disks, with a backup, and a reader that meets a bad copy asks for another.

One thing still grows. The list holds a name for every chunk, and each save writes all of it.

## Step 5: Stop rewriting the whole list {#hash-tree}

The list of chunk names is {{list_bytes}}. A save writes it all again, to go with about {{save_chunk_bytes}} of changed chunks. It would work, but the list would be nearly all of what we store.

> Think first: A one-row fix writes one new chunk, and then the whole list of names again. How can we write less of the list?

Do to the list what we did to the table. Cut it into pieces, and name each piece by its content. Put a smaller list of those names on top, and repeat until one piece is left: the root. This is a **Merkle tree**.

Each entry in a list holds two things: the name of the piece below, and the last key under it. So to find the Mug, we start at the root and take the first entry whose last key isn't before "Mug". Then we do the same one level down. In a table of our size, any row is about four small reads away: the root, two levels of lists, and the chunk.

The list pieces are cut by key too, like the chunks. So a new chunk changes the piece it falls in, and leaves the others alone.

A changed row now changes its chunk, the list pieces above it, and the root. The rest keep their names. And the root's name stands for the whole table: two tables with the same root have the same rows.

The tree also gives us something for free: a **diff**, the list of rows that changed between two versions.

{{figure: two-trees@compare}}

{{fig:two-trees}} compares Monday with Tuesday.

1. The roots differ, so we look inside.
2. The right side is `45c1` in both. Pieces with one name hold the same rows, so we skip its four rows unread.
3. On the left, `42d3` is in both. Only `796d` and `ba1b` differ.
4. We open those two. The Lamp is the same, and the Mug went from 12 to 14.

If a new item had split a chunk, the two sides would no longer pair up one to one. The last keys would still show which pieces cover the same rows.

{{figure: save-size}}

{{fig:save-size}} draws one save to scale. With a tree, {{rows_per_save}} spread over the table cost about {{tree_save_bytes}}, list pieces included. A year of saves comes to about {{year_bytes}}. Full copies came to {{copies_per_day}} a day.

A root says what the table held. It doesn't say who changed it, or when, or what came before.

## Step 6: Record who changed what, and why {#commits}

Finance asks who raised the Mug, when, and why. A root can't answer.

> Think first: A root names the table's content. What else must we write down at each save?

With each save, write a **commit**: a small record with five things in it. It holds the root's name, the commit it was built on (its parent), who, when, and a one-line reason. A commit is named by its hash, like every other piece, and that name is the version's id.

{{figure: commit-record}}

Commits live in a small database beside the chunk store. Follow the parents back, and you have the full history. In {{fig:history}}, the arrow from Tuesday's commit, `ee03`, points back to Monday's, `2fdb`.

{{figure: history@commits}}

To get a version back, read its commit, then its root, then the pieces below, and check each name on the way. Monday's quote was worked out from `2fdb`. So on Friday we open `2fdb`, reach the Mug at 12, and get 120.

Why not use the root's name as the id? Put the Mug back to 12, and the root is Monday's again. Two different saves would share one id.

Finance's question now has an answer. Walk back from the latest commit, comparing the Mug in each commit with the Mug in its parent. The walk ends where the price changed.

But we make {{commits_per_year}} a year. If a price last changed a year ago, the walk reads every commit since. So the service also keeps an index: for each item, the commits that changed it. If it's ever lost, it can be built again from the commits.

The cost falls on the reports. "The latest prices" is a different table every day, but an id is always the same one. So each quote and report must save the commit id it used.

There's still only one line of history. Every save is the latest for everyone.

## Step 7: Keep each team's edits apart {#branches}

Tom needs two weeks to prepare the spring sale. Mira is raising prices in the same days. Today, Tom's half-finished sale would be live the moment he pressed Save.

> Think first: Tom needs two weeks of edits that nobody else sees. What's the least we have to store to start?

One small row. A **branch** is a name that points at one commit. `main` is the branch with the prices everyone uses.

Let's run that week again, with branches this time. On Wednesday, Mira starts `costs` and Tom starts `spring`. Both names point at Tuesday's commit, `ee03`. Nothing is copied.

On Thursday Mira saves: Lamp 44, Set 280, Shelf 80. (A Set is a desk and a chair, sold together.) Her save writes a commit whose parent is `ee03`, and `costs` moves to it. On Friday Tom saves: Chair 70, Lamp 36, Rug 50. That's a commit on `spring`.

{{figure: history@branches}}

The names in colour are the branches. `main` hasn't moved, so nobody else sees either edit. And both teams still share every unchanged chunk.

| Option | Verdict |
|---|---|
| Give each team its own copy of the table | Works at a cost: a plain copy forgets which version it was made from, and we'll need that to combine them |
| Add a team column to every row | Works at a cost: every query must filter by team, and one that forgets shows Tom's half-done prices to everyone |
| A named pointer to a commit | Our pick |

The cost comes later. A branch left alone falls behind `main`, and the longer it lives, the more there is to sort out when it comes back. So a team with a long job should bring `main`'s changes into its branch now and then. That's a merge too, the subject of the next step.

Both teams finish, and their prices should go live on `main`. It's still at the commit Mira began from, so there's nothing to combine: it moves up to her commit. Tom's sale is next. His branch doesn't have her edits, and `main` doesn't have his.

## Step 8: Combine two teams' edits {#three-way}

`main` says Rug 60 and Shelf 80. Tom's branch says Rug 50 and Shelf 75. Three more rows differ, but start with these two. The two tables can't say who changed which.

> Think first: `main` has the Rug at 60 and Tom's branch has it at 50. How do we know which is the new price?

Look at a third table: the last commit both sides share, called the **merge base**. A merge worker finds it by following the parents back from both branches. Here it's Tuesday's, `ee03`.

{{figure: three-tables}}

Now each row has three values, as in {{fig:three-tables}}.

- The Rug was 60 on Tuesday. `main` still says 60 and Tom says 50, so only Tom changed it. Take 50.
- The Shelf was 75 on Tuesday. Tom still says 75 and `main` says 80, so only Mira changed it. Take 80.

If only one side moved away from the base, take that side. This is a **three-way merge**. The Set and the Chair go the same way: only Mira changed the Set, and only Tom changed the Chair.

| Option | Verdict |
|---|---|
| Take the newer table | Breaks: Tom's Friday table has the Shelf at 75, so Mira's 80 is undone by someone who never touched it |
| Compare the two tables row by row | Breaks: it shows that a row differs, but not who changed it |
| Compare both with the version they began from | Our pick |

The tree makes this quick. The worker takes a diff from the base to each side, and looks only at the rows in those two diffs. A row that nobody changed is never read.

Once every row is settled, the result is saved as a commit with two parents, one from each side. So the next merge starts from here, and doesn't ask the same questions again.

{{figure: history@three-way}}

With two parents, the history is no longer a line. Interviewers call its shape a DAG, a directed acyclic graph: its arrows never lead back to where they began.

It also changes how we find who last changed a row. At a merge, follow the parent that has the same value. If neither has it, the merge itself decided the value. The index is filled by the same rule.

The cost is the walk back to the base, and two diffs. That grows with how far the two branches have drifted, and hardly at all with the size of the table.

One row is left, and it isn't settled yet. Both sides changed the Lamp.

## Step 9: Stop when both changed the same row {#conflicts}

The Lamp was 40 in the base. `main` now says 44, and Tom's branch says 36. The rule from the last step has no answer.

> Think first: The Lamp was 40. Mira made it 44 and Tom made it 36. What should the merge do?

Stop, and say so. This is a **merge conflict**: one row that both sides changed in different ways. The worker saves the open conflict in the commit database. It holds the row, its three values, and who changed it and why.

{{figure: lamp-conflict@waiting}}

Tom and Mira see {{fig:lamp-conflict}}. Meanwhile `main` stays where it is, so everyone else keeps seeing the prices from before the merge.

They agree on 36 for the sale. The merge commit records the choice and who made it. Mira's 44 is still in her own commit.

| Option | Verdict |
|---|---|
| Let the later save win | Breaks: it's the fault from step 1 again. One price goes, and nobody is told |
| A conflict only when both changed the same cell | Works at a cost: fewer questions. But if a row also holds a currency, one side's new price could land beside the other side's new currency |
| A conflict when both changed the same row differently | Our pick: it asks a little too often, and hides nothing |

{{fig:row-cases}} lists every case.

{{figure: row-cases}}

A rule such as "Costs always wins" is fine if both teams agreed to it first, and each use is recorded in the merge commit.

The cost is time. A merge can wait hours for a person. And some conflicts are false alarms: two people changed different cells of one row, and both were right.

Every row now has an answer. But the table may still be wrong.

## Step 10: Catch a clash no single row shows {#rules}

A Set is a desk and a chair, and it must cost less than the two bought apart. Look at it in all three tables.

{{figure: set-price@merged}}

Mira raised the Set to 280. In her table, the desk and the chair come to 290 apart, so that's fine. Tom cut the Chair to 70. In his, they come to 270 and the Set is still 260, so that's fine too.

Merged, the Set is 280, and the two apart cost 270.

> Think first: No row was changed by both teams, and still the merged table is wrong. How do we catch that before anyone uses it?

This is a **semantic conflict**: two edits that are each fine alone, and wrong together. No row was changed twice, so the merge saw nothing. Checking each branch alone finds nothing either.

So write down what must always hold, as checks over the table. Then run them on the merged version.

```sql
-- merged: the rows this merge changed, and the rows tied to them
-- parts:  which items make up each Set
SELECT s.item, s.price, SUM(p.price) AS apart
FROM parts
JOIN merged s ON s.item = parts.set_item
JOIN merged p ON p.item = parts.part_item
GROUP BY s.item, s.price          -- one line for each Set
HAVING s.price >= SUM(p.price);   -- keep the ones that break the rule
```

If the check returns any row, the merge stops, as it does for a conflict, and shows the rows involved. Tom and Mira settle on 265 for the Set.

{{figure: set-price}}

The checks don't read {{rows}}. A check worker takes the rows that changed and the rows tied to them. Here, the Chair changed, so it fetches the Set and the Desk too. It loads them into a small SQL database that lives only in its memory, and runs the checks there.

Every move of `main` has to pass, however it happens. So nobody saves on `main` directly any more. A one-row fix, or an undo, starts on a branch and goes through the merge worker too. Teams' own branches may break a rule while the work is half done.

The cost is that checks find only what somebody wrote down. So a person also reads the list of changes before a merge goes in. Every new fault of this kind should end as a new check.

Tom's merge is ready. But it began an hour ago, from the `main` of an hour ago.

## Step 11: Two merges finish at once {#swap}

While Tom and Mira talked, Leo in Catalogue merged a one-row fix from his own branch. `main` now has the Vase at 32. Tom's merge was built on the `main` before that, where the Vase is 30.

> Think first: Tom's merge took an hour, and `main` has moved since it began. What happens if we just point `main` at his result?

Leo's fix would be gone, and nobody would be told. His commit is still stored, but nothing on `main` leads to it. It's the lost update from step 1, now for a whole branch.

So move a branch only if it still points where we started. The check and the move must be one step in the database.

```sql
UPDATE branches SET commit_id = 'd06d'            -- Tom's merge
WHERE name = 'main' AND commit_id = '0a22';       -- where it began
-- 0 rows changed: main has moved, so merge again
```

This is a **compare-and-swap**: change a value only if it still holds what you last saw. On the map at the end of this step, it's the "safe move". It's the version number from step 1, on one row that stands for the whole table.

`main` is at Leo's commit, so the database answers that it changed 0 rows, and nothing moves. Tom's merge isn't lost, though. It's a commit, and `spring` moves to it. Then the worker merges again: the new `main` with Tom's finished merge.

{{figure: history@swap}}

The base is now Mira's commit, `0a22`. From there, Leo's side changed only the Vase, and Tom's side didn't touch it. So nobody is asked about the Lamp twice. The checks run again, and this time the move goes through.

| Option | Verdict |
|---|---|
| Lock `main` until the merge is done | Works at a cost: a merge can wait a day for a person, and everyone else waits with it |
| Read `main`, compare, then write it | Breaks: another merge can land between the read and the write |
| Compare and move in one database step | Our pick |

Every save uses the same step, so two people on one branch can't write over each other either.

The cost is that the slower merge does its work twice. If `main` is busy, one merge could keep losing. So merges into `main` queue for this last part: merge again, check, move. People's decisions are made before a merge joins the queue, so it stays short.

Merging again can still raise a new conflict, or fail a check. Then that merge leaves the queue, and joins it again once a person has settled it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a save. A week later, Mira goes back to `costs`.

{{figure: flow-save}}

1. Mira changes the Desk to 210 on `costs`, and presses Save. The save names the commit she opened, `0a22`.
2. The price service writes the new chunk, the new list piece above it, and the new root.
3. It writes the commit: the root, the parent, who, when and why.
4. It moves `costs` from `0a22` to `f773`, only if it still points at `0a22`. Until now, nobody could see the save.
5. Mira sees "saved". If `costs` had moved, her commit would be merged into it, like any other.

Next, her branch goes into `main`.

{{figure: flow-merge}}

1. Mira asks to merge `costs` into `main`, now at `2de1`. The price service passes it to the merge worker.
2. The worker follows the parents back from both branches to the merge base, `0a22`.
3. It compares the base with each side. Only `costs` changed the Desk, so there is no conflict.
4. It writes the merged pieces.
5. It writes a commit with two parents, `2de1` and `f773`.
6. The check worker reads the Desk, the Chair and the Set, and the rules pass.
7. The database moves `main` to `663c`, only if it's still at `2de1`. If not, the worker merges again.

The last is an old version, on request.

{{figure: flow-rebuild}}

1. The quote holds a commit id, `2fdb`, and asks for the Mug as it was there.
2. The price service reads that commit and finds its root.
3. It follows the entries from the root down to the Mug's chunk, and hashes each piece on the way. A bad piece is fetched from another copy. If no copy matches, the read fails with an error.
4. The Mug is 12, so the quote comes out as it did on Monday.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time on how two sides are combined. Many answers cover storage well, then only say "and we merge them". Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the size, what "exactly" means, who settles a clash |
| 5 | Steps 1 and 2: one table, then a copy for each save |
| 12 | Steps 3 to 5: shared chunks, names from content, the tree |
| 6 | Steps 6 and 7: commits and branches |
| 11 | Steps 8 and 9: the base, and the conflict |
| 6 | Steps 10 and 11: checks on the merged table, and moving `main` |

Expect a push on one of these. Each is answered in a step or under Go deeper.

- Who last changed this row?
- A save dies halfway. What do people see?
- Someone raises every price by 3%. What does that cost?
- How do you undo a merge?
- A customer's data must be erased. What about the old versions?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two people and one Lamp.

1. One table loses edits, and forgets old prices.
2. A saved version never changes, so Monday's quote can be worked out again.
3. Versions share the chunks that didn't change.
4. Each piece is named by its hash, so a changed piece is caught.
5. A tree of lists makes saves small, and shows what changed.
6. A commit says who, when, why, and what came before.
7. A branch is a pointer, so teams work apart.
8. The merge base says which side changed each row.
9. When both did, the merge stops and a person decides.
10. Checks on the merged table catch what no single row shows.
11. `main` moves in one step, only if nobody moved it first.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Where to cut the chunks {#cut-points}

Say a new item, Bench, arrives. It sorts before Chair.

{{figure: cut-rows}}

Cut by counting, every chunk in {{fig:cut-rows}} changes. So let the keys decide instead. Hash each row's key, and end a chunk after any row whose hash divides evenly by {{rows_per_chunk}}. On average, that gives chunks of that many rows.

A new or removed item then changes its own chunk. At times it splits that chunk in two, or joins it to the next. Changing a price never moves a cut, because the key stays the same.

A list piece ends the same way, at a rarer key: one whose hash also divides by a larger number.

Chance can leave a very long run with no cut. So a chunk also ends when it reaches a maximum number of rows, counted from the last cut the keys made. In such a run, a new item can shift the cuts after it, but only until the next cut the keys make.

The cuts depend only on the keys in the table. So the same rows always give the same chunks and the same root, whatever order they were edited in.

### A save or merge that dies halfway {#half-save}

The order of writes keeps a save safe: the pieces first, then the commit, then the branch. If the service dies before the last write, no branch points at the new work, and nobody sees half a save.

{{figure: half-save}}

Mira's browser gets no answer, so it sends the save again. The first try may have finished, with only the reply lost. So each save carries an id, kept in its commit. The service first looks for that id on the branch, and answers "saved" if it's there.

A merge runs longer. The worker holds a lease on it: a claim that runs out after a minute unless the worker renews it. If the worker dies, another takes over. If the first was only slow, both may finish, but only one can move `main`.

If the database lost its last write, a finished merge would vanish. So a second machine must also have each move of a branch before we answer "saved".

### Delete old pieces, and data that must go {#clean-up}

We keep every commit, so every piece a commit reaches stays. What can go is the rest: pieces from saves and merges that died halfway.

{{figure: clean-up}}

A nightly job finds the pieces that no commit reaches, and deletes those more than a day old. The day protects a save that has written its pieces but not yet its commit. A merge that waits for a person isn't at risk. It holds only its conflict rows, or a commit that failed a check.

There's one race. A new save may reuse an old loose piece just as the job is about to delete it. So reusing a piece also refreshes its age. The store deletes a piece only if its age is still over a day, checked in the same step.

Sometimes a value must be erased by law, from every version. But erasing it changes its chunk's name, then the root, then every later commit id. So keep personal data out of the table, or store it encrypted, with one key for each person. Destroy the key, and the value can't be read in any version, while every name stays the same.

### Undo a merge that was wrong {#undo}

Tom's sale is called off, and it's already on `main`. Moving `main` back to the commit before would also drop everything merged since.

Make a new commit instead, called a **revert**. For each row Tom's merge changed, it puts the old value back. If someone has changed that row since, it's a conflict, and a person decides. The revert goes through the checks like any other change.

There's a trap. If the sale is on again next month, merging `spring` brings nothing back. Its commits are already in `main`'s history, so the base is `spring` itself, and `spring` has no changes since. To bring the sale back, revert the revert.

### When two branches share two bases {#two-bases}

Suppose Mira's work was merged into `spring` while Tom's was merged into `main`. Now the two branches share two commits, and neither came before the other.

{{figure: two-bases}}

Picking one of the two can invent a conflict, or hide one. So merge the two bases first, and use the result as the base. If the bases clash on a row, that row has no agreed base. Then ask a person, unless both sides now hold the same value.

### When the columns change, or there are several tables {#columns}

The list of columns is a piece too, stored under the root. So an old version is read with the columns it had.

Adding a column needs no rewrite. An old chunk has no value for it, and the reader fills in the default. If one side drops a column that the other edited, it's a conflict.

For several tables, a commit holds one root for each. Tables that must agree then change together, in one commit. The list of what makes up each Set is a small table like that.

### When every row is changed, or read {#whole-table}

Mira raises every price by 3%. That rewrites all {{chunks}}, as much as one full copy of {{table_bytes}}. Once in a while, that's fine.

The merge is harder: every row Tom changed is now a conflict. So let people settle a group with one rule, such as "keep the sale price for every row on `spring`". The merge commit records the rule and who chose it. Better still, land the rise early, and have open branches bring it in before they go further.

Reading a whole version means fetching {{chunks}}, many of them side by side. For heavy reports, write each version they need to one large file, named by its commit id. That file can never go stale, because its commit never changes. Pieces are safe to cache for the same reason.

### Other ways to keep versions {#other-ways}

**Rows with dates.** Each row holds the time it became valid and the time it stopped, and a query for Monday filters on them. Many databases do it for you. If nobody needs to work apart, pick this.

**A log of changes, with a full copy now and then.** It's the smallest to store, and it answers "who changed this?" directly. Getting a version back means a replay from the last full copy.

Our design does more work at each save. In return, any version opens equally fast, and a branch costs one row.
