## The question {#question}

Priya and Tom work at the same company, and keep its Handbook in a workspace app. Handbook is a page, and other pages sit inside it. They tick, type, drag and delete on it, often at the same moment. Design the app behind it.

{{figure: question}}

Here's one problem to keep in mind. Handbook holds a list called First week and a page called Hiring. Priya drags First week into Hiring, while Tom drags Hiring into First week. {{fig:two-moves}} shows each move, had it been the only one.

{{figure: two-moves@each-alone}}

Each is fine alone. Save both, and where do the two end up? Step 7 answers it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What can a page be made of? | Text, to-dos, lists that fold, tables, files, and other pages. More kinds will come. |
| Can two people type in the same line at once? | Yes. Both people's words must stay, and both screens must end the same. |
| Can one paragraph have its own sharing, or only a page? | Only a page. But everything somebody reads or changes must be checked, whichever page it is in. |
| When someone loses access, how soon must it take effect? | On the next thing they open or change. An open page should close within seconds. |
| How large does a page get? | Most are short. The largest have {{big_page_blocks}}, and people still expect to start reading within a second. |

A *block* there is one piece of a page: a paragraph, a to-do, a picture. So we're building four things:

- Write pages, and nest pages inside pages.
- Let many people edit one page at once. Every screen ends the same, and nothing goes missing.
- Share a page with people. Everything inside it follows, unless a page inside is private.
- Open any page quickly, however large it is.

Up to {{open_tabs}} have a page open at once. Someone else's change shows within about a second. A change we said was saved survives the loss of a machine.

We're not building search across the workspace, version history, comments, or live cursors that show who else is there.

## The numbers that matter {#numbers}

Four sizes decide things later. Keeping changes right, which is most of the work, needs no numbers at all.

- **{{peak_changes}}** at peak. Each is checked as well as saved, so what one check costs matters.
- **{{big_page_blocks}}** in the largest pages. That's too much to send before the first screen shows.
- **{{handbook_blocks}}** below a large company's top page. A share or a delete there can't rewrite them all.
- **{{all_bytes}}** of blocks in all, far more than one database holds.

{{all-numbers}}

## Step 1: Save a page and open it again {#save-page}

Priya writes the Handbook page today, and Tom opens it tomorrow. Start with the simplest design that does that.

> Think first: What's the simplest way to save a page, so that someone else can open it tomorrow?

Browsers talk to our API servers, and those talk to one database. It has a table with a row for each page: an id, a title, and the whole page as one piece of JSON, text that can hold lists and values.

{{figure: page-row}}

Opening a page reads its row. Saving writes the row again. A page inside another page is a link to that page's id. For now, anyone in the same **workspace**, one company's own space, may open any page.

The cost: every save writes the whole page, even for a single tick. That's fine while one person edits at a time.

## Step 2: Give every block its own row {#block-rows}

Priya and Tom both have Handbook open. Priya ticks Get a laptop, and her browser saves the page. Tom's copy is a minute older. He changes Welcome, and saves.

{{figure: stale-save}}

His copy has no tick, so hers is gone.

> Think first: Priya's tick was wiped by Tom's save, though they touched different parts of the page. What should a save send?

It should send what changed, not the page.

| Option | Verdict |
|---|---|
| Lock the page while someone edits it | Breaks: people must edit one page at the same time |
| Refuse a save made from an old copy | Works at a cost: on a busy page, Tom is refused for changes nowhere near his |
| Give each block a row of its own | Our pick |

Every block gets a row. It has an id, which its browser makes up, and a type. Its properties hold the text, the tick, the colour. And its parent is the block it sits in.

{{figure: block-table}}

A page is a block too, and so is each row of a table. A file's block only names it, and its bytes go to a file store, cheap storage for large files.

Follow the parents and the rows make a tree: a **block tree**. A page is whatever hangs below it. {{fig:handbook-tree}} is the one we'll use from here on. Inside Hiring is one more page, Pay bands.

{{figure: handbook-tree@rows}}

Priya's tick now changes one property of one row. Tom's edit changes another row, so neither can wipe the other.

