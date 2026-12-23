## The question {#question}

A company has tens of millions of documents, product records and support tickets. It wants to search them by meaning, so each one has to become vectors, lists of numbers that lie close together when texts mean similar things. Build the pipeline that makes those vectors, keeps them in step as the sources change, and writes them where search can use them.

Say what happens when a batch fails, when an item changes, and when the model changes. And say how you know nothing is missing.

{{figure: question}}

We'll follow one support ticket. Stovewell sells stoves, and its staff search everything it has by meaning. Ticket 812 is from Lunete, whose stove fills the room with smoke.

At 10:00, Support brings in millions of tickets from an older system it is closing, and 812 is one of them. At 10:02 Ishaan, who answers it, corrects the stove's model. He also takes out the old emails pasted at the end, which hold Lunete's phone number.

At 11:00 the ticket moves to a queue that only a few people may open. At 15:00 Lunete asks for it to be deleted. All day, Maud in Sales searches for "room fills with smoke". She must see only what is true now, and only what she may open.

## What we're building {#scope}

A few words first. A **token** is a piece of a word, the unit a model reads. An **accelerator** is a chip built for a model's sums, such as a GPU.

A **vector index** is a store that finds the vectors nearest to a given one. A **change feed** is a source's own list of its changes, in order, that can be read again.

Now ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What do we turn into vectors, and how much of it? | {{items}} from three sources: products, documents and support tickets. An average one is {{avg_item_tokens}}. The search team decides where a text is cut. |
| How do we hear that something changed? | Each source has a feed of its changes that we can read again from any point. An event names the item and its version, a number that only grows. It may arrive twice. There are {{changes_per_day}}, and only {{text_share}} touch the text. |
| How soon must a change show in search? | Within {{freshness_min}} for a single edit or deletion, deletions for privacy above all. Those always come through the feed. An import, which brings in millions of items at once, should be done within about an hour. |
| Does everything come through the feed? | No. The ticket system clears very old tickets and says nothing. Those may stay in search for a day or two. |
| What can the vector index do for us? | Another team runs it. It takes {{index_write_rate}}. It can check a number kept on a record in the same step as it writes, and change a record's labels without its vector. It can list one item's records, or everything in bulk. Search can be pointed at another index. |
| What happens when the model changes? | A few times a year a larger one comes. Search must keep working, must not get worse, and there must be a way back. |

So the pipeline turns every item into vectors, replaces them when it changes, and removes them all when it is deleted. It moves to a new model without breaking search. And it can show that the index holds what the sources hold.

How well? An edit or a deletion shows within {{freshness_min}}, even during an import. One dead machine or one bad item holds up only its own small piece of work. Nobody finds an item they may not open.

We leave out how the index finds the nearest vectors, where to cut a text for the best answers, and how results are ranked.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{freshness_min}} from an edit to search.** It rules out a nightly run over everything.

**{{fill_accel_h}} for one accelerator to encode everything once.** So we split the work, and one failure must not lose all of it.

**{{index_write_rate}} into the index.** It sets how fast an index can be filled, and how many accelerators are worth having.

**{{index_day_cost}} for one index.** Its machines hold every vector in memory, day and night. That is far more than a day's encoding costs, so a second index shouldn't stand for long.

Encoding isn't on the list, because it's cheap here: {{fill_cost}} for everything, once. The trouble comes from many hands writing the same item, late and out of order.

{{all-numbers}}

## Step 1: Cut a ticket into chunks, a vector each {#chunks}

Maud should find ticket 812 by its meaning. The model that turns text into a vector is called an encoder, and ours reads at most {{max_chunk_tokens}} at once. An average item is {{avg_item_tokens}}.

> Think first: Ticket 812 is longer than the encoder can read. How does it become something Maud can find?

Cut the ticket into *chunks*, short pieces the encoder can read whole, and number them by their *place* in the ticket. We cut at about {{chunk_tokens}}. The encoder turns each chunk into one vector, its **embedding**: a list of numbers for a text, where texts that mean similar things get lists that lie close together.

{{figure: cut}}

Ticket 812 becomes five chunks. Place 1 says the room fills with smoke. Places 4 and 5 are the old emails with Lunete's phone number.

