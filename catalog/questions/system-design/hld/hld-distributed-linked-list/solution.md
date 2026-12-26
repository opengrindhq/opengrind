## The question {#question}

Endless is one shared playlist, open to everyone. It holds billions of songs in one order. People add songs anywhere in it, remove them, and walk down it, hearing one song after another. Design the list behind it.

{{figure: question}}

Keep one problem in mind. Maya and Ravi both add a song right after Cedar, at the same moment. Both songs must stay, and everyone must see them in the same order. The simplest design loses one of them.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does an add look like? | Someone picks a song they can see and adds theirs right after it. Or they add to the very end. |
| Two people add after the same song at once. Who comes first? | Either is fine. But both songs stay, and everyone sees the same order from then on. |
| What should a walk see if the list changes under it? | Every song that was there the whole time, once, and in order. Songs added behind the walker can be missed. |
| People also jump to a position. Must that be exact while others are adding? | It may be about a second behind the latest edits. The order itself may never be wrong. |
| What may a lost machine cost? | No saved edit. A walk may pause for a few seconds, but it never starts again from the top. |
| One huge list, or many small ones? | One huge one. Assume it doesn't fit on one machine. |

So the list must do three things: add or remove a song, walk in order from any song, and jump to a position, such as the five-billionth song. An edit means an add or a remove.

We're not building a one-step move. For now, moving a song is a remove and an add. We also leave out editing offline, and playing the audio: we store the list, not the sound.

## The numbers that matter {#numbers}

Three sizes decide the design. All of them are assumptions to agree on with the interviewer.

- The list is {{list_bytes}}: {{list_items}}, at about {{song_bytes}} each. That's more than one machine should hold, so the list must be divided.
- At the busiest, {{edit_rate}} arrive. That's too many for all of them to change one shared number, which matters once we count songs.
- On a busy night, {{end_adds}} go to the end of the list. They all land on one spot, so dividing the list can't spread them.

{{all-numbers}}

## Step 1: Link each song to the next {#links}

People add songs anywhere, remove them, and walk through them in order. Start with the simplest design that does that.

> Think first: What's the simplest way to store songs so that one can be added in the middle without touching all the others?

Numbering the rows 1, 2, 3 is the obvious start. But then one add near the top renumbers every row after it, and here that's billions of rows.

So keep one table, with one row a song. One machine will do until step 3. Each row stores the id of the song that comes next. That id is a **pointer**: it says which row to read next.

The app talks to a list server, our program that reads and writes the table.

{{figure: same-spot@links}}

{{fig:same-spot}} adds Maple after Cedar. Maple's row points at Dune, then Cedar's row points at Maple. No other song changes, even in a long list.

To remove a song, point the one before it past it. To walk, start anywhere and follow the pointers.

This is the linked list in the question's name, and it's right for one person. It costs two writes an add, and a walk needs a separate lookup for every song.

But look at how an add works. It reads its neighbour's pointer, and then changes it. What if two people do that at once?

## Step 2: Give each song a place of its own {#own-place}

Maya and Ravi both read "Cedar points at Dune". Ravi points Cedar at Reed. A moment later, Maya points Cedar at Maple, and a song is lost.

{{figure: same-spot@lost}}

In {{fig:same-spot}}, Reed is still in the table, but nothing points at it. It has vanished from the list, and Ravi was told it was saved.

> Think first: Maya and Ravi each change Cedar's pointer, and one song vanishes. How could an add avoid changing any row but its own?

A lock on Cedar's row would save Reed: Maya waits until Ravi is done, then reads the new pointer. So on one machine, a lock is a fair fix.

But pointers have two more costs. A walk still looks songs up one at a time. And once the songs live on different machines, one add has to change two machines together.

So stop storing pointers. Give each song a **sort key**, its own place in the order, and leave gaps between the keys.

Amber is 10, Birch 20, Cedar 30, Dune 40, Elm 50 and Fir 60. A song between Cedar and Dune gets 35. This is **fractional indexing**: a new key goes between two others, as the fraction 30.5 lies between 30 and 31.

{{figure: same-spot@own-place}}