The cost is in opening a page. It used to read one row, and now it gathers many, level by level. And something is missing: a row says which block it sits in, but not in what order.

## Step 3: Put a new block between two others {#order}

Priya adds Say hello between Get a laptop and Meet the team. Nothing in the rows says what comes between them.

> Think first: Priya adds a block between two others. How do we store its place without touching any other row?

| Option | Verdict |
|---|---|
| Number the blocks 1, 2, 3 | Works at a cost: a new block at the top of a long page renumbers every one below it |
| Keep a list of children in the parent | Works at a cost: everyone adding to the page rewrites one long list, and a move changes three rows |
| A key on each block that sorts between its neighbours | Our pick |

Give each block a place key, a short text that sorts among the blocks with the same parent. Get a laptop has M and Meet the team has T. Priya's block takes P, between them, and no other row changes. A key like this is a **fractional index**.

{{figure: place-keys}}

The gap can't run out, because a key can grow. Between M and N there is MM. One rule keeps this true: a key never ends in the lowest letter, A. Nothing sorts between M and MA, so MA is never given out.

Now say Tom adds a block in the same gap at the same moment, as {{fig:place-keys}} shows. His browser also picks P. The database allows a key only once under one parent, so it turns down the block that arrives second. The server then gives that one the next free key, R, and both screens show the same order.

The parent and the key sit in the block's own row, so a block is always in exactly one place.

The cost: when people add again and again in one gap, the keys get long. Past a set length, a job gives that parent's children fresh, short keys. A block added at that very moment can land a few places off, but it isn't lost.

The rows are now right, but Tom's screen still shows the page as he opened it.

## Step 4: Show each change on every screen {#push}

Tom has Handbook open when Priya ticks a to-do. He should see it within about a second.

> Think first: Priya ticks a to-do. How does Tom's open page find out, even if a server dies halfway?

Tom's browser could ask for news every second. But that's {{open_tabs}} asking, and nearly every answer is "nothing new". Instead, each browser keeps a connection open to a push server, over a WebSocket, a line both sides can send on.

Priya's browser shows her tick at once, then sends it. The API server saves it, and somebody must tell the push servers. If the API server saves first and tells them after, it can die in between. Then the tick is saved, and no open screen hears of it.

So save the message with the tick, in one transaction: a group of writes that all happen or none do.

```sql
-- Priya ticks Get a laptop
BEGIN;
INSERT INTO changes (id, block) VALUES (:change_id, 'laptop');   -- an id we know? stop here
UPDATE blocks SET props = props || '{"ticked": true}' WHERE id = 'laptop';
COMMIT;
```

A relay, a small program on its own machine, reads that list of changes. It hands each line to the push servers with that page open, tries again until they answer, and then marks the line as done. It knows which servers those are, because each tells it what pages it has open, and in which workspace.

A list saved with the change and sent on afterwards is a **transactional outbox**.

{{figure: saved-then-sent}}

{{fig:saved-then-sent}} shows the crash. The line is in the database, so the relay finds it and Tom sees the tick. Priya's browser had no answer, so it sends the tick again. Each change carries an id her browser made up, and an id we've saved already is skipped.

On a slow day, the trip up, the save, the relay and the trip down take {{seen_ms}}. That's inside our second.

If the relay dies, a spare takes over. It gives the push servers a few seconds to say what they have open, then sends every line not marked as done.

If a push server dies, or can't reach a relay for a few seconds, its browsers connect to another. They start listening first, then load the page again. The other way round, a change saved in between would be missed.

The cost is a connection for every open page. At {{conns_each}} each, that takes {{push_servers}}. Each change is also written twice. And Priya and Tom may now change the same block at once.

## Step 5: Settle two changes to one block {#two-changes}

Priya ticks Get a laptop while Tom colours it red. Two messages about one block now go to each screen, and they may arrive in the wrong order.

> Think first: Two messages about one block reach Tom's screen in the wrong order. How does his browser know which one to show?

The clocks on their computers can't decide. One that runs fast would win every time, even with the older change. The database can, because it saves changes to one row in turn.