A *worker*, a program with an accelerator, does it all for now. It reads the feed, fetches the ticket, cuts it, encodes the chunks, and writes a record for each to the index. A record is named by its ticket and its place, such as 812/1, and holds the vector.

Search turns Maud's words into a vector too, with the same model, and the index returns the records nearest to it. So 812/1 comes back.

The cost is that one ticket is now several records, and they have to change together. This handles one ticket. Before any change arrives, the index has to be filled once with everything we have, {{vectors}} in all.

## Step 2: Lend the work out in small tasks {#lend}

Filling the index once takes one accelerator {{fill_accel_h}}. If its worker dies near the end, who knows what is done?

> Think first: An encoder dies halfway through the fill. How much work is done again, and how does anyone notice?

Split the worker's job in two. A *planner*, a program with no accelerator, reads the items, cuts them, and saves the chunks' text. It puts the work on a list in a database, as *tasks* of {{task_tokens}} each. The workers with accelerators only encode and write now, so we'll call them encoders.

An encoder borrows one task at a time. The loan is a **lease**: it ends unless the borrower keeps renewing it. After {{lease_s}} of silence the lease is over, and the next free encoder takes the task.

{{figure: loan@borrowed}}

A task is ticked off only when the index has confirmed all its records. If we ticked it off when it's handed out and the encoder died, its items would be missing with no error.

{{figure: loan}}

A task holds about {{task_items}} and takes one accelerator {{task_s}}. When an encoder dies in the middle, only that task is done again, from the start.

| Option | Verdict |
|---|---|
| One job over everything, started again if it dies | Breaks: one death near the end repeats hours of work |
| One task for each item | Works at a cost: little is lost, but the database lends and ticks off every single item, millions of times over |
| Tasks of {{task_tokens}}, on loan | Our pick |

How many encoders? The index takes {{index_write_rate}}, so a fill lasts {{build_h}} at best. {{fill_accels}} are enough to keep up with it, borrowed for that time. More would only wait for the index.

Silence isn't always death, though. An encoder that only froze can wake up and write its records a second time. The text is the same, so today that does no harm. It will, once the two writes hold different text.

And a new encoder finishes the task only if the last encoder was at fault. What if the task itself is?

## Step 3: Halve a task that keeps failing {#halve}

Ticket 640 has a broken file pasted into it. Reading it crashes the encoder's program every time. So its task fails on every encoder that borrows it, and thousands of good items fail with it.

> Think first: The same task has now failed on two healthy encoders. What do we do with it?

Try a failed task once more, in case the machine was at fault. If it fails again, cut it in half and put both halves on the list. The half without the bad ticket finishes. The other half fails, and is cut again at once, until the bad ticket stands alone.

{{figure: halves@first-cut}}

An item like this is a **poison item**: it crashes whatever tries to work on it, every time. It goes on a set-aside list that people look at, with its error. It isn't lent out again until it changes.

{{figure: halves}}

Eight tickets take three cuts. A full task of {{task_items}} needs {{halve_rounds}}.

All that takes about {{halve_min}} of one accelerator. Most of it is starting the encoder's program again after each crash, {{reload_s}} a time. A small program beside each encoder reports a crash at once, so only a dead machine has to be found by its silence.

| Option | Verdict |
|---|---|
| Keep trying the task until it works | Breaks: it never works, and the good items beside the bad one never reach the index |
| Skip the task after three tries | Breaks: thousands of good items are missing because of one bad one |
| Cut it in half until the bad item stands alone | Our pick |

The cost: a ticket set aside is missing from search until someone fixes it. That's fine for a few a day. If many are set aside at once, the fault is ours (Go deeper).

A bad ticket now costs a few minutes. But so far, everything waits in one line.

## Step 4: Let an edit pass an import {#lanes}

The fill is done, and its borrowed accelerators went back. {{pool_accels}} stay for daily work. At 10:00 Support brings in {{burst_items}}, which is {{burst_wait_min}} of work for them.

At 10:02 Ishaan saves his edit to ticket 812. It waits in line behind the whole import, and it must show within {{freshness_min}}.