Now an add writes one new row and changes no other. So one add can't undo another. The next song is simply the next key. One read of the table, in key order, gives a hundred songs.

Between two different keys there's always room. Real keys are strings of bytes that can grow longer, the way 30.5 fits between 30 and 31. The pictures use small whole numbers. Keys do get longer when many adds land on one spot, and Go deeper shows how to keep them short.

Ravi's add sees 30 and 40, and picks 35. Maya's sees the same two, and also picks 35.

Both are saved, because each row also has an **entry id**, which the app makes when someone taps "add". Two rows with the same key are still two rows. A song's id wouldn't do, since the same song can be in the list twice.

Neither song is lost. But both are at 35, so which comes first? Hold on to that. Step 4 settles it, once we know who hands out the keys.

## Step 3: Divide the list into chunks {#chunks}

One table on one machine can't hold this list. A machine could be built with bigger disks. But we fill each to at most {{machine_bytes}}, so that when one dies, its data is copied again quickly. The list is {{list_bytes}}.

{{figure: list-size}}

> Think first: The list is {{list_bytes}}, and we fill a machine to {{machine_bytes}}. Which songs should go on the same machine?

Songs that are next to each other. A walk reads neighbours, so neighbours should be in one place.

Cut the list into **chunks** of neighbouring songs, about {{chunk_bytes}} each, and spread the chunks over many machines. That's small enough to move in a second or two, and big enough to keep the number of chunks low.

Each chunk owns a range of keys. In {{fig:chunk-ranges}}, chunk 1 owns every key below 40, and chunk 2 owns 40 up to 70. Dividing data by stretches of its sorted key is called **range partitioning**.

{{figure: chunk-ranges}}

A small **directory** says which machine holds which range. The list servers keep a copy of it in memory, so most requests never ask it.

| Option | Verdict |
|---|---|
| Spread songs by a hash, a random-looking number made from their id | Breaks: neighbours scatter, so every step of a walk asks all the machines for the next key |
| Chunks that point at the next chunk | Works at a cost: cutting a chunk also changes the one before it, and the ranges already say what comes next |
| One long range on each machine | Works at a cost: a full or busy machine can only hand over a huge piece |
| Many small ranges, placed by a directory | Our pick |

The next chunk is the one whose range starts where this one ends. So an add always touches one chunk. Even after Cedar, the last song of chunk 1 for now, any key below 40 belongs to chunk 1.

The cost is that every request must first find its chunk. The directory lists about {{chunks}}, small enough to keep in memory. A list server asks for it again only when its copy turns out to be old.

Several list servers now take adds. Two of them can still look at Cedar at 30 and Dune at 40, and both choose 35.

## Step 4: Settle two adds at the same spot {#one-at-a-time}

Reed and Maple both have key 35. Their order is a tie, and it's worse than a tie: nothing can be added between them, since no key fits between two equal keys.

> Think first: Two servers both chose 35. Who should choose the keys, so that two adds after Cedar always end up in one clear order?

One machine should. Give each chunk a **leader**, the only one that may change it. A list server no longer picks a key. It sends "add Maple after Cedar, 30" to the leader of the chunk that owns 30.

The leader takes edits one at a time, picks each key itself, and numbers the chunk's edits: 1, 2, 3 and so on. An edit's number is the chunk's **version** after it. Whichever add it takes first is already in the list when it takes the second.

{{figure: same-spot@one-at-a-time}}

Say Ravi's add arrives first: the leader sees 30, and then the end of its range, 40. It gives Reed 35, as version 7. Then it takes Maya's. After 30 now comes 35, so Maple gets 32, as version 8.

Everyone reads Cedar, Maple, Reed, Dune. Had Maya's come first, the order would be Cedar, Reed, Maple. Either is right, and there is only ever one. Clocks play no part.

An interviewer may offer other ways to break the tie.

| Option | Verdict |
|---|---|
| Break the tie by whose clock is earlier | Breaks: the tie has an order, but no key fits between two equal ones |
| Put the entry's id at the end of its key | Works at a cost: no tie and no leader, but ids decide the order, not who came first |
| Refuse an add if its chunk has changed since | Works at a cost: an edit far from Cedar, in the same chunk, refuses Maya's add too |
| One leader takes the edits in turn | Our pick |