So each save raises the block's version by one, and the message carries the whole block as saved, with its version. A browser keeps the higher version and ignores the rest. A repeat or a late message does no harm.

{{figure: tick-and-colour}}

In {{fig:tick-and-colour}}, the tick and the colour both stay, because each change names one property. If Priya and Tom both pick a colour, the one the database saves last stays, on every screen. That rule is **last write wins**.

A browser lays its own unsaved changes back on top of what arrives, so Priya's tick doesn't flicker off when an older message lands. And a change sent again is skipped by its id, as in step 4. So Priya's "red", resent after a lost reply, can't undo the "blue" Tom has chosen since.

The cost: when two people set the same property, one choice is dropped without a word. For a colour, that's fine. But a block's text is a property too, and dropping someone's sentence isn't fine.

## Step 6: Let two people type in one block {#merge-text}

Welcome says "Bring your badge". Priya types "blue " before "badge". At the same moment, Tom types " on Monday" at the end. If the last write wins, one of them loses their words.

> Think first: Priya and Tom type in the same line at once. What must an edit say, so both people's words land where they were meant?

Sending what was typed and its position isn't enough. Tom's edit says "at position 16", the end of the line he saw. Priya's five characters go in first. Now position 16 is in front of "badge", and his words land in the middle.

{{figure: two-typists@by-id}}

So make "where" something that can't move. Give every character an id that never changes. Tom's edit now says "after the last e of badge, by its id", and Priya's says "after the space that follows your". Apply them in either order, and {{fig:two-typists}} ends the same: "Bring your blue badge on Monday".

If both type after the very same character, their ids decide whose words come first. Every copy uses the same rule. And a deleted character is only hidden. Its id stays, so an edit that points at it still finds its place.

Text kept this way is a **CRDT**: data whose copies can take the same edits in any order and end the same.

| Option | Verdict |
|---|---|
| Send positions, and have the server shift each past the edits it missed (operational transformation) | Works at a cost: fine with one server deciding, but a long list to shift past after hours offline |
| Make the whole page one CRDT | Works at a cost: any part you open loads it all, and a block can't move to another page as one row |
| One CRDT for each block's text | Our pick |

The API server merges each edit into the block's row. Two servers could both read the old text and save over each other. So a server locks the row, reads it, merges and saves, all in one transaction.

A browser merges too. Text that arrives goes into its own copy, and never replaces it, so typing not yet saved stays.

The costs:

- The ids take space. Letters typed in one go share one id and a count, which keeps it small.
- Hidden characters pile up. When a block has had no edit for {{trash_days}}, a job drops them.
- Say Priya splits a line in two with Enter, while Tom types at its end. His words can stay with the first half, on the line above. They're kept, in the wrong place.

Next, they drag blocks around.

## Step 7: Move blocks without losing them {#move-blocks}

Back to the problem from the start, two drags at the same moment. Each move changes one row: that block's parent and key.

> Think first: Priya drags First week into Hiring while Tom drags Hiring into First week. What happens if we save both?

They change two different rows, so last write wins keeps both.

{{figure: two-moves@both-saved}}

Now each sits inside the other, and neither hangs from Handbook. Both vanish from the page, with everything in them, and nobody deleted a thing. Blocks that sit inside each other like this are a **cycle**.

The server can catch it. Before saving a move, walk up from the new parent to the top. If the walk meets the block being moved, that's a loop.

```sql
-- may First week move into Hiring? Collect every block from Hiring up to the top.
-- If First week is one of them, a row comes back, and the answer is no.
WITH RECURSIVE up AS (
  SELECT id, parent FROM blocks WHERE id = 'hiring'
  UNION ALL
  SELECT b.id, b.parent FROM blocks b JOIN up ON b.id = up.parent
)
SELECT id FROM up WHERE id = 'first-week';
```

But two servers can both check, both find no loop, and both save. The check and the save must be one step. So each workspace has a row in the database that a move locks first, and holds until it's saved.

{{figure: move-lock}}

Priya's move goes first. Tom's walk then meets Hiring, so his move is refused. His screen puts Hiring back and says why.

{{figure: two-moves@refused}}

