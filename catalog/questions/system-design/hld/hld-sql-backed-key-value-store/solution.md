## The question {#question}

Saltmarsh is an online shop. Its catalog team keeps each item as a small document, with a price, a text and a few other fields. They want to put a document under an id, and get it back by that id. The data stays in the relational database they already run: one that keeps its data in tables of rows, such as PostgreSQL.

{{figure: question}}

Two people share this story: Anya runs a pricing tool, and Leo writes the texts. Both open the same teapot, and both forms say 40. Anya takes 5 off, and saves 35. Then Leo fixes the text and presses Save, and his form still says 40.

What happens to Anya's 35? Keep that in mind. Step 3 answers it, and the same answer settles much of what follows.

## What we're building {#scope}

Ask before you design. These answers shape every step.

| You ask | They say |
|---|---|
| What does a put send, one field or the whole document? | The whole document. The team's tools load an item, change it and save it back. |
| How big is a document, and how many items are there? | About {{doc_bytes}} each, never over 64 KB, and {{items}}. |
| Who reads, and how often? | The shop's product pages. On a sale evening, {{peak_reads}}, and most want the same popular items. |
| How soon must shoppers see a saved change? | About a second, normally. Up to a minute if something of ours breaks. |
| If two people edit the same item, may the later save win? | No. Nobody's change may vanish without them being told. |
| Can an item be withdrawn? | Yes. From then on it should look like an item that doesn't exist. Sometimes it comes back. |

So we're building get, put and remove, each by id, with a clear answer when an item isn't there. No save may silently erase another. And the person who saved must see their own change at once.

We're not building search by a field, such as every teapot under 30, or a history of old versions. Photos live elsewhere, and the document holds their addresses.

## The numbers that matter {#numbers}

Four numbers decide things here. They are assumptions, agreed with the interviewer.

- **The shop's reads:** {{peak_reads}} at peak. That's more than the team's database can take, so most reads must be answered without it.
- **The database's share for the shop:** {{db_reads}}. This is what's left once saves and the editors' own reads have their part.
- **The whole catalog:** {{catalog_bytes}}. It fits on one database, and even in one machine's memory. So we never split it over machines.
- **Saves:** {{peak_saves}}. One database takes those with ease, and two people on one item at once is rare.

The full list below also names parts that later steps explain.

{{all-numbers}}

## Step 1: Keep each item in one row {#one-row}

The team wants to put a document under an id, and get it back by that id. Start with the smallest design that does it.

> Think first: The team wants to store a small document under an id and get it back. What does the table look like?

One table, one row per item. A row holds the id, the document, and when it was saved.

{{figure: item-table}}

```sql
CREATE TABLE items (
  id       text PRIMARY KEY,
  doc      jsonb NOT NULL,
  saved_at timestamptz NOT NULL
);

-- get
SELECT doc FROM items WHERE id = 'teapot';
```

The id is the table's **primary key**, the column that names a row. The database keeps it unique, so there's never a second teapot. It also keeps an index on it: a sorted lookup that leads straight to one row. So a get takes a few milliseconds, however many items there are.

A small service sits in front, and offers get and put. Put writes the whole document, adding the row or replacing it. The document goes in one JSON column: plain text with named fields, so a teapot and a lamp can have different ones.

| Option | Verdict |
|---|---|
| A column for every field | Works at a cost: the database checks each field, but every new kind of item changes the table |
| A row for every field of every item | Works at a cost: one get gathers many rows, and one put changes many |
| One row per item, with the document in one column | Our pick |

The cost is that the database no longer checks the fields, so the service checks a document's shape and size before it saves. Finding items by a field is slow too, unless we add an index for it.

One case is still open. What does get answer for an id that has no row?

## Step 2: Say clearly that an item doesn't exist {#not-found}

A page asks for the jug, and there's no jug in the table. If the service sends back an empty document, the page shows a product with no name and no price.

> Think first: A page asks for the jug and there's no such row. What should the service send back?

Get needs three different answers, as {{fig:three-answers}} shows.

{{figure: three-answers}}