Ids in the keys are a fair answer, and some systems do it.

But soon we'll keep copies of each chunk, and cut a chunk in two while it's in use. Every copy must make the same edits in the same order, or the copies would differ. So one machine must write that order down anyway. That's what the leader buys.

Removes go the same way, by key and entry id. And if Cedar was removed a moment ago, "after 30" is still a clear place.

The cost is that all edits of a chunk pass through one machine. And that machine holds the only copy of its chunks.

## Step 5: Keep edits when a machine dies {#copies}

Maya's app says Maple is saved. A second later, the machine with chunk 1 dies. Maple is gone, with every other song there.

> Think first: Maya was told Maple is saved, then the leader's machine died. When is it safe to tell her?

Once the edit is on more than one machine. Keep each chunk on three: the leader and two followers. The leader writes each edit to a **log**, an ordered list of changes, and sends it to both. When two of the three have it on disk, the edit is saved, and Maya gets her answer.

{{figure: save-and-vote}}

In {{fig:save-and-vote}}, the message to the second follower is lost, and Maple is saved without it.

Then the leader dies. The two followers hear nothing from it, and vote for a new one. It takes two of the three votes to win.

A follower gives its vote only to one whose log has everything its own has. So the one without Maple can't win.

Two of three is a **quorum**: any two of them share a machine with the two that saved an edit. So no vote can miss a saved edit.

| Option | Verdict |
|---|---|
| Answer first, copy a moment later | Works at a cost: faster, but a crash loses the last edits, after people were told they were saved |
| Wait for all three copies | Works at a cost: one slow or dead machine stops every edit to its chunks |
| Wait for two of three | Our pick |

What if the old leader was only paused? Each new leader gets a higher number, and followers refuse writes from a lower one. So the old one can't add to the order any more.

And what if Maya's answer is lost? Her app sends the add again with the same entry id, and the leader sees it already has that entry.

The cost is three times the disk: {{stored_bytes}} on {{machines}}. An edit also waits for a round trip to another machine. If two of a chunk's three machines die together, that chunk takes no edits or walks until one is back. The rest of the list carries on.

A new leader is found and ready within {{failover_s}}. But Wen was halfway through chunk 1. How does she carry on?

## Step 6: Keep a walk going {#walk}

Wen has read four songs, up to Maple. The machine she's reading from dies. Meanwhile, someone adds Lark after Amber, at 15. Her app asks the new leader for the fifth song, and she hears Maple again.

> Think first: Wen has read up to Maple when the machine dies, and a song is added near the top. What should her app ask the new leader for?

Not the fifth song. Lark moved every later song down by one, as {{fig:walk-on}} shows. The app should ask for the songs after 32, Maple's key.

{{figure: walk-on}}

That key is her **cursor**: the key of the last song she read, kept by her app. After 32 comes Reed, with or without Lark.

| Option | Verdict |
|---|---|
| Ask for page 2, page 3 and so on | Breaks: an add or remove behind her shifts every page, so she repeats or skips songs |
| The server remembers each walker's place | Works at a cost: one place to save for every walker, at every page, or it dies with the machine |
| The app keeps the key of the last song | Our pick |

No machine holds anything about her walk. So when a leader dies, the list server asks the new leader the same question. Her app reads about a hundred songs at a time, and each answer carries the keys.

When a chunk has no more songs, it answers with where its range ends, 40. The walk goes on in the chunk that starts there. The cursor even works if Maple is removed, because 32 is still a place.

Is that enough for what we promised? A song keeps its key, except in a rare rewrite that Go deeper covers, and the walk only moves to higher ones. So a song that stays in the list for the whole walk is read once, in order. A song that's removed and added again elsewhere counts as a new one.

Wen reads from the current leader, so its answers have every saved edit. How it knows it's still the leader is in Go deeper.

The cost is that a walk isn't one frozen moment. Lark was added behind her, so she misses it. And during a change of leader, her next page waits up to {{failover_s}}.