One lock for a whole workspace is enough. The busiest workspace makes {{tree_changes}} of this kind, and each holds the lock for {{lock_ms}}. So it's held {{lock_busy}} of the time, with the deletes and shares that will need it later already counted. If a server dies holding it, the database ends its transaction and lets go.

That needs short holds, so the walk and the save go to the database in one call. If each save took {{save_ms}}, as a slow one does, moves would come faster than the lock could take them. So a move waits a second at most. Then it's turned away, the screen says "not saved yet", and the browser tries again.

Most changes never wait for it. Ticks, typing and new blocks can't make a loop. Nor can a new order under the same parent: one statement writes the key, only if the parent is still the one the browser saw.

The cost: one of two clashing moves is refused, and its block jumps back. And a delete can still lose a block.

## Step 8: Delete a block someone is adding to {#trash}

Priya deletes First week. At the same moment, Tom adds Read the guide inside it. If the delete removes the rows, Tom's block sits in a block that's gone, and no page shows it. And a delete at the top would have to remove {{handbook_blocks}}.

> Think first: Priya deletes a list while Tom adds a block inside it. What should the delete change, so his block isn't lost?

It should change one row, and remove nothing. Mark First week, the top of what was deleted, as in the trash. Every block below keeps its parent, and is hidden because something above it is in the trash. Marking instead of removing is a **soft delete**.

{{figure: handbook-tree@in-trash}}

The trash hides blocks from readers, but doesn't refuse a write. Tom may edit here, so his block is saved where he put it, out of sight with the rest.

His screen says that Priya deleted the list, and offers to restore it. If either of them does, one row changes back, and Tom's block is there too.

After {{trash_days}}, a cleaner removes the rows for good. It mustn't clash with a restore or a move, so it takes the workspace's lock. But removing a huge tree under the lock would hold up every move.

So under the lock it changes one row: the top one is marked as past restoring, so nobody brings back a list that's half removed. Nothing moves in or out of it from then on. Then it lets go, and removes the rows in small batches.

The cost: a block's own row no longer says whether it shows. We have to look up.

No block goes missing now. But some pages get very large.

## Step 9: Open a very large page {#first-screen}

The largest pages have {{big_page_blocks}}. Sending them all takes {{big_page_time}} on an ordinary connection. We promised a first screen within one second.

> Think first: A page has {{big_page_blocks}}. What does the server need to send before Tom can start reading?

Only what fills his first screen. The rest is fetched as he scrolls, which is **lazy loading**. {{fig:open-time}} compares the two. Compressing the whole page sends fewer bytes, but we'd still read and draw every block to show one screen.

{{figure: open-time}}

Blocks go out in reading order: a block, then what's inside it, then the next block. A folded list sends only its own line until someone opens it. A page inside sends only its title.

{{figure: first-screen}}

{{fig:first-screen}} shows it on a longer Handbook. The server reads one level at a time: the page's first children, then the first of theirs. It skips what's in the trash, and takes at most {{first_screen}} from each level, since nothing further along could reach this screen. Then it puts them in reading order, and cuts at one screen. That takes {{first_screen_time}}, even for a slow request.

The next question is how to ask for more. "Blocks 61 to 120" breaks when someone adds a block above: every number shifts, and Tom sees one block twice.

So the browser sends a bookmark: the place keys on the way from the page down to the last block it has. First week has key J, and Hiring has Q. If the last block sent was Meet the team, the bookmark is J, T.

To go on, work outwards from that block. First comes anything inside Meet the team, then anything in First week after T, then anything in Handbook after J, which is Hiring.

A block added above changes none of those keys. A block dragged from above to below the bookmark does come again, and the browser drops an id it already has.

But the job from step 3 can give a list fresh keys. So the bookmark names its blocks too. If one no longer has the key in the bookmark, the server says so, and the browser loads what's on its screen again.

A link into the middle of a page names a block. The server looks up its keys, and sends that block first, then what follows.

The cost: the browser doesn't hold the whole page. Its own find box misses what isn't loaded, so finding a word in a page has to ask the server.

One thing has waited since step 1: everyone in the workspace can open every page, Pay bands included.

## Step 10: Share a whole tree in one change {#sharing}

