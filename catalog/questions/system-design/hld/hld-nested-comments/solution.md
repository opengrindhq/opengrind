## The question {#question}

Build the comment section of a photo-sharing app. People comment on a photo, and reply to comments, and reply to replies, sometimes many levels deep. Readers see the replies folded under the comment they answer. Walk through how a reply is saved under its parent, how a long thread loads one part at a time, and how each comment's reply count stays right.

{{figure: question}}

We'll follow one photo all the way. Rosa posts a photo called Lighthouse at dawn. Theo asks where it is, and Rosa answers.

Priya says she camped there, and Theo asks her which month. Kofi and Ines comment too. That's seven comments. We shorten their ids to two digits, 01 to 07, in the order they were written.

{{figure: thread-tree@tree}}

Theo's comment has four replies under it, at every depth: Rosa's answer, Priya's reply, Theo's question to Priya, and Kofi's "Same question".

Here's one problem to keep in mind. At 9:14:07, Ines and Kofi each reply straight to Theo, at the same instant. Two servers take the two replies.

Each server reads Theo's count, four, adds one, and writes five. Theo now has six replies under him. What does his count say? Step 5 answers it.

{{figure: two-replies@same-instant}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How deep can replies go? | As deep as people like. The screen indents a few levels; deeper replies open on a screen of their own. |
| In what order? | Comments on the photo oldest first, for now. Replies under their parent, oldest first. Most liked first can come later. |
| What does a comment's count count? | Every reply under it, at any depth. That's what "View 12 more replies" hides. The photo shows its total too. |
| How exact, and how fresh? | A count never loses a reply. A few seconds late is fine, but your own reply shows at once. |
| Can comments be deleted? | Yes, and the replies under a deleted comment stay. |
| How big is it? | {{comments_per_day}}, kept for {{keep_years}}. Most photos get a few comments. A viral one gets {{viral_comments}}. |

So the comment section must do five things:

- Take a comment on a photo, or a reply to any comment, at any depth.
- Show a photo's comments with replies folded under the comment they answer, and unfold them on a tap.
- Load a long thread one part at a time.
- Show each comment's reply count, and the photo's, right.
- Delete a comment without losing the replies under it.

A viral photo is the hard case. It gets {{viral_comments}}, up to {{hot_replies}} in its first minutes.

A page of comments should open in a few hundred milliseconds, even with {{hot_opens}}.

We're not building likes on comments, or sorting by them; Go deeper comes back to that. Nor new replies that pop in while someone reads, spam filters, or notifications.

## Step 1: Save each reply under its parent {#one-table}

Priya replies to Rosa's answer. Anyone who opens the photo must see her reply folded under Rosa's.

> Think first: Priya replies to Rosa's answer. What's the least we store so her reply shows under Rosa's?

Each comment needs to know one thing about the tree: which comment it answers. So keep one table, one row per comment. A row holds the comment's id, the photo, its parent comment, the author, the text and the time. A comment on the photo itself has no parent.

```sql
CREATE TABLE comments (
  id      BIGINT PRIMARY KEY,   -- from the database's counter, so it grows with time
  photo   BIGINT NOT NULL,
  parent  BIGINT,               -- NULL for a comment on the photo
  author  BIGINT,               -- NULL once deleted
  text    TEXT NOT NULL,
  created TIMESTAMP NOT NULL DEFAULT now()
);

-- Priya's reply, 05, under Rosa's answer, 03
INSERT INTO comments (photo, parent, author, text)
VALUES (:lighthouse, 3, :priya, 'I camped there!');
```

BIGINT is a large whole number, and NULL means no value. The primary key is the column that names each row. If the insert leaves out the time, the database fills in its own clock, `now()`.

{{figure: comments-table}}

A reply is one insert. To show the photo, the server reads every row of the photo in one query. Then it builds the tree in memory: it groups the rows by parent, and hangs each group under its parent.

{{figure: thread-tree@rows}}

A row that keeps only its parent's id is an **adjacency list**: each row knows its parent, and nothing more about the tree.

You could instead keep each comment's replies inside it, as one nested document. Then every reply rewrites the whole document of its top comment. And if the server reads the document and writes it back whole, two replies at once each write their own copy, so one overwrites the other.

The table's cost is the read. Every open reads every comment on the photo, and sends them all to the phone. That's fine for Rosa's seven comments, but not for a photo with half a million.

## Step 2: Load a long thread a page at a time {#long-thread}

A famous account shares Rosa's photo, and it goes viral. It gets {{viral_comments}}. Sent whole, that's {{viral_thread_bytes}} to every phone that opens it.

> Think first: The photo has {{viral_comments}}. Theo opens it. What do we send him first?

{{figure: thread-size}}

Send the comments on the photo a page at a time instead, {{page_size}} to a page, oldest first. One page is {{top_page_bytes}}. For now, a comment's replies load only when someone taps it, one level at a time.

There are two usual ways to ask for page two.

| Option | Verdict |
|---|---|
| Send them all, and page on the phone | Breaks: the whole thread goes to every phone |
| Number the pages, and skip rows with OFFSET (skip this many rows first) | Works at a cost: a deleted comment shifts the pages, and late pages are slow |
| Ask for the comments after the last one shown | Our pick |

Page numbers look simple. But say a comment on page one is deleted while Theo reads.

Every later comment moves up one place. The comment that was first on page two is now last on page one, and Theo never sees it. A late page is slow too: the database still walks past every row before it.

{{figure: page-two@by-number}}

So the phone keeps the id of the last comment it showed, and asks for the comments after it. That id is a **cursor**: the last item a page showed, sent back to ask for what comes next.

An index makes this fast. An index is a sorted copy of some columns that points back to the rows. Ours keeps each photo's top comments in id order, so a page is one short range read: rows that sit next to each other in the index.

```sql
CREATE INDEX top_comments ON comments (photo, parent, id);

-- the next page of comments on the photo, after the last one Theo saw
SELECT id, author, text, created
FROM comments
WHERE photo = :lighthouse AND parent IS NULL AND id > :last_shown
ORDER BY id
LIMIT 20;   -- one page
```

A deleted comment can't make Theo skip one, because the next page starts from an id, not a place.

{{figure: page-two@after-last}}

The price: Theo can't jump to page fifty. He can only scroll on, and on a phone nobody asks to jump.

Now look under one comment. Under Theo's sit Rosa's answer, then Priya's reply, then Theo's question again. A tap opens one level, so that's a query per level, each waiting for the last.

## Step 3: Read a whole reply tree in one go {#deep-chain}

Theo taps "View replies" under his comment. The server reads its children and finds Rosa's answer. Then it reads Rosa's children, and finds Priya's reply.

Then Priya's, and finds Theo's own question. Three levels take three queries, each waiting for the one before. A chain twenty deep takes twenty.

{{figure: chain-reads@level-by-level}}

> Think first: Theo's chain is three levels deep. How do we fetch all of it, in reading order, in one read?

Sorting the replies by time won't do. Replies to different comments get mixed, so Kofi's "Same question" lands between Rosa's answer and Priya's reply to it.

Here are four ways to keep a tree in a table.

| Option | Verdict |
|---|---|
| A recursive query on the parent column: one statement that repeats the lookup, level by level | Works at a cost: the database still looks up one level at a time, and the reading order is built after |
| A closure table: a row for every comment and each comment above it | Works at a cost: a reply five deep writes five extra rows, and the order still needs work |
| Nested sets: each comment holds a left and a right number | Breaks: a new reply renumbers every comment after it, on a thread that gets replies all the time |
| A path on every comment | Our pick |

{{figure: tree-tables}}

The recursive query has a worse cost on a big tree. To return Theo's first two replies in order, it must walk all his replies and sort them.

Our pick stores a path on every comment: the ids from its top comment down to itself, joined by dots. Priya's reply has the path 01.03.05: Theo's comment, then Rosa's, then hers. A reply's path is its parent's path plus its own id. So the insert reads the parent's path, takes the next id, then writes its own row.

{{figure: thread-tree@paths}}

Now sort the photo's seven comments by path. You get the thread top to bottom, as it reads on screen. Each reply comes right after its parent. Ids grow with time, so siblings come oldest first.

{{figure: path-order}}

Everything under Theo's comment has a path that starts "01.". So it's one range: from "01." up to, but not including, "01/". In byte order, the slash comes right after the dot. So no other path can fall between them.

```sql
ALTER TABLE comments ADD COLUMN path TEXT COLLATE "C";   -- compared byte by byte
CREATE INDEX thread ON comments (photo, path);

-- everything under Theo's comment, in reading order
SELECT id, path, author, text
FROM comments
WHERE photo = :lighthouse AND path > '01.' AND path < '01/'
ORDER BY path;
```

Two details make the sort work. First, each id is padded to {{id_digits}}, room for any id. Without padding, 10 would sort before 9. Our pictures still shorten each id to two digits.

Second, the column is compared byte by byte. Some ways of ordering text skip punctuation such as the dot, and that would mix branches.

Top comments still page by (photo, parent, id), as in step 2. Their paths aren't next to each other in path order, since each one's replies sit between them.

{{figure: chain-reads@one-read}}

A path stored on every row is a **materialized path**: each row keeps the ids from its top comment down to itself.

Space is the price. A path grows {{level_bytes}} a level, so we cap depth at {{max_depth}}. Nobody nests that deep by hand, and a reply past it sits beside its parent instead.

A comment also can't move to a new parent without rewriting the paths under it. Replies never move, so that's fine here.

On the viral photo, though, Theo's comment has {{theo_replies}} under it. One range read returns them all.

## Step 4: Fold long reply trees {#big-reply-tree}

Theo's comment is first on the viral photo, so everyone sees it. All {{theo_replies}} under it come to {{theo_tree_bytes}} on every open. A page of top comments, each with everything under it, is a huge load again.

> Think first: Theo's comment has {{theo_replies}} under it. What does the first page show under it?

Show a little, and fold the rest. Under each top comment, the first page shows its first {{preview_replies}}, in reading order. Then it shows a line, "View N more replies".

{{figure: folded-screen}}

A tap on that line loads the next {{page_size}} of that tree. That's the range under Theo's path, after the last path shown. The last path is the cursor here, as the last id was for top comments.

{{figure: more-replies}}

The screen indents a few levels. Below that, a reply shows "Continue this thread", which opens it as the top of a new screen.

Loading a part of the page only when someone asks to see it is **lazy loading**.

Folding only direct replies, each with its own "more" button, would bring back one tap and one query per level, the cost step 3 removed.

A first page is now one read for the top comments, and one small read under each, run side by side. That's {{reads_per_open}}, each a short range.

The path cursor has one blind spot. Paths compare level by level, like words in a dictionary.

Say a new reply lands under Rosa's answer while Theo reads. Its path, 01.03.10, sorts before 01.04, because 03 comes before 04 at the second level.

If Theo has already scrolled past 01.04, "View more" never returns it. He sees it the next time he unfolds Theo's thread from the top. The scope allows that, since we agreed to leave live updates out.

And the fold says "View N more replies". Where does N come from, without reading every reply?

## Step 5: Keep each reply count right {#reply-count}

Store the count. Each comment gets a reply count column, and the photo's row keeps its total. Now the problem from the start comes back. Ines and Kofi reply to Theo at the same instant, 9:14:07.

{{figure: two-replies@both-five}}

Each server reads Theo's count, 4, adds one in its own memory, and writes 5. The second write wipes out the first. Two writers that read the same value, where the second write wipes out the first, make a **lost update**.

> Think first: Ines and Kofi reply to Theo at the same instant. How does his count go from 4 to 6, not 5?

| Option | Verdict |
|---|---|
| Count the range under the comment on every open | Works at a cost: thousands of rows read for Theo's comment, on every open |
| Read the count, add one in the server, write it back | Breaks: both read 4 and both write 5 |
| Add one in the database, in the insert's transaction | Our pick |

The fix is that the server never reads a count. It tells the database "set the count to the count plus one". The database runs that as one step on the row, and holds a lock until the change is saved. A lock is a hold that makes any other writer of that row wait.

The insert and its additions run in one transaction: a group of changes saved all together, or not at all. Saving it is called a commit.

```sql
BEGIN;
INSERT INTO comments (id, photo, parent, path, author, text)
VALUES (9, :lighthouse, 1, '01.09', :kofi, 'Found it, thanks');
UPDATE comments SET reply_count = reply_count + 1 WHERE id = 1;    -- Theo
UPDATE photos   SET comment_count = comment_count + 1 WHERE id = :lighthouse;
COMMIT;
```

Here's the race again. Ines's transaction locks Theo's row and makes his count 5. Kofi's waits for that lock, then makes it 6.

{{figure: two-replies@one-after-other}}

A reply adds one to every comment above it, not only its parent. The path already lists them. Priya's reply, 01.03.05, adds one to Theo's comment, to Rosa's answer, and to the photo.

{{figure: priya-reply}}

Two transactions could each lock one row and wait for the other's, forever. That's a deadlock. So every transaction locks its rows in path order: the top comment first, and the photo last. Then one of them always gets every row first.

The fold now has its N. It's the comment's count, less the live replies already on screen. N can count a reply that sorts behind the cursor. So the phone drops the line once a tap returns less than a full page, whatever N says.

Writes pay for this. A reply with five comments above it changes six rows in one transaction. And replies under the same comment take turns on its row. From here on, the Lighthouse photo has nine comments, and Theo's count is 6.

## Step 6: Delete a comment that has replies {#removed-reply}

Rosa deletes her answer, "On the north coast." It says where the lighthouse is, and she'd rather it didn't. Priya's reply and Theo's question sit under it.

> Think first: Rosa deletes her answer. What happens to Priya's reply and Theo's question under it?

| Option | Verdict |
|---|---|
| Remove the row | Breaks: Priya's reply points to a parent that's gone, so it floats on its own or the page drops it |
| Remove the row and every reply under it | Works at a cost: Priya loses her reply because Rosa deleted hers |
| Keep the row, and wipe its words | Our pick |

{{figure: gap-in-thread@row-gone}}

So keep the row, and empty it. Its text and author are wiped at once, and it's marked deleted. The screen shows "Comment deleted" in its place. The replies keep their parent and their paths, so they stay where they were.

{{figure: gap-in-thread@row-kept}}

Marking a row deleted and emptying it, instead of removing it, is a **soft delete**.

The deleted comment no longer counts as a reply. So the same transaction takes one off Theo's count and the photo's. It must take one off only once, even if Rosa taps delete twice.

So the transaction first locks Theo's row, keeping path order. Then it sets the mark, only where the row isn't marked yet. If that changed no row, the comment was already deleted. The server rolls back, which undoes the whole transaction.

```sql
BEGIN;
SELECT reply_count FROM comments WHERE id = 1 FOR UPDATE;          -- lock Theo's row first
UPDATE comments SET deleted = true, text = '', author = NULL
WHERE id = 3 AND NOT deleted;                                       -- Rosa's answer
-- no row changed: it was already deleted, so roll back here
UPDATE comments SET reply_count = reply_count - 1 WHERE id = 1;     -- Theo
UPDATE photos SET comment_count = comment_count - 1 WHERE id = :lighthouse;
COMMIT;
```

`FOR UPDATE` reads a row and locks it, as a change would. Theo's count drops by one, to five, and the photo's total to eight.

A deleted comment takes no new replies: the insert refuses a parent it sees is deleted. A reply already on its way may still land under "Comment deleted", which does no harm.

A deleted comment with nothing under it shows nothing at all. Once a day, a job removes deleted rows that have had nothing under them for a day. That day is far longer than any reply in flight, so none can land under a row as it goes.

The fold counts only live replies as shown, so "Comment deleted" doesn't shrink its N.

The cost is a little space. An empty row stays as long as it has replies, a few dozen bytes. So far, though, everything lives in one database. The app gets {{comments_per_day}}, kept for years.

## Step 7: Spread the comments over many databases {#many-years}

Writes still fit one database: {{write_rate}} in the busiest hour. Space doesn't.

{{keep_years}} of comments come to {{stored_bytes}}, with their indexes. One database holds about {{db_bytes}} comfortably.

{{figure: storage-growth}}

> Think first: Years of comments come to {{stored_bytes}}. How do we split them so a thread still reads as one range?

That's {{shards}} at least, and it keeps growing. So split the comments over many databases. Each one is a shard: a database that holds one part of the rows.

| Option | Verdict |
|---|---|
| Split by comment id | Breaks: a page reads every shard, and a reply's additions land on other shards, outside its transaction |
| Split by year | Works at a cost: old photos still get replies, so every year's database takes writes, and a thread spans years |
| Split by photo | Our pick |

{{figure: two-splits@by-comment}}

We split by photo. A hash turns the photo's id into a number that looks random. That number puts the photo in one of many fixed buckets, far more buckets than shards. A small table says which shard holds each bucket.

So all of one photo's comments live on one shard, with the photo's own row. A new shard takes over some buckets from the others.

{{figure: two-splits@by-photo}}

Every read so far is still one range, on one machine. A reply's insert and its additions are still one transaction. The field that decides which database a row lives on is the **shard key**. Here it's the photo's id.

Reads spread out too. The app gets {{opens_per_day}}, and opening a usual photo's comments takes {{usual_open_reads}}.

In the busiest hour, that's {{shard_open_reads}} for each shard. One serves about {{shard_reads}}, so that fits.

> Know first: Step 1's ids came from one database's own counter, so two shards would hand out the same id. Ids now join three parts: the time, the machine's number, and a counter for ids made in the same millisecond. Each database server is given its own number once. So ids stay unique, still grow with time, and still fit in {{id_digits}}, so old and new paths keep reading order.

Even the viral photo's {{viral_comments}} are tiny next to one database. But all its traffic lands on that one shard, and every reply adds one to the photo's row.

## Step 8: Count the replies on a viral photo {#viral-replies}

The viral photo gets {{hot_replies}} in its first minutes. Every one adds one to the photo's row, and holds that row's lock until it commits. One row takes about {{row_updates}}, one change after another.

{{figure: photo-count-load}}

> Think first: The viral photo gets {{hot_replies}}, and every one adds to the photo's own count. What now?

The photo's row is a **hot key**: one key that sends one row, or one machine, more than it can take.

| Option | Verdict |
|---|---|
| Add shards | Breaks: the photo's count is one row, on one shard |
| Split the photo's count over several rows, summed when read | Works at a cost: it fixes the photo's row only; any comment that turns hot needs the same split, and something must spot it |
| Add up the changes for a second, then write once | Our pick |

Adding up in each server's memory would also cut the writes. But a server that crashes loses what it held, and a count must never lose a reply.

So take the additions out of the insert, and keep them safe in the database. The insert now writes the comment and, in the same transaction, one small row in an outbox table: a table of changes waiting to be applied. The outbox row holds the photo, the new comment's path and the change, plus one. Nothing else locks the photo's row.

A counter worker is a small process that runs beside each shard. A spare copy waits to take over if it stops.

Once a second the worker reads the shard's outbox, adds up the changes per row, and applies one update per row. Then it deletes the outbox rows it used. All of that is one transaction.

{{figure: counter-worker}}

```sql
BEGIN;
SELECT id, photo, path, change FROM outbox LIMIT 10000 FOR UPDATE;
-- the worker adds up the changes per comment and per photo, in memory
UPDATE comments SET reply_count = reply_count + :sum WHERE id = :comment;  -- once per comment
UPDATE photos   SET comment_count = comment_count + :sum WHERE id = :viral;
DELETE FROM outbox WHERE id = ANY(:ids_read);                              -- the rows it used
COMMIT;
```

As in step 6, `FOR UPDATE` locks the rows it reads, so a spare running at the same moment never applies them too. If the worker crashes halfway, the transaction rolls back. The outbox rows are still there, so the next run applies them. Nothing is lost, and nothing is added twice.

A delete works the same way. It marks the row and writes a minus one to the outbox, in one transaction.

It costs freshness. Counts now trail the replies by a second or two. Your own reply still shows at once, because your phone adds it to what it shows. A count can be a moment behind, but it never loses a reply.

The writes are fixed. But everyone opening the viral photo reads the same first page, from the same shard.

## Step 9: Serve the viral photo's first page {#viral-page}

The viral photo gets {{hot_opens}}, all on one shard. At {{reads_per_open}} each, that's {{hot_reads}}.

One shard serves about {{shard_reads}}, as step 7 said.

{{figure: page-reads}}

> Think first: {{hot_opens}} open the viral photo's comments, all on one shard. Does each need its own reads?

Everyone sees the same first page. So we can build it once and keep it. A copy of an answer kept close at hand, so it isn't worked out again, is a **cache**.

| Option | Verdict |
|---|---|
| Copies of the shard, to share the reads | Works at a cost: every copy still does every read of every open, so one photo needs many copies |
| Page one in a shared cache, such as Redis, an in-memory store | Works at a cost: every open reads one key on one node, {{hot_page_rate}} |
| Page one in each server's own memory, for a moment | Our pick |

A shared cache is the usual first answer, and it's fine for most photos. But page one, with its folded replies, is {{page_bytes}}. All of the viral photo's opens read that same key, so one cache machine would send {{hot_page_rate}}.

A usual network card sends {{nic_rate}}, so that's nearly all of it.

Our pick: each server that answers phones keeps page one in its own memory, for {{cache_ttl}}.

When the copy expires, the next open on that server rebuilds it. The other opens on that server get the old copy for that moment. The very first time, there's no old copy, so they wait for that one build.

So the shard sees one rebuild per server every {{cache_ttl}}: {{rebuild_reads}}, well under what it serves.

{{figure: page-one-copy}}

Each server keeps a bounded number of pages, and drops the least recently opened first. Later pages and unfolded replies have far fewer readers, so they still go to the shard.

Freshness pays again. Page one can be up to {{cache_ttl}} old, on top of the counter worker's second. A new reply, a new count or a delete shows there within that time, though nothing tells the servers.

Your own reply must still show at once, even on a refresh that gets an old page one. So the phone keeps the replies it just sent. It merges them by id into any page it gets, until they appear there.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Priya's reply, end to end.

{{figure: flow-reply}}

1. Priya replies to Rosa's answer. Her phone sends the text, the photo and the parent's id.
2. A server hashes the photo's id to its bucket, looks up that bucket's shard, and reads the parent's path there.
3. In one transaction, it inserts her reply, with a new id and the parent's path plus that id, and an outbox row.
4. It answers her phone, which shows her reply under Rosa's at once.
5. Within a second, the shard's counter worker adds one to Theo's comment, Rosa's answer and the photo. It deletes the outbox row in the same transaction.
6. Within {{cache_ttl}} more, page one on every server shows her reply and the new counts.

The second is Theo opening the photo's comments.

{{figure: flow-open}}

1. Theo's phone asks for the photo's first page.
2. The server that takes it has page one in memory, built at most {{cache_ttl}} ago.
3. If not, one open on that server reads the first top comments, and the first replies under each by path, side by side. It keeps the page.
4. Under his own comment, Theo sees its first replies, and "View N more replies": the count, less the live replies shown.
5. A tap reads the next replies under his path, after the last one shown, from the shard.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on storing the tree, paging inside it, and the counts. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: depth, order, what a count counts, deletes, size |
| 10 | Steps 1 to 3: the parent column, pages by cursor, the path |
| 10 | Steps 4 to 6: folding, counts under a race, deletes |
| 15 | Steps 7 to 9: shards by photo, the viral photo's counts and first page |
| 5 | Questions, and whatever they push on |

Don't open with arithmetic. Do each sum where it decides something: the viral thread against a phone, years of storage against one database, and the viral photo against one row and one shard.

Expect a push on one of these. Each is answered under Go deeper.

- Sort top comments by most liked.
- How long can a path get?
- Why not a closure table, or a graph store?
- How do you know the counts are right?
- A phone sends the same reply twice. What happens?
- A shard's machine dies. What does a reader see?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table and a parent column, and let each ask and each number change it.

1. A reply is a row that knows its parent.
2. A long thread loads by cursor: the comments after the last one shown.
3. A path on every comment reads a whole reply tree in one range, in reading order.
4. Long trees fold: a few replies, then "View N more", by the same cursor.
5. Counts change in the database, in the insert's transaction, so two replies never lose one.
6. A deleted comment keeps its row, emptied, so its replies stay.
7. Comments split by photo, so a thread stays on one shard.
8. A viral photo's counts are added up once a second from an outbox.
9. Page one of a viral photo is kept in each server's memory for a moment.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Sorting by most liked {#most-liked}

Say top comments sort by likes, most first. Keep a likes column, and a second index on (photo, parent, likes, id), so replies stay out of it. The cursor becomes two values: the last comment's likes and its id. The next page asks for comments with fewer likes, or the same likes and a smaller id.

{{figure: likes-cursor}}

Likes on a viral comment come fast, so they go through the outbox too, like reply counts.

Likes keep changing as people read. A comment that gains likes can jump above the cursor, so this reader never sees it. One that loses likes can drop below and show twice; the phone skips ids it has already shown. Most apps accept both, since a reader can't tell.

Replies usually keep reading order under their parent, oldest first. A reply makes sense only after what it answers, and sorting each level by likes would break the path's order.

### How long a path can get {#path-size}

Each level adds {{level_bytes}}: an id of {{id_digits}} and a dot.

At our cap of {{max_depth}}, the longest path is {{path_max_bytes}}. Most databases limit one index entry to a few kilobytes, so the cap keeps every path well inside it.

A reply to a comment at the deepest level is saved beside that comment instead, with the same parent, and it names who it answers. Nobody reaches that depth by hand, so it's a guard, not a feature.

Ids could be stored as eight raw bytes a level instead, and still sort the same. Digits take more than twice the space, but are easier to read while you debug.

### Other ways to store a tree {#other-trees}

{{fig:tree-tables}} sums them up. A recursive query needs no extra column, so it suits small trees and rare reads. A closure table also answers "everything above X", and handles moves well. Nested sets read fast but renumber on every insert, so they suit trees that rarely change, such as categories.

A graph store is a database built for nodes and the links between them. A thread is a simple tree read in one order, so a table with a path does the job without a second store.

### Checking the counts {#count-check}

Counts can drift. A restore from a backup, a bug, or a hand fix can leave a count off. So a nightly job samples comments and checks each one.

Stored counts trail the outbox, so a plain recount would see false drift. In one transaction that sees one moment, the job reads the stored count, counts the live replies, and sums the pending outbox changes under that path. Drift is the live count, less the stored one, less the pending ones. The job writes any fix to the outbox, so it still goes through the counter worker.

The outbox is a table on the same shard, so the worker's sums and its deletes are one transaction. A log, such as Kafka, is common in its place: an append-only list that workers read in order. But a relay that copies rows onto a log can copy one twice. Then the worker needs each change's id, and a record of which ids it has applied.

### New replies while someone reads {#new-replies}

The simplest way is to ask every few seconds. The phone sends the newest id it has, and the server says how many top comments came after it. The phone shows a "new replies" banner, and loads them on a tap.

A busy thread can keep a connection open instead, so the server can send a short note when something changes. Either way, the page never inserts comments in the middle of what someone is reading.

### Moving a photo to another shard {#move-photo}

Shards fill unevenly, so sometimes a photo's thread moves. Copy its rows to the new shard while it keeps getting replies.

Then pause writes for that photo for a moment, and copy the last changes and the outbox rows. Last, add the photo itself to the bucket table, pointing to the new shard. That entry wins over its bucket's.

Time-first ids help here. The new shard makes new ids from its own clock and machine number. As long as its clock isn't behind the old shard's, they sort after the old ones, so paths keep reading order across the move.

### A reply sent twice {#sent-twice}

Priya taps Send. Her reply is saved, but the answer is lost on a weak network, so her phone sends it again. Without a guard, that's two copies and two additions to every count above them.

So the phone makes an id once, when she taps Send, and sends it with every try. An id like this is an **idempotency key**: it lets a request sent twice be done once. A unique index on (author, request id) refuses the second insert. The server then finds the first row and returns it, as if it had just saved it.

### When a shard fails {#shard-fails}

Each shard has a standby: a second machine that keeps a copy of every change. A commit waits until the standby has it too. So a failover, the standby taking over, loses no saved reply. The cost is slower writes.

While the standby takes over, new replies fail. The phone retries with the same request id, so nothing is saved twice. Servers keep showing their copy of page one, so readers of the viral photo barely notice.