She can go on from any song she knows. But she can't yet jump to a position.

## Step 7: Jump to a position {#positions}

Wen types "go to song 12". Keys say which song comes before which, but not how many come before.

> Think first: Keys give the order, not the count. What could we store to find song 12 without reading the first eleven?

Reading from the top and counting won't do. On a real list, the middle song is {{jump_read_hours}} of reading away. And storing each song's position beside its key brings back step 1's problem: one add near the top changes them all.

So count songs. Keep the number in each chunk, then a total for each group of about a hundred chunks, and so on, up to one total for the whole list.

This is an **order-statistic tree**: each part knows how many songs are below it. We'll call it the count tree.

{{figure: count-tree@positions}}

{{fig:count-tree}} has four chunks, holding 6, 3, 4 and 5 songs. To find song 12:

1. The first group holds 9, too few. Skip it. We need the third song after it.
2. Chunk 3 is next, and holds 4. So the song is in there.
3. Ask chunk 3's leader for its third song. After Ginger and Holly comes Iris, key 90.

From there, Wen walks with her cursor.

A real chunk holds about {{chunk_songs}}, too many to count through at every jump. So its leader also keeps counts in memory, one for every {{block_songs}} in the chunk. It adds up at most {{block_counts}}, then reads one short stretch. An edit changes just one of these counts, on the leader itself, and followers keep them too.

Do we need the groups? A plain list of chunk counts would also work, and there'd be no totals to keep right.

| Option | Verdict |
|---|---|
| Add up the chunks' counts, one by one | Works at a cost: fine for a few jumps, but the work grows with the list |
| A tree of counts | Our pick: a longer list hardly changes the work |

The jumps decide it. Each time someone drags the scroll bar, that's a jump, and at the busiest there are {{jump_rate}}. Without groups, each one may add up all {{chunks}}: up to {{flat_adds}} in all. With groups, it's {{tree_adds}} at most, for the same jumps.

The count tree is a small service that keeps its totals in memory, with a spare machine ready. If it's down, jumps wait, and edits and walks carry on. A new one fills itself by asking the leaders for their counts.

The cost is more to keep right. Every edit changes a chunk's count, and every total above it. The top total counts the whole list, so every edit, anywhere, wants to change that one number.

## Step 8: Keep the counts without slowing edits {#late-counts}

Suppose each edit changed the top total in the same step as its chunk. Nobody else could change the total until the chunk was saved, and then the total. Every edit in the list would queue for that one number.

{{figure: one-total}}

> Think first: Every edit changes the top total. We get {{edit_rate}}, and one shared total takes about {{total_rate}}. What gives?

The counts do. The interviewer said a jump may be about a second behind. So let an edit touch only its chunk, and let the counts follow.

Once a second, each machine sends the tree one message. It holds the current count of every chunk it leads that has changed, each with the chunk's version. The tree updates its totals in memory.

Why one message a machine, and not one a chunk? The edits land all over the list, on tens of thousands of chunks each second. One message a chunk would be nearly as many as one an edit. This way, {{machines}} send one message a second each.

Messages get lost and repeated, so each count is the whole count, not "plus one". A repeated one does no harm, and the tree ignores an older version. A leader sends a count again until the tree confirms that version.

A leader may also save an edit, and die before its count is sent. So a new leader sends the count of every chunk it takes over, changed or not. That way a lost message, or a lost leader, makes a count late, never wrong for good.

| Option | Verdict |
|---|---|
| Change the chunk and every total together | Breaks: exact, but every edit waits for the same number. Grouping edits is hard when each holds two machines, and nobody asked for exact |
| Ask every chunk for its count at each jump | Works at a cost: fresh, but one jump asks {{chunks}} |
| Send changed counts once a second | Our pick |

Counts like these have **eventual consistency**: they lag behind the truth, and catch up once edits stop.

Is a late count safe? Someone adds Moss after Elm, in chunk 2, which now holds 4 songs. For up to a second, the tree still says 3.

{{figure: count-tree@late-counts}}