- **The item,** with its document.
- **Not found** (HTTP 404, the web's standard code for it). The database answered, and there's no such row.
- **Try again** (HTTP 503). It gave an error, or no answer in time.

The last two are easy to mix up. A timeout must never turn into "not found".

The page acts on the difference. On "not found" it hides the link for now, since the item may come later. On "try again" it keeps the link and asks once more. If a slow database made us say "not found", the page would hide a teapot that is on sale.

The cost is that every caller handles three answers, not one.

Reading is settled. Saving isn't. Put replaces whatever is in the row, whoever wrote it.

## Step 3: Stop one save erasing another {#version-check}

Back to the question from the start. Anya and Leo both open the teapot at 40. Anya saves 35. Then Leo saves his new text, and his document still says 40.

> Think first: Anya and Leo both opened the teapot at 40. She has saved 35. He now saves a new text, with 40 still in his document. How do we stop him undoing her price?

{{figure: edits-lost}}

Anya's price is gone, and nobody was told. This is a **lost update**: one save silently erasing another that it never saw.

The trouble is that Leo's save doesn't say what it was based on. So give every row a version number, in a new column, and have every get return it. A put must send back the version it started from. The service then saves in one statement:

```sql
-- Anya's save, started from version 7
UPDATE items
SET doc = :doc, version = version + 1, saved_at = now()
WHERE id = 'teapot' AND version = 7;
```

Anya's save finds version 7, changes one row, and makes it version 8. Leo's save also says 7, but the row is now 8. So it changes no rows, and the service tells him it was refused.

{{figure: edits-checked}}

The check and the write are one statement, so nothing can slip between them. Had the service read the version first and saved after, two saves could both read 7, and both pass.

A new item is sent with version 0, meaning "I believe there's no such item". Its first save makes version 1. That one is an insert, and the primary key lets only one person win.

This is **optimistic locking**. Nobody waits, and a clash is caught when saving.

| Option | Verdict |
|---|---|
| The last save wins | Breaks: Anya's price goes back to 40, and nobody is told |
| Keep the row locked in the database while someone edits | Breaks: a person edits for minutes, and a closed laptop keeps everyone else out |
| Mark the item as being edited, with a time limit | Works at a cost: others wait behind a forgotten mark, and a save made after the limit still needs the version check |
| Save only if the version hasn't changed | Our pick |

The cost is that a caller must read before it writes, and a put with no version is turned away. And someone's save can be refused after they did the work. What should Leo do now?

## Step 4: Give a refused save something to work with {#refused-save}

Leo's save was refused because the teapot is now version 8. Suppose his page just sends the same document again, with version 8 on it. It goes through, and Anya's price is lost after all.

> Think first: Leo's save is refused because the teapot is now version 8. What should the service send back, and what should his page do with it?

A version on a put means "I have seen this", so the page mustn't claim one it hasn't looked at. The service answers "conflict" (HTTP 409), and sends the row as it is now: version 8, with its document.

Leo's page now has three documents: version 7, which he started from, version 8, and his own form.

{{figure: three-documents}}

Compare 7 with 8, and you see what Anya changed: the price. Compare 7 with his form, and you see what Leo changed: the text.

They changed different fields, so the page takes her price and his text, and saves with version 8. That makes version 9, with both changes. This is a **three-way merge**.

Version 8 alone isn't enough. It differs from Leo's form in both the price and the text, and only version 7 shows who changed which.

If both had changed the price, the page would show Leo both values, and he picks.

The service never merges, because it doesn't know what the fields mean.

A program does the same without a person. It makes its change again on the row that came with the refusal, and gives up after a few tries.

The cost is a little merging code in each tool. And since two changes to different fields can still disagree in meaning, Leo sees the merged item before it's saved.

A refusal now means "someone else got there first". Is that always true?

## Step 5: Recognise a save that is sent twice {#repeat-save}

Go back to Anya's save. It worked, and made version 8. But the answer got lost on the way back, so her tool sends the same save again.

> Think first: Anya's save worked, but the answer got lost, so her tool sends it again with version 7. What goes wrong, and how do we tell this from a real clash?

{{figure: answer-lost}}

The second send is refused, by her own first save. The tool takes that for a clash, so it follows the rule for programs, and takes 5 off the row it was sent. The price goes from 35 to 30.

The version can't tell these two cases apart. So Anya's tool gives each save an id of its own, and keeps that id when it sends the same save again. The service keeps the id in a second table, `saves`, with the version that save made.

> Know first: A **transaction** is a group of changes that the database makes all together, or not at all. They take effect at the commit, the moment the database confirms them.

```sql
BEGIN;
UPDATE items SET doc = :doc, version = version + 1, saved_at = now()
WHERE id = 'teapot' AND version = 7;
-- only if that changed a row
INSERT INTO saves (save_id, item, version, saved_at)
VALUES ('a-17', 'teapot', 8, now());
COMMIT;
```

{{figure: saves-table}}

Now a put that changes no rows has one more question to ask: is this save id already in the table? If it is, the save already happened, and the answer is "saved, version 8". If it isn't, this is a real clash.

Both writes commit together, so an id is there exactly when its save is. An id like this is called an **idempotency key**.

| Option | Verdict |
|---|---|
| Never send a save again | Breaks: the tool can't tell a save that worked from one that never arrived |
| Keep only the last save's id, on the item's row | Works at a cost: no second table, but once Leo has saved after Anya, her id is gone |
| A table of save ids, written with the save | Our pick |

It costs one small row per save, kept for {{save_ids_kept}}. Tools stop sending again within minutes, so that's plenty. A save sent after that is treated as a clash.

Saves are safe now. But every read still goes to the table, and the sale starts tonight.

## Step 6: Answer popular items from memory {#popular-items}

One read by id is quick. The trouble is how many arrive at once, most of them for the same few items.

> Think first: On sale evening we get {{peak_reads}}, and our database takes {{db_reads}}. Most want the same items. What do we add?

{{figure: read-load@uncached}}

Put a cache beside the service: a machine that keeps copies in memory, such as Redis. Each copy sits under its item's id, together with its version.

A get asks the cache first. If the copy is there, that's the answer. If not, the service reads the row, leaves a copy in the cache, and answers. Callers still just call get, so this is a **read-through cache**.

{{figure: hit-and-miss}}

Each copy expires after {{copy_ttl}}. On a sale evening we expect the cache to answer {{hit_share}} of reads. That leaves the database with {{db_misses}}, well inside its share.

{{figure: read-load@cached}}

| Option | Verdict |
|---|---|
| A bigger database machine | Works at a cost: it may carry this sale, but it reads the same teapot thousands of times a second, and the next sale is bigger |
| Read-only copies of the database | Works at a cost: {{copies_needed}} with a spare, each holding the whole catalog and running a moment behind |
| A cache of the popular items | Our pick |

Can one cache machine take it all? We assume one answers {{cache_reads}}. The whole peak is half that, or {{peak_bytes}} each second. We also assume a network link of {{cache_link}}, which carries over ten times that. So even if every shopper wanted the teapot, one machine would do.

The share depends on shoppers wanting the same items, as they do in a sale. And there are now two copies of the teapot. Anya saves 35, and shoppers can see 40 for another minute, when we agreed on about a second.

## Step 7: Show a saved price straight away {#fresh-copy}

Anya's 35 is in the table, and the cache goes on saying 40 for up to {{copy_ttl}}.

> Think first: Anya's 35 is in the table, and the cache still says 40. Who should fix the cache, and when?

The service does the save, so it already has the new document. Once the database has committed, it writes version 8 over the copy in the cache. Then it answers Anya.

{{figure: save-then-copy}}

The next shopper sees 35. This is **write-through**: each save also updates the cache.

It happens after the commit, never before. If the service wrote the cache first and the save was then refused, shoppers would see a price that was never saved.

A person must always see their own change. So there's a second kind of get for editing tools, one that asks for the latest and always reads the row. If a tool starts from an old copy by mistake, its save is refused, because the version is checked against the row, never the cache.

| Option | Verdict |
|---|---|
| Make copies expire after a second | Works at a cost: each popular item is read from the database again every second, whether it changed or not |
| Remove the copy from the cache after a save | Works at a cost: it throws away a document we already hold, and leaves an empty place, where an old copy can land |
| Write the new copy after the commit | Our pick |

If the service dies between the commit and the cache, or can't reach the cache, the save stands. The old copy stays until it expires, about a minute at most. That's the minute we agreed on for when something breaks.

But now two kinds of writer put copies in the cache, saves and reads. Which one gets there last?

## Step 8: Keep an old copy from winning {#newer-only}

A shopper's read misses the cache, and loads version 7 at price 40. Before it stores the copy, its server pauses for a moment. Meanwhile Anya saves, and version 8 goes into the cache.

> Think first: A slow read loaded the teapot at version 7. Before it stores its copy, Anya's version 8 reaches the cache. How do we keep 7 from landing on top?

{{figure: old-copy-wins}}

Then the server wakes, and stores version 7 on top. The shop says 40 again. That's a **stale set**: an old copy stored over a newer one.

Removing the copy on each save wouldn't help. The slow read would find the place empty, and its old copy would go straight in.

But each copy already carries a version, so use it. The cache takes a copy only if it has none, or if the new one's version is higher.

{{figure: higher-version}}

Version 7 arrives, finds 8, and is turned away. The slow reader is given 8 in its place. Two saves whose copies arrive in the wrong order are covered by the same rule.

```text
store(id, new):            runs inside the cache, as one step
  held = the copy under id
  if there is no held, or new.version > held.version:
      keep new for 60 seconds
  return the newer of the two
```

The compare and the store are one step inside the cache, for the same reason as in step 3. Redis, for one, can run a short script like this, and lets no other request in until it ends.

Is that enough? The rule needs version 8 to still be there when 7 arrives. Three things see to that:

- The cache has memory well beyond {{catalog_bytes}}, so it doesn't push copies out to make room.
- Version 8 stays for {{copy_ttl}}.
- A server that wakes late throws its copy away. Just before it stores one, it checks the time since it asked the database. Over {{load_timeout}}, it doesn't store.

An old copy can still slip through, after a cache restart, or a long pause right after that check. That's what the expiry is for: it's gone within a minute.

The cost is that every writer has to go through the rule. It works for items that exist. What about all the reads for one that doesn't?

## Step 9: Remember that an item doesn't exist {#cached-missing}

Marketing sends a sale email that nobody planned for. It links to the jug, which Anya hasn't created yet. There's no jug to keep in the cache, so every click goes to the database.

> Think first: The sale email links to the jug, and the jug doesn't exist yet. The email brings {{email_reads}} for it. Why doesn't the cache help, and what would?

That's {{email_reads}} against the {{db_reads}} the database has for the whole shop. One missing item is enough to sink it.

So keep the answer "no such item" in the cache too, under the jug's id. This is **negative caching**. Store it as version 0, the same 0 that a new item is sent with in step 3.

The entry expires like any other copy. So the database is asked about the jug when the entry runs out, and not at every click between. The clicks that come before the new answer is back still slip through, and the database can take those few.

Now Anya creates the jug. Her save makes version 1, and goes into the cache by the rule from step 8.

{{figure: jug-entry}}

1 is higher than 0, so the jug appears straight away. And a slow read that found no row can't hide it again, because 0 is lower than 1.

The cost is a small entry for each missing item that anyone asks for. And if a new item's copy never reaches the cache, the item stays "not found" until the entry runs out, about a minute at most. With no expiry, it would stay missing for good.

The jug went from missing to there. The teapot is about to go the other way.

## Step 10: Withdraw an item and let it come back {#removed}

The teapot, now at version 9, is withdrawn. Say we delete its row. No row counts as version 0, and the cache holds 9, so it turns the news away. For up to a minute, shoppers see a teapot we no longer sell.

> Think first: We stop selling the teapot, now at version 9. What should happen to its row?

Make the removal one more version. The row stays. Its document is emptied, a new column marks it as removed, and its version goes from 9 to 10.

{{figure: teapot-row}}

A removal is a save like any other. It has the version check, and it has a save id, so a withdrawal sent twice isn't taken for a clash. A row left like this is called a **tombstone**.

Version 10 goes into the cache, and beats 9. A get that finds it answers "not found". So callers see no difference from an item that never was.

When the teapot comes back, someone puts it with version 0, as for any new item. This time there is a row, but it's marked as removed. So the service fills it again, as version 11:

```sql
INSERT INTO items (id, doc, version, removed, saved_at)
VALUES ('teapot', :doc, 1, false, now())
ON CONFLICT (id) DO UPDATE
  SET doc = :doc, version = items.version + 1,
      removed = false, saved_at = now()
  WHERE items.removed;
```

With no row, as for the jug, this adds one at version 1. With a row, the part after `ON CONFLICT` runs, and fills it only if it's marked as removed. If the item is on sale, nothing changes, and that's a clash.

The update from step 3 needs one more condition: `AND NOT removed`. Without it, a save sent with version 10 would fill the document, leave the row marked as removed, and be told "saved".

| Option | Verdict |
|---|---|
| Delete the row, and delete the copy in the cache | Breaks: a read that loaded version 9 just before finds the place empty, and puts the teapot back |
| Delete the row, and start again at 1 if it returns | Breaks: in time the new teapot reaches version 9 too, and a form left open on the old 9 can save over it |
| Keep the row, marked as removed, as version 10 | Our pick |

The cost is a small row for every item ever withdrawn. Any other query on the table must remember to skip them.

Every clash now has the same rule. What's left is load. What happens in the moment when a popular copy expires?

## Step 11: Load a popular item once, not once per reader {#one-load}

The jug is on sale now, and the email still brings {{email_reads}} for it. Once a minute, its copy expires. Loading it again takes {{load_ms}}, and every read that arrives in that time misses too.

> Think first: The jug's copy expires while {{email_reads}} want it, and a load takes {{load_ms}}. What reaches the database, and how do we make it less?

That's {{email_burst}}, all for the same row, where one load would do. On a good day it's only waste. The database clears them in about {{burst_ms}}.

On a bad day it hurts. Say the database has slowed down, and a load takes {{slow_load_ms}}. Now {{slow_burst}} miss before the first load is back. They all ask the same thing, of a database that's already behind.

So let one load answer them all. On each server, the first read of the jug to miss starts the load. Any other read of the jug there waits for it, and takes the same answer.

{{figure: shared-load}}

This is **request coalescing**: many reads of one item share a single load. Each server does it alone, with a small list in memory of the loads it has running. So an expiry costs about one load from each of the {{servers}}, however popular the item or slow the database.

| Option | Verdict |
|---|---|
| Let each read load for itself | Works at a cost: dozens of needless loads at each expiry, and far more when the database is already slow |
| A lock in the cache, so one server in the whole fleet loads | Works at a cost: one load in place of ten, but the lock needs an end time, in case its server dies. Worth it with a thousand servers |
| One load per item on each server | Our pick |

The cost is shared bad luck. If the load is slow, they all wait. It's given up after {{load_timeout}}, and then they are all told "try again".

A get for the latest never joins a load. That load may have read the row just before the editor's own save.

This handles one copy running out. What if every copy goes at once?

## Step 12: Lose the cache and keep the database {#cache-down}

The cache machine dies at the height of the sale. Every read is now a miss. Sharing helps only when reads of one item arrive within {{load_ms}} of each other, and for most items they don't.

> Think first: The cache dies in the middle of the sale, and {{peak_reads}} turn to a database that takes {{db_reads}}. What should happen to them?

If they all go through, nearly all of them time out, and the saves with them.

So limit how many loads may run at once. One load takes {{load_ms}}, so about {{loads_at_once}} running at any moment use up the shop's share. Spread over our {{servers}}, each gets {{loads_per_server}}.

{{figure: load-places}}

A read that can share a running load needs no place. Any other waits up to {{place_wait}} for one to come free, and is then told "try again". Turning some requests away so the rest still work is **load shedding**. If the database slows down, each place frees up later, so fewer loads get in.

Saves, and the editors' reads of the latest, have places of their own. So Anya can still work.

A dead cache must not hold anyone up either. Each call to it gets {{cache_timeout}}, and then the service goes on without it. A save that can't reach the cache still succeeds, because its row is committed.

{{figure: cache-lost}}

With no cache at all, up to {{shed_share}} of reads at peak are told "try again". It must be "try again" and never "not found", or pages would hide real items.

| Option | Verdict |
|---|---|
| Let every read through | Breaks: up to five times what the database takes |
| Only a standby cache machine | Works at a cost: until it takes over, and while it fills, reads still fall on the database |
| Limit the loads, and turn the rest away | Our pick, with a standby so it ends soon |

A standby takes the cache's place after {{standby_after}} of silence. One watcher decides that and switches every server, never each server for itself. Were they split between two caches, a save would update only one, and the other would show the old price until it expired.

The standby starts empty, and the reads that get through fill it, popular items first. A standby that copied the cache a moment late could bring back old versions, even a withdrawn teapot.

## The final design {#final}

Here's the whole system.

{{figure: map}}

One thing isn't drawn. The database has two standby machines of its own, and a save is confirmed only once one of them has it. "The database machine dies", under Go deeper, shows why.

The table decides, and everything else repeats what it said. Two flows show it on a normal evening, with the teapot back on sale at version 11.

First, a shopper opens it just after its copy has expired.

{{figure: flow-read}}

For {{hit_share}} of reads, the copy is there, and the table is never asked.

Next, Leo changes its text once more.

{{figure: flow-save}}

If the row had moved on from 11, the fourth arrow would change no rows. The service would then look for the save id. If it's there, the answer is "saved". If not, it's "conflict", with the row as it is now.

Here's what each part stores.

{{figure: stores}}

Lose the cache or a server, and nothing that was saved is lost. It can all be read again from the tables.

## In the interview {#interview}

The table takes a minute. Spend your time on who wins when two things write the same place, and on what reaches the database. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: whole documents, clashes, how fresh, removals, and the sizes |
| 10 | Steps 1 to 3: one row per item, three answers, the version check |
| 8 | Steps 4 and 5: what a refused save gets back, and a save sent twice |
| 12 | Steps 6 to 8: the cache, keeping it fresh, and the old copy that arrives late |
| 10 | Steps 9 to 12: missing items, removals, one load per item, and losing the cache |

Don't start with the cache. Wait until the reads outgrow the database, and say so.

Expect a push on one of these. Each is answered above or under Go deeper.

- Two saves arrive at the very same instant. Why can only one win?
- A stock count changes many times a second. Does this design still fit?
- The database machine dies. What is lost?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one row and two people. One number on that row settled most of it.

1. One row per item, under its id, with three clear answers to a get.
2. Two people on one item: a save goes through only if the version hasn't changed.
3. A refused save: send the row back, and let the page merge. A repeated one: recognise its id.
4. Too many reads: copies in a cache, updated after each commit.
5. A late old copy, a missing item, a withdrawn item: the higher version wins each time.
6. Too much at once for the database: one load per item on each server, and a limit on all of them.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Why only one of two saves can win {#one-winner}

Step 3 said nothing can slip between the check and the write. Here is why, when Anya's save and Leo's reach the row at the same instant.

{{figure: same-instant}}

The first update to reach the row takes its **row lock**, the database's hold on that one row until the transaction ends, a few milliseconds later. Leo's update finds the row held, and waits. When Anya's commits, his doesn't carry on with the row it first saw. It checks `version = 7` again on the row as it is now, finds 8, and changes nothing.

This is how a database such as PostgreSQL works at its usual setting. At a stricter one, Leo's update fails with an error, which the service treats as "no rows changed".

A put that changed no rows then looks things up, in this order:

1. Is the save id in `saves`? Then answer "saved", with the version it made.
2. Is there a row? Then answer "conflict", with the row, or say it was removed.
3. No row, though the put named a version? Then answer "not found".

### An item that many programs change {#many-writers}

Optimistic locking suits people, because two of them on one item is rare. A stock count is different. In a sale, dozens of orders a second lower the same number. Most saves would be refused, tried again, and refused again.

So keep the stock out of the document. Give it a small table of its own, and let one statement do the sum:

```sql
BEGIN;
INSERT INTO stock_orders (order_id, item)
VALUES ('o-52', 'teapot') ON CONFLICT DO NOTHING;
-- only if that added a row
UPDATE stock SET n = n - 1
WHERE item = 'teapot' AND n > 0;
-- if this changed no row, none is left: ROLLBACK instead
COMMIT;
```

There's no version to send, because an order doesn't care what the number was. It only needs one to be left. Orders still take turns at the row, but none is refused for being second.

The order's id does the job of step 5's save id. An order whose answer was lost is sent again, finds its id already there, and takes nothing more.

A program that must read, work something out and then write can hold the row lock meanwhile. It takes milliseconds, where a person takes minutes.

### The burst when a copy expires {#copy-expires}

On a good day, the {{email_burst}} of step 11 are only waste. On a normal sale evening, about {{usual_loads}} are already running, and the database runs about {{loads_at_once}} at once. So some of the new ones wait, for a few milliseconds. Then the first one back fills the cache, and the burst is over.

But it grows as the database slows, because more reads miss before the first load is back.

{{figure: expiry-burst}}

With shared loads, a slow database makes the burst no bigger. A server never has two loads of the jug running, so there are never more than one for each of our {{servers}}.

Copies filled at the same moment also expire at the same moment. After a standby takes over, thousands of items are filled within seconds. So add **jitter**, a small random extra on each copy's expiry, to spread the next loads over several seconds.

### The database machine dies {#database-dies}

The table is the only copy of the truth, so it needs a second machine, ready to take over. The question is when that standby gets each save.

{{figure: standby-behind}}

In {{fig:standby-behind}}, the standby copies a moment later. Anya was told "saved", and her save died with the database.

Worse, the standby then gives version 8 to Leo's save. Now one number means two different documents. The cache may hold the first version 8, and it refuses the second, because 8 isn't higher than 8.

So use a **synchronous standby**: a second database that has each commit before the save is confirmed. It adds a millisecond or two to a save, and we only have {{peak_saves}}. Keep two of them, and wait for either, so that one failing doesn't stop saves.

But then a save may be on only one of the two. So when the database dies, ask both, and promote the one that is furthest ahead. It has every confirmed save. If only one can be reached, it may lack some, and a person should decide.

The switch can take half a minute. Meanwhile the cache answers for the copies it holds, until they expire. Other reads, and all saves, are told "try again". A tool can safely send a save again with the same save id, whether or not the first one got in.

Why not read from the standby on a miss? If it runs behind, the cache gets filled with an old version. The rule from step 8 catches that only if a newer copy is still there.

### Reads for ids nobody ever made {#made-up-ids}

Step 9 helps when many people ask for the same missing item. A broken script that asks for a million different ids gets nothing from it. Each id is new, so each one misses.

- **Check the shape of the id.** If ours are eight letters and digits with a check digit at the end, most made-up ones are refused before any lookup.
- **Limit each caller.** One that gets "not found" hundreds of times a second is slowed down.
- **The places from step 12 still hold.** So the database is safe, though real reads now compete for those places.

Do the "no such item" entries fill the cache? Each costs one load, and lasts {{copy_ttl}}. At {{db_reads}}, that's about {{missing_entries}} at once, or {{missing_bytes}}. That's part of why the cache has memory beyond the catalog.

If this happens often, each server can hold a **Bloom filter** of every id: a small summary that can say an id is surely not in the table. But a new id has to reach every server's filter first, or the filter would hide the item. So we don't start with one.

### Finding items by a field, and growing {#inside-the-document}

The team will ask for "every teapot under 30" one day. The database can index one field inside the document:

```sql
CREATE INDEX items_price ON items (((doc->>'price')::numeric))
WHERE NOT removed;
```

Each such index makes every save a little slower, so add one only for a question people really ask. When a field must always be there, give it a column of its own. And keep the limit on a document's size, since a huge one makes every get and every copy slower.

If the catalog outgrows one database, split the table by id over several. That's **sharding**. Get, put and remove each touch one id, so each still happens in one database.

Keep an item's rows in `saves` beside it, so a save stays one transaction. At {{catalog_bytes}} and {{peak_saves}}, we're far from needing it.