Pay bands is for the People team only. And Priya wants to share Handbook with Lena, a contractor. Lena should see everything in it, except Pay bands.

> Think first: Priya shares Handbook with Lena. At a large company, {{handbook_blocks}} are below it. What do we write?

One row. A sharing rule sits only on the page where someone set it. It says who, and whether they may view or edit.

Handbook already has one: everyone in the company may edit. That lets Priya and Tom in. Priya adds a second: Lena may view.

To decide whether Lena may see a block, walk up from it. Each rule on the way can let her in, and if two do, the one that allows more counts. A page can also be marked private. Then its own rules still count, but the walk stops there.

{{figure: handbook-tree@who-sees}}

Interview guide has no rule, and nor has Hiring. Handbook lets Lena in, so she can read it. Pay bands is private, with one rule: the People team may edit. Priya is on that team. Lena isn't, and the walk stops before it gets to Handbook.

A block that takes its access from what it sits in has **inherited permission**.

{{figure: share-cost}}

{{fig:share-cost}} shows the other way: copy the list of people onto every block. A check then reads one row. But one share rewrites them all, and until it ends, some follow the old list.

We check in three places:

- When Lena opens a page. One walk covers its blocks, since only a page can have a rule. The pages listed inside it are each checked on their own, so Pay bands doesn't even show its title.
- When anyone changes a block. The server walks up from the block itself, never from the page the browser names. Otherwise Lena could name a Pay bands block, and say it's in Handbook.
- When a block moves. Priya needs the right to edit at both ends.

The same walk finds the trash mark from step 8.

The cost has moved from the share to the check, which walks up as many as {{depth}} each time.

## Step 11: Check every block from memory {#links}

At peak we save {{peak_changes}}. Walking up for each one adds {{check_reads}}, nearly all of the same few rows near the top. And a push server must know who may read a block before it sends one.

> Think first: Every check walks past the same few rows at the top. What can a server safely remember, so that taking Lena off still works at once?

One query can do the walk in the database, as in step 7. Step 12 will split the blocks over many databases, and each then gets {{check_reads_each}}, which one can take. It's a fine answer. Its price is a walk through {{depth}} for every save, and a trip to the database before a push server sends anything. We'd rather pay with memory.

A server shouldn't remember answers, such as "Lena may read this". One share at the top would make them wrong for {{handbook_blocks}}, for each person. And if they ran out after five minutes instead, Lena could read for five minutes too long.

Remember only what the walk needs: each block's parent, its rules and its trash mark. We'll call that a link.

{{figure: links-kept}}

A share, a move or a delete changes one link. When Lena is taken off Handbook, one row of {{fig:links-kept}} is out of date, and nothing else. Each server keeps the links it used lately, up to a set size.

Next comes **cache invalidation**: making sure a remembered copy isn't used once the real thing has changed.

Each workspace counts every change to a link: a share, a move, a delete, a restore, the cleaner's mark. The count is its tree version, and it sits in the row we already lock in step 7. Each of those changes takes the lock, raises the number, and notes its block.

{{figure: tree-version}}

Every request reads the tree version from the database first, and never waits for the lock. In {{fig:tree-version}}, the server's links are one change behind. So it fetches that change, then walks, and Lena is refused at once.

Push servers need the same care. Say Priya drags a block into Pay bands, then edits it. A push server that missed the move would send the new text to everyone on Handbook. So when the relay reads a line, it reads the tree version at the same moment, and sends the two together. A push server brings its links up to that number before it sends anything.

A share or a move is a line in that list too. It goes to every push server with any page of the workspace open, since a rule on Handbook also decides who may see Hiring. So when Lena is taken off, her open page closes within seconds.

The cost is one small read for every request, and links we must keep right. And a change already past its check when Lena is taken off can still be saved, a moment after.

And one database still holds every block of every company. That can't last.

## Step 12: Spread workspaces over many databases {#workspaces}

All the blocks together take {{all_bytes}}. One database holds about {{db_bytes}}.

> Think first: We have {{all_bytes}} of blocks, and one database holds {{db_bytes}}. What do we split by?