In {{fig:count-tree}}, Wen jumps to song 12 and gets Iris, which is now song 13. She removes the song she sees. The remove names Iris's key and entry id, not "song 12". So the right song goes.

That's the rule to say out loud: positions are for finding, keys are for editing. No add or remove ever names a position. So a late count can show Wen a neighbouring song, but can't put a song in the wrong place.

The cost is that jumps are a little off during edits. One misses by about as many songs as were added or removed before that spot in the last second or so.

Meanwhile, chunks keep growing as people add. Nothing divides one that's full.

## Step 9: Divide a full chunk while it is in use {#divide-live}

Chunk 1 now holds six songs, the most our small chunks may. A real one is cut at {{split_bytes}}. People are still adding to it, and Wen's cursor points into it. We can't stop either to cut it in two.

> Think first: Chunk 1 is full, and people are still adding to it and walking through it. How do we cut it in two without losing an add?

Copying half to a new chunk, then deleting it here, loses any add that lands in between.

So make the cut one edit like any other. The leader writes a single line in the chunk's log: from here on, chunk 1 ends at 30, and a new chunk 5 owns 30 up to 40.

{{figure: live-cut@cut}}

The three machines reach that line in the same order, so each cuts at the same moment in the chunk's history. No songs are sent anywhere: all three already hold them. Every key belongs to exactly one chunk, before and after. The change is **atomic**: it happens whole, or not at all.

| Option | Verdict |
|---|---|
| Stop edits to the chunk while half is copied | Works at a cost: correct, but everyone at that spot waits for {{chunk_bytes}} to move |
| One line in the log | Our pick |

The directory learns of the cut a moment later. The leader tells the **chunk manager**, a small new service that watches the chunks and keeps the directory right. Each machine also repeats its chunks' ranges every second. So a lost message only leaves the directory old for a moment longer.

Until then, list servers have an old directory. That's safe, because a leader checks each request against its own range.

{{figure: live-cut@ask}}

In {{fig:live-cut}}, Wen asks for the songs after 32. Her list server still thinks chunk 1 has them. Chunk 1 refuses, and says chunk 5 took the rest. The list server corrects its copy and asks chunk 5, which gives her Reed.

The count tree learns of the cut in the leader's next message. It swaps one count of 6 for two of 3, in one update, so no jump sees songs missing or counted twice.

The cost is that both halves start on the same three machines. The cut alone gives nobody more room, until the chunk manager moves one half. Go deeper shows how.

Cutting spreads edits that land in different places. What if they all land in the same place?

## Step 10: Take thousands of adds at the end {#busy-end}

At New Year, everyone adds to the end of the list. All {{end_adds}} land in the last chunk. Its leader saves one add at a time. A save on two machines takes about {{save_ms}}, so that's {{round_rate}} at best.

> Think first: Everyone adds at the end, {{end_adds}}, and the leader can finish {{round_rate}}. Would cutting the last chunk in two help?

No. Only one half has the end in it, and every add still goes there. Several end chunks, with each add sent to any of them, wouldn't help either. A song could land before one that was already saved, and there would be no single order.

So save many adds in one go. While one save is on its way to the followers, the leader lines up the adds that arrive. The next save carries them all, as one write to the log. That's **group commit**.

{{figure: save-groups}}

On the busy night, a group is about {{group_size}}, as {{fig:save-groups}} shows. The busier it gets, the bigger the groups. Each add still gets its own key, in the order it reached the leader, and its own answer once its group is saved.

| Option | Verdict |
|---|---|
| Start the next save before the last one finishes | Works at a cost: faster, but still a message and a disk write for every add |
| Save all the waiting adds together | Our pick |

The cost is a short wait: an add may sit through the save before it, a few thousandths of a second.

The last chunk also fills in about {{fill_s}}. A cut in the middle would leave a half that nobody fills any more. So it's cut at its very end: the full part stays as it is, and an empty chunk takes the new adds.

All these chunks would pile up on the same three machines. So every few minutes, right after a cut, the chunk manager moves the end chunk to other machines, while it's nearly empty.