> Think first: Three million tickets are in line, and Ishaan has just saved an edit. How does it reach search in time?

{{figure: lanes@one-line}}

Keep two lines. Single edits and deletions go in the fast lane, and imports and other bulk work go in the slow one. A free encoder looks in the fast lane first. That is a **priority lane**: a line of its own for urgent work, which a free worker looks in first.

{{figure: lanes}}

At worst, both encoders have just borrowed an import task when the edit arrives. So it waits {{task_s}} and goes next. A fast task holds whatever edits are waiting, and never waits to fill up.

The source marks the events of an import. If one comes unmarked, a source that suddenly sends far more than people could type goes to the slow lane. The sorting happens as events come off the feed, before anything is read or cut, so the planner takes edits first as well.

| Option | Verdict |
|---|---|
| One line, first come first served | Breaks: the edit waits {{burst_wait_min}} |
| Enough accelerators to finish any import in time | Breaks: {{rush_accels}} would stand by, at {{rush_day_cost}}, and the index alone still needs {{burst_index_min}} to take the import |
| Two lanes, edits first | Our pick |

Are two accelerators enough? A day's edits keep one of them busy for {{edit_busy_pct}} of the day. So edits going first hardly slow an import, and the import is done within the hour.

The cost is that work no longer finishes in the order it came. Ishaan's version 2 is in the index within a minute or so. Version 1, the import's own copy, is still in the slow lane.

## Step 5: Let the index refuse an older version {#newer}

Half an hour later, the slow lane reaches version 1 and writes it over version 2. The wrong stove model is back, and no event is coming to correct it.

> Think first: Version 1 reaches the index after version 2. What should stop it, and where?

{{figure: order@overwritten}}

Stop caring about order. Every record carries the version of the ticket it was made from. The index takes a write only if its version is higher than the one it holds.

This is a **conditional write**: the store takes it only if a check on what it holds passes, both in one step. If we looked up the version first and wrote after, a newer one could land in between.

{{figure: order}}

Place 1 holds version 2. Version 1 arrives, and one is not higher than two, so it's refused. Had version 1 come first, version 2 would have replaced it. Both orders end the same way.

Landing twice changes nothing either. The frozen encoder from step 2 can wake and write, and the index refuses it all. A refusal counts as done, since something as new or newer is already there.

| Option | Verdict |
|---|---|
| Write whatever arrives | Breaks: the last to arrive wins, and that can be the oldest |
| Finish each ticket's changes strictly in order | Works at a cost: an edit waits for the import's copy of the same ticket, which is what the fast lane was for |
| A version on every record, checked by the index | Our pick |

The version is the source's own number, never a clock's time, since clocks drift apart.

The cost is on the index, which checks a version on every write. We had to ask whether it can before choosing this.

Places 1 to 3 are now safe. But version 2 has no places 4 and 5, so it says nothing about those.

## Step 6: Leave a marker where a chunk was {#marker}

Take an ordinary day, with the versions in order. Version 1 lands with five chunks, then version 2 with three. Places 1 to 3 are replaced. Places 4 and 5 still hold the old emails, and a search for Lunete's phone number finds them.

> Think first: Version 2 has three chunks where version 1 had five. What do we write at places 4 and 5?

{{figure: places@left-over}}

We could delete places 4 and 5. Then an encoder that froze with version 1 wakes, and writes all five places again. Places 1 to 3 refuse it. Places 4 and 5 are empty, so there's nothing to compare with, and the phone number is back.

{{figure: places@emptied}}

So write to those places too. For each place version 2 no longer has, write a record with the version and no vector. This is a **tombstone**: a record that says nothing is here, as of a version. Search never returns one, and like any record, it beats a lower version.

{{figure: places}}

Now all five places refuse the late version 1. New chunks go in before tombstones, so the ticket is never missing in between.

A deletion is the same thing at every place. At 15:00, Lunete's request arrives as version 4, and all five places get a tombstone at version 4. That needs no accelerator, so a *writer*, a small program of its own, does it.

A deletion also removes the chunks' saved text, and any copy on the set-aside list. Those hold the phone number too. A task that later finds its text gone has nothing left to do. An edit removes only the saved text that no place uses any more, once no task waits for it. Step 10 needs the rest.