{{figure: split-ways}}

| Option | Verdict |
|---|---|
| By block id | Breaks: the load is even, but one page is spread over every database, and a move's check crosses many of them |
| By page | Works at a cost: opening a page is quick, but a walk to the top or a move between pages crosses databases |
| By workspace | Our pick |

Split by workspace, and everything we built stays on one database: a page, a move and its walk to the top, the lock, the tree version. So each still happens in one transaction. The workspace is the **shard key**, the field that decides where a row lives.

A small directory says which database has which workspace, and API servers remember its answers. It has a standby, a copy ready to take over. While it's down, the remembered answers still work.

We run {{databases}}, each about half full. The rest leaves room for growth, and for the list of changes. It keeps ids for {{id_days}} to catch repeats, at most {{change_list_bytes}} of them. Each saves {{saves_each}} at peak, well within its reach.

The largest workspace has {{big_workspace_bytes}} of blocks. That fits on one database, and it can have one to itself.

Each database has two standbys, copies in other buildings that follow every change. We say "saved" only once at least one of the two has the change. So losing a machine loses nothing we said was saved. If both standbys are down, saves wait, and screens say "not saved yet". People can still read.

Reads go to the main database too, since a standby can be a moment behind on who may read.

The cost: workspaces differ in size, so we watch the databases, and move a workspace off a full one. And moving a page to another workspace becomes a copy, then a delete.

That settles the last of the four sizes we started with.

## The final design {#final}

{{figure: map}}

Two flows run through it. The first is one tick, end to end.

{{figure: flow-change}}

The second is Lena opening Hiring, a moment after Priya shared Handbook with her.

{{figure: flow-open}}

Here's what each part keeps. Only links and connections live in memory alone, and both can be built again.

{{figure: stores}}

## In the interview {#interview}

Spend your time on two people changing one thing, and on access that follows the tree. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a block is, typing together, sharing, how large a page gets |
| 8 | Steps 1 to 3: a row for each page, then for each block, and keys for order |
| 9 | Steps 4 to 6: showing changes, settling two, and merging text |
| 8 | Steps 7 and 8: two moves that make a loop, and a delete that loses nothing |
| 10 | Steps 9 to 11: the first screen, sharing, and checks from memory |
| 5 | Step 12: splitting by workspace |

Don't spend half the time on text editing. Name the two ways, pick one, and say why. The tree is what sets this question apart.

Expect a push on one of these. Each is answered under Go deeper.

- Tom edits on a plane for two days. What happens when he lands?
- Lena has the page open when she's taken off. What does she see?
- Can a server mix an old rule with a new parent?
- A whole company opens one page. What does one change cost?
- A database dies. What do people see?

What each level should show:

{{levels}}

## Recap {#recap}