One spot still has a ceiling: what one leader can write and send. Past that, one exact order at that spot would have to go. Say so in an interview.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one add, on the list as it stands after the cut.

{{figure: flow-add}}

The second is a jump, then a walk.

{{figure: flow-walk}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two adds at one spot, a walk through a failure, and finding a position. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what an add names, what a walk may miss, how fresh a position is |
| 8 | Steps 1 and 2: pointers, the lost song, a key for each song |
| 12 | Steps 3 to 5: chunks, one leader each, two of three copies |
| 12 | Steps 6 to 8: the cursor, the count tree, late counts |
| 8 | Steps 9 and 10: cutting a chunk, and the busy end |

The question's name suggests a design: songs that point at each other across machines. Say why you leave it. A lock would save the lost song, so give the two costs it doesn't fix.

Expect a push on one of these. Each is answered under Go deeper.

- How long can a key get?
- The same add arrives twice. What happens?
- A leader pauses, and comes back. Can it give Wen an old answer?
- A whole machine dies. What happens next?
- Could a walk see one frozen moment of the list?

What each level should show:

{{levels}}

## Recap {#recap}

Each problem brought one fix.

1. A lost song: a key for each song, in place of a pointer.
2. Too big for one machine: chunks of neighbouring songs, found by a directory.
3. Two songs with one key: one leader a chunk hands out the keys.
4. A machine that dies: two of three copies before "saved".
5. A walk cut off: the app keeps the last key it read.
6. A jump to a position: a tree of counts, about a second behind.
7. A full chunk: one line in its log cuts it.
8. Everyone at the end: many adds in one save.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### How long can a key get? {#key-length}

It depends on how the leader picks. If each add halves the gap, every add at one spot costs one more bit. After {{spot_adds}} in the same place, the key is {{halving_bytes}} long.

People often add in runs: one song after another, each after the last. So pick a key a small step from whichever neighbour is newer, and leave the rest of the gap free. Then a run of {{spot_adds}} needs only about {{step_bytes}} more.

{{figure: key-growth}}

No way of picking wins every time. If each add goes between the last two, the gap keeps closing from both sides, and a key grows by about a bit an add. So set a limit, {{key_limit_bytes}}, which takes {{limit_adds}} at one spot to reach.

Near the limit, the leader rewrites the chunk's keys, short and evenly spaced, in the same order. It's one line in the log, like a cut.

Wen's cursor may still hold an old key, and a new key can look just like an old one. So each rewrite of a chunk gets a number, and every key the app holds travels with the number it was read under.

For a week, the leader keeps a note of the old keys in order, each with its new one. A cursor, an add or a remove with an old key is looked up there first. If that song had already gone, the leader takes the nearest old key before it. So with Maple gone, "after 32" becomes "after Cedar", at Cedar's new key.

If the chunk is cut later, both halves keep the note, and either can send Wen on to the other. After that week, an old key is refused. The app then jumps to its last position, which may be well off by now.

### The same add, sent twice {#same-add-twice}

Maya's answer is lost on its way back, so her app sends the add again. Without care, Maple is in the list twice.

The app makes the entry id once, before the first try, and every retry carries it. The leader saves the id, and the place the add named, in the same log line as the song. An id it already has gets the first answer again.

{{figure: add-twice}}

The ids travel with the log, so a new leader has them too, as {{fig:add-twice}} shows. When a chunk is cut, each id goes with the place its add named. Maple's id goes to whichever half owns 30, even if Maple itself is in the other. A retry says "after 30" again, so it reaches that half.

An add to the very end names no key, so its id goes with the end, to the new empty chunk. That list needs a bound. The app retries for {{retry_s}}, and a chunk remembers an id for {{id_keep_s}}. On the busy night that's {{recent_ids}}, or {{recent_id_bytes}} for the end chunk.

If the app gives up, it tells Maya that it can't be sure, and shows her that spot in the list before she tries again.

An add that's safe to send twice is called **idempotent**. A remove already is: it names one entry id, and removing a missing entry changes nothing.

### A paused leader that comes back {#paused-leader}

A leader can freeze for ten seconds, and wake up thinking it still leads. Its writes do no harm: followers refuse its lower number. Its reads could. It might give Wen a page without the newest edits.

So a leader answers reads only while it holds a **lease**: a promise from its followers not to choose anyone else for a while. Each reply from a follower renews it.

{{figure: lease}}

In {{fig:lease}}, the leader counts {{lease_s}} from the moment it sent the message its followers answered. A follower waits {{notice_s}} of silence before it votes.

So the old lease has run out before a new leader can start. The gap between the two covers clocks that run at slightly different speeds. Both sides count elapsed seconds, never the time of day.

### Replacing a machine, and moving chunks {#replace-machine}

The chunk manager hears from every machine each second. When one goes quiet, its chunks get new leaders within {{failover_s}}, each on a follower that was already there. The manager waits a few minutes before it calls the machine dead, since most come back.

That has to work for many chunks at once. A machine holds about {{machine_copies}}, and leads {{machine_leads}}. If every chunk sent its own signs of life, they'd swamp the network. So each machine sends one message to each of the others, for all the chunks they share.

Disks get the same care: all the chunks on a machine write to one log file, so one write saves the edits of many. And when a machine dies, the votes for its chunks are spread over the rest, about {{votes_each}} each. They're sent together, so {{vote_s}} is enough.

Then each of its chunks needs a third copy again. The lost machine's chunks have their other copies spread over all the rest. So many machines copy to many at once, as {{fig:rebuild}} shows, and no single disk does all the work.

{{figure: rebuild}}

On a normal day, a machine holds about {{machine_fill}}. Even one at its {{machine_bytes}} limit is copied again in about {{rebuild_min}}. Each machine takes in at most {{rebuild_mb}} of copies, and sends out as much again, so edits and walks hardly slow down. List servers wait a random moment before they retry, so a new leader isn't hit by all of them at once.

Moving a chunk works the same way. After a cut, the manager adds a copy of one half on a quieter machine, lets it catch up, and then drops an old copy. Two small neighbours, left by removes, are moved to the same three machines and then joined.

The directory itself is on three machines, with two of three to save. If it's down, list servers use the copies they have. The chunk manager has a spare, which learns all it needs from the directory and the machines' messages. While either is away, walks, edits, votes and cuts carry on, and only moves and new copies wait.

### A walk over one frozen moment {#frozen-walk}

An export needs the list as it stood at midnight, not a walk that songs slip into. That's a **snapshot**.

Each chunk keeps old versions of its rows for a few hours, each stamped with a time. The stamps come from one time service, so that edits in different chunks have one order. The export reads every chunk as of midnight. An add stamped later is left out, and a song removed later is still there.

Counting a snapshot also gives an exact position. The cost is disk for the old versions, and an extra wait on every edit for its stamp. We'd add it only when someone needs it.

### Everyone starts at the top {#busy-top}

Thousands of new walkers all read the first chunk. That's one leader again, but for reads.

Reads can be shared, because followers have the same songs. But a follower may be a moment behind, and Wen could skip a song that was already saved. So the follower first asks the leader for its latest saved version, and waits until it has reached it. One question covers every reader who is waiting, so the leader does very little.

List servers can also keep the first page for a second. A page that old can miss a song added just before Wen started, which bends our promise a little. So ask before you do it.

### Other ways {#other-ways}

**Moving a song in one step.** A move touches two chunks when the new place is far away. Both must change together, so one chunk's leader has to coordinate the other's. A walk between the two places may still see the song twice, or miss it.

**A database that divides by key range.** Some databases store sorted keys, and cut, copy and move ranges for you. Use one, and you build only the keys, the cursor and the count tree.

**Many small lists.** Put the list's id at the front of the key. Most lists then sit whole in one chunk.

**Editing offline.** If phones add songs with no connection, no leader can hand out keys. Then the keys need the entry's id at the end, as in step 4, and ids settle the ties.

**Pointers across machines.** Keep the linked list, and lock both neighbours for each add. It works for a small, quiet list, but a walk makes a trip to a machine for each song.

**Walking backwards.** Ask for the songs before a key. Pointers would need a second one in each row.