The cost is room, though a tombstone takes little without a vector. We clear them after a week, far longer than any task lives. If something still writes after that, step 9 finds it.

For now, we ask the index which places ticket 812 has. That works when version 1 has landed. In the import, version 2 is planned before it has. What would the index say then?

## Step 7: Write down what the index should hold {#ledger}

Back to 10:02. Version 1 is planned, but it waits in the slow lane, so the index has no record of ticket 812. Asked which places to mark, it says none, so version 2 writes places 1 to 3 and nothing else. Half an hour later version 1 lands. Places 1 to 3 refuse it, but 4 and 5 are empty and take it. The emails are found again.

> Think first: Version 2 is planned before version 1 has reached the index. How does it know about places 4 and 5?

Keep a **ledger**, our own record of what the index should hold, and what it has confirmed. It sits in the same database as the tasks.

It has a row for each ticket, with its newest version. It also has a row for each place ever planned: its version, a fingerprint of its text, and whether the index has confirmed it. A fingerprint is a short code worked out from the text, the same only for the same text.

{{figure: rows@second}}

At 10:00, version 1 adds a row for each of its five places, none confirmed. At 10:02, version 2 finds those rows and has three chunks. So it plans vectors for 1 to 3 and tombstones for 4 and 5, though nothing has landed yet.

The planner does each change in one transaction, a group of writes that all happen or none do:

1. Raise the ticket's version, if the new one is higher. If it isn't, plan nothing.
2. Compare the new chunks with the rows, place by place.
3. Update the rows, and add the task.

Now let an encoder write the three vectors and die.

{{figure: rows}}

Rows 4 and 5 are still open, so the task is too, and the next encoder finishes it. Now all five places hold version 2. When version 1 lands half an hour later, all five refuse it.

What if the planner dies just after it reads an event? The same database keeps our position in each feed. One transaction saves the event in its lane and moves the position past it, and the planner's own transaction ticks the event off. So a new planner carries on from what was saved. An event read twice plans nothing, since its version isn't higher.

The rows save work as well. If a chunk's text is unchanged and its row is confirmed, it needs no encoder. And a deleted ticket keeps its version here for good, even after its tombstones are cleared. So an old event, read again, can't bring it back.

| Option | Verdict |
|---|---|
| Ask the index which places the ticket has | Breaks: it knows what has landed, not what is on its way |
| Always mark every place up to the longest item possible | Works at a cost: a document can have hundreds of chunks, so a one-line edit writes hundreds of records |
| Our own rows, changed in one transaction | Our pick |

The cost is a row for every chunk, {{ledger_bytes}} for one index, and one more thing to keep running. While the ledger is down, no change gets in. Search still answers, from an index that grows older.

The planner now skips any chunk whose text is the same. At 11:00, ticket 812 changes, and its text does not.

## Step 8: Send who may open it along with the vector {#access}

Someone was burned by Lunete's stove, so ticket 812 moves to the Safety queue, which only a few people may open. The text is the same, so the planner finds nothing to do. Maud, in Sales, still finds the ticket.

> Think first: A ticket moves to a closed queue and not one word changes. What must happen in the index?

{{figure: groups@before}}

Store on each record the groups that may open its item. The index then returns only records that Maud's groups may open. This is a **metadata filter**: a rule on a record's labels, applied inside the index while it searches.

A change to those groups is a change like any other. Version 3 finds three confirmed rows with the same text. So the writer sets the new groups on those three records, under the same version check, and leaves the vectors alone.

{{figure: groups}}

Maud searches again, and 812 is gone for her. Ishaan, in the Safety group, still finds it.

The ticket's row in the ledger keeps its groups too. That's how the planner tells a move from a change search never uses, such as a new agent. That one only raises the version in the ticket's row.

There's one trap. If a chunk's vector isn't confirmed yet, version 3 must plan that vector again. Otherwise the late one carries version 2, and is refused as older.

If Maud changes team, nothing in the index changes. Her own groups are looked up at each search.