1. A row for each page saves it. A row for each block lets two people save at once.
2. A key on each block puts it between two others.
3. A list saved with each change makes sure every screen hears of it.
4. Versions settle two changes to one block, and character ids merge its text.
5. One lock for each workspace stops two moves from making a loop.
6. A delete marks one row, and a share writes one row. What's below follows.
7. A page opens with its first screen, and the rest comes on scroll.
8. Checks walk up in memory, and one number says whether that memory is old.
9. A workspace never leaves its database, so all of this stays in one transaction.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Two days of edits with no connection {#offline}

Tom works on a plane. His browser keeps his changes on disk, in order, each with its id. It draws the page from what it had loaded, with those changes on top.

When he's back, it loads the page, then sends them one by one.

{{figure: back-online}}

Text merges, however old the edit. A colour he set two days ago is saved last, so it wins over one chosen yesterday. That's step 5's rule. A move that now makes a loop is refused, and his screen says so.

Ids stop a repeat, but we remember them only for {{id_days}}. After longer than that offline, the browser shows Tom what is waiting, and asks before it sends.

If the cleaner has removed the list he added to, the database refuses a block with no parent row. So the server puts it on a page called Recovered, which only Tom sees. If he typed in a block that's gone, his words go there too, as a new block.

A block can also arrive just as the cleaner starts. So the cleaner waits a minute after its mark, and moves any block newer than the mark to Recovered too.

Typing can point at a character that has been dropped. It goes to the end of its line.

### Access ends while the page is open {#open-tab}

Lena is reading Hiring when Priya takes her off Handbook. She makes no request that could be refused.

{{figure: access-ends}}

Each push server walks up again, in memory, for the pages it has open. Hiring no longer lets Lena in, so her browser clears it, and nothing more is sent to her. What she has already read or copied can't be taken back.

A move needs more care. When Priya drags a block from Handbook into Pay bands, the line names both pages. People on Pay bands get the block. People on Handbook are told only that this id is gone, not where it went.

### Keeping the links right {#links-right}

Links are read at different moments, and a mix can be wrong. Pay bands holds some notes that Lena must never see. Priya takes Lena off Handbook, and then drags the notes out into Handbook.

{{figure: mixed-read}}

A server still remembers the old rule, "Lena may view". It has no link for the notes, so it reads that one fresh: they sit in Handbook. Walk up through both, and Lena may read the notes. Nobody ever set that.

So never mix. The tree version, the missing links and the blocks are all read from one **snapshot**, a view of the database as it stood at one moment. And before any new link is used, the old ones are brought up to the same number.

Four more rules keep the memory safe:

- The relay reads a line, the page its block is in now, and the tree version from one snapshot too. The number from the edit's own save could be too old. An edit takes no lock, so a move can be saved while the edit is still on its way in.
- Each link keeps the tree version it was read at. A slow request can't put an older link over a newer one.
- A server hundreds of changes behind drops that workspace's links, and reads what it needs again.
- A rule may name a group, such as the People team. Who is in a group is remembered in the same way, and joining or leaving one raises the tree version too.

### Files and pictures {#files}

A video's bytes would hold up our API servers. So the browser sends them straight to the file store.

{{figure: file-upload}}

The API server gives out a **signed link**: a web address that works for one file and a few minutes, with no other check. The block is saved only after the upload, so nobody sees a block whose file isn't there. Uploads that no block ever names are removed after a day.

Reading works the same way. The server checks that Lena may see the block, then gives her a link that works for a few minutes. If she's taken off in that time, the link still works until it runs out.

When the cleaner removes a file's block, it removes the bytes too, unless a copied block still names them.

### A table with thousands of rows {#big-table}

A table is a block, its rows are its children, and each row's cells are properties of that row. So two people can edit two cells of one row, and both stay.

Sorting is harder. The first screen by start date needs the earliest dates in the whole table, without reading every row to find them.

{{figure: table-rows}}

So for a column people sort by, the server keeps an index: the values in order, each naming its row. It's saved in the same transaction as the cell, which makes that save a little slower. The first screen reads the start of the index. The bookmark is the last value and the last row's id, since two rows can share a date.

### A page the whole company has open {#crowd}

At a company meeting, {{crowd_people}} have one page open, and it gets {{crowd_changes}}. One message for each change and each reader comes to {{crowd_each}}.

{{figure: crowd-sends}}

So once a page is busy, a push server gathers its changes, and sends each reader {{crowd_sends}}. If one block changed five times, only its newest version goes out. That's {{crowd_gathered}}, spread over many push servers. Gathering can add half a second, so on a slow day a change here takes just over our second.

If one of those dies, thousands of browsers reconnect at the same moment, and each loads the page again. So each waits a random few seconds first, and reloads only what's on its screen.

### A database dies, or a workspace moves {#database-dies}

If a database dies, the standby that is furthest ahead takes over, in about half a minute. It has every change we called saved. Until then, that database's workspaces can't be opened or changed. Open pages stay on screen, and browsers keep their changes and try again.

The old database might only be cut off, and still think it's in charge. So a main database holds its place for a few seconds at a time, and keeps renewing it. If it can't, it stops answering, reads included. The switch waits until that time has passed.

Moving a workspace to an emptier database needs only a pause of a second or two, at the end. Browsers keep any change that's turned away, and send it again.

{{figure: workspace-move}}

Each night, a job also looks for blocks that don't reach the top of their tree. Any it finds is a bug, and goes to its writer's Recovered page.