| Option | Verdict |
|---|---|
| Let search drop closed items from its results | Breaks: the ten nearest may all be closed, so Maud sees an empty page |
| Ask the source about each result before showing it | Works at a cost: always current, but every search waits on three sources; a good second check for the most private queues |
| Groups on every record, and the filter inside the index | Our pick |

To show that the filter holds, we hide a test ticket with a secret sentence in each closed queue. A program with no access searches for those sentences all day, and one hit raises an alarm.

The cost: most changes, {{same_text_day}}, leave the text alone. Those that touch the groups now write to the index, which is still far below what it can take. And until that write lands, within {{freshness_min}}, the old groups count.

Every change we hear of is now handled. What about the ones we never hear of?

## Step 9: Compare counts with the sources {#count}

At night, the ticket system clears its oldest tickets and sends no event. No task failed, and both lanes are empty. The index still holds those tickets, and nothing we've built will ever notice.

> Think first: Nothing failed and nothing is waiting. How would you show that nothing is missing?

Compare what should be there with what is, and repair the difference. This is **reconciliation**. We compare three lists: the sources', the ledger's and the index's.

Comparing {{items}} one by one is slow, so spread them over {{buckets}} first. A bucket is a group of items. A hash, a function that turns an id into a number, picks the bucket, so an item always falls in the same one. For each bucket keep two numbers: a count, and a sum of fingerprints of each id and version. A count alone isn't enough, since an item at an old version still counts as one.

{{figure: buckets@side-by-side}}

Once a day, each source lists its items, and we compare each id and version with the ticket rows. Every few hours, we compare the place rows with the index's records. That finds a record the index lost in a disk fault, though the ledger calls it confirmed.

The second one can't use the ticket's version. When a ticket gets a new agent, it goes to version 6 and its records rightly stay at 5. So each place's row keeps the version last written to it, and that is what we compare.

Both leave out tombstones and deleted items, which the ledger remembers for good and the sources no longer list. So a deleted ticket that is still live in the index stands out as one too many.

Things change while we count, though: {{hour_changes}} arrive in an hour, enough to make nearly every bucket differ. So we fix a time first. On both sides, we leave out every item that changed after it, and every item with an open row. The next count takes them. A row open for more than an hour raises an alarm of its own. An item set aside in step 3 is marked so in its row, and reported in a count of its own.

{{figure: buckets}}

Bucket 7 has one item fewer at the source than in the ledger. So we open that bucket, about {{bucket_items}}, and find ticket 97. We ask the source itself, since the ticket may have changed a moment ago. It says the ticket is gone.

Ticket 97 needs tombstones, but at which version? The index holds version 5, and an equal version is refused. So a repair adds a number of its own behind the source's version, and the check compares both. Version 5, repair 1, beats version 5, and the source's version 6 would beat them both.

Every repair works that way, for a lost record too. It clears the item's confirmed marks and writes it again under a new repair number.

A few differences are normal: changes we haven't heard of yet. We raise an alarm when more than {{gap_items}} are still missing or old after a second look, or when a single deleted ticket is still found.

The cost: a listing loads the sources, so it runs once a day, and a silent loss can last that long. A bad listing could make us delete good items, so repairs stop and ask a person when there are too many. And a count can't see a wrong vector under a right version, so each day we encode a small sample again and compare.

We can now say the index is complete, with a number. All of it was made by one model, and a better one is coming.

## Step 10: Fill a second index for the new model {#beside}

Vectors from two models can't be compared, even when they are the same length. Writing the new ones over the old takes {{build_h}} at best. All that time, every search meets some of the wrong kind, and nothing reports an error.

> Think first: A new model is ready, and searches never stop. Where do its vectors go?

{{figure: two-models@mixed}}

Leave the live index alone, and fill a new one beside it. The new index gets ledger rows of its own, since the same ticket may be confirmed in one and not yet in the other.

The order matters:

1. Send every change to both indexes, each encoded by its own model.
2. Then **backfill**: fill the new index with everything that already exists, while new changes go on arriving. Read the saved text of everything in the ledger, encode it with the new model, and write it at the version it has.

{{figure: two-models}}

Done the other way round, about {{build_changes}} would arrive during the fill, deletions among them. The new index would never hear of those.

Say Ishaan edits a ticket halfway through. His edit lands in both indexes, and the backfill's older copy is refused, as always. A deletion is noted in both sets of rows, so the backfill can't bring that ticket back.

The new model is larger and about four times slower. So it takes {{new_fill_accels}} to keep pace with the index, borrowed for that hour or so. The encoding costs {{new_fill_cost}} in all. The backfill goes in the slow lane, so edits still pass it.

Daily work gets slower too. On {{pool_accels}}, an import would now take nearly three hours. So we keep {{new_pool_accels}} for the new model, at {{new_pool_day_cost}}, and an import takes {{new_import_min}}.

The cost is two indexes side by side, and every change written twice.

The new index is full, and the count from step 9 agrees. Maud's searches still go to the old one.

## Step 11: Switch the index and the model in one write {#switch}

Search has two settings: which index to ask, and which model reads the query. Change them one after the other, and for a while Maud's words are read by one model and compared with the other's vectors.

> Think first: The new index is ready. How do we move every search to it, and back if we must?

{{figure: pair@apart}}

Put both names in one record, and have search read it whole for each query: this index, with this model. The record is an **alias**, here called "live": a name that search looks up, and that can be pointed somewhere else in one write.

{{figure: pair}}

The switch is one write to that record. So every query sees the old pair or the new pair, never a mix. Before it, three things must hold:

- The count agrees between the new index and its ledger rows.
- The new model does no worse on a fixed set of searches that people have judged, for each source too.
- The service that reads queries already runs the new model.

After the switch, keep sending every change to the old index for {{keep_days}}. Its encoders stay for that, and so does the old model that reads queries. Going back is then the same write. Say ticket searches look worse on the second day. The search team writes the old pair back. And no deleted ticket returns, because the old index has heard every change.

If we froze the old index instead, going back would bring back old text and deleted tickets.

{{figure: swap-cost}}

The second index, from the fill to the end of that wait, costs {{two_index_cost}}. That's several times the encoding, and almost all of it is the wait. The old encoders add {{pool_day_cost}}. So the length of the wait is what to argue about.

This assumes the new vectors are as long as the old. Longer ones need more memory, and more machines. That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, a single edit on a normal day.

{{figure: flow-edit}}

And a change of model.

{{figure: flow-model}}

## In the interview {#interview}

Get to the update quickly. Most candidates spend their time on batching and accelerators, which are the cheap and easy part here. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what there is, how changes are heard, how soon, what the index can do |
| 4 | Numbers: one accelerator's speed, a full fill, the index's pace |
| 10 | Steps 1 to 4: chunks, tasks on loan, halving, two lanes |
| 12 | Steps 5 to 8: versions, tombstones, the ledger, groups |
| 6 | Step 9: showing that nothing is missing |
| 7 | Steps 10 and 11: a second index, one switch |

Ask early whether the index can check a version as it writes. Half of the design stands on it.

Expect pushes on a slow worker that comes back, a ticket that got shorter, a crash between two writes, and a deletion during a model change.

What each level should show:

{{levels}}

## Recap {#recap}

We built a pipeline that works on a good day, then broke it one fault at a time.

1. A ticket too long for the encoder: cut it into chunks, a vector each.
2. A worker that dies: small tasks, each on a lease.
3. A task that always fails: halve it until the bad item stands alone.
4. An edit behind an import: a fast lane, looked in first.
5. An old version that lands last: the index refuses it.
6. A ticket that got shorter: tombstones at the places it no longer has.
7. A version still on its way: a ledger of every place ever planned.
8. A change with no new text: groups on every record, and a filter in the index.
9. A change nobody announced: three lists compared, bucket by bucket.
10. A new model: a second index, sent every change before the backfill.
11. Two settings that must agree: one alias, one write, and a way back.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Fill a pass by tokens, not by chunks {#padding}

An encoder reads many chunks in one pass. The chunks must have the same length, so short ones are padded with empty tokens up to the longest. If every pass held one chunk of the longest kind, only {{padded_share}} of the work would be real text.

{{figure: padded}}

So sort a task's chunks by length before cutting it into passes, and end each pass at a fixed number of tokens rather than chunks. Then every pass takes about the same time and memory.

### When the encoder itself is at fault {#bad-release}

A new release of the encoder's program crashes on a character found in two tickets of every hundred. Now every full task fails, and halving would set aside thousands of good tickets.

So watch the share set aside. Past one in a thousand, stop lending tasks and page someone. Go back to the last release, then plan the set-aside items again, as repairs.

One more case: an edit that is set aside. Its old version is still in the index, and may hold what the edit took out. So mark its places with tombstones. A missing ticket is better than Lunete's phone number.

### How late is the index right now? {#freshness}

For each source, measure from the moment it saved a change to the moment the index said yes. Take an unlucky edit. It waits up to {{poll_s}} for the feed to be read, then for one task ahead of it. Then its encoder dies, and {{lease_s}} pass before anyone notices.

{{figure: lateness}}

Even so it lands after about {{late_s}}. With the slower new model that becomes {{new_late_s}}, still well inside {{freshness_min}}.

A source that has stopped sending looks healthy, because nothing is late. So keep a test item in each source, edit it every minute, and search for it. Test the count from step 9 too: remove a test record on purpose, and check that it's found.

### A source whose versions can't be trusted {#source-versions}

Some sources have only a "last changed" time. Times tie and drift, so use the position in the feed instead, a counter that only grows.

A source restored from a backup uses its old numbers again, and its new edits look old. So put a restart number in front of the version, and raise it by hand after a restore. The check compares the restart number first, then the version, then the repair number.

And a source may answer from a copy that lags behind. The event says version 6, and the text we fetch is version 5. So the fetch returns the version with the text. If it's older than the event's, wait a moment and ask again.

### One new paragraph moves every chunk {#moved-chunks}

Someone adds a notice at the top of a long manual. Every later chunk moves one place, so every place holds new text, and the whole manual is encoded again.

{{figure: shifted}}

Cut at boundaries found in the text itself, such as headings, and name each chunk by a fingerprint of its content. Then only the touched chunks change.

It costs something. Names no longer count up, so only the ledger knows which ones an item has.

Encoding new text costs only {{day_text_cost}}, so names by place will do until edits to long documents get common.

### The index loses a day {#lost-day}

A disk fails, and the index team restores part of the index from yesterday's backup. Edits are a day old, and deleted tickets are back. The ledger calls it all confirmed.

The next count shows it, and there are far too many differences to repair without asking. Once a person agrees, plan everything confirmed since the backup again, as repairs, tombstones first.

Until the tombstones are in, take the restored part out of search if it holds deleted tickets.

### Is the new model really better? {#better}

People have judged {{eval_queries}}: for each, which items are right. Neither model was trained on them. The score is the share of searches that find a right item near the top.

Even between two equal models there's a gap, by chance. Nine times in ten it's under {{eval_noise}}. For one source, with a third of the searches, that's {{eval_noise_source}}.

{{figure: per-source}}

Here the new model is better overall and worse on tickets, by more than chance explains. So we don't switch.

An alias for each source would let products and documents move first. That works while people search one source at a time. A search across all three would need both models, and a way to merge their results.

### What it costs, and what fills up first {#cost}

Encoding a million items costs {{cost_per_m}}. The index costs {{index_day_cost}}, whether anyone searches or not.

{{figure: costs}}

Our two accelerators cost {{pool_day_cost}} and are idle most of the time. That idle time is the price of finishing an import within the hour. After the new model it's {{new_pool_day_cost}}, more than the index.

So what would we cut first? The wait after a switch. Then those idle accelerators: if Support warns us of an import, we can borrow most of them for the hour. Then the index itself. Shorter vectors, or fewer bits for each number, take less memory and fewer machines. The judged searches say what that costs in quality.

All of this assumes an encoder reaches {{mfu}} of the accelerator's listed speed. Measure it. At 25% every encoding cost and every count of accelerators grows by about 1.4, so the import wants a third one. No decision changes.

What fills up first is the index's memory, with room for {{spare_items}} more. This import alone takes {{burst_items}}. After that come the ledger's database, which every change goes through, and the sources, which must list everything once a day. Watch free memory, the time a transaction takes, and how long a listing runs.
