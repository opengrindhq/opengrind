## The question {#question}

A messaging company keeps every message ever sent in one huge table. Each message is a row, and no two kinds of message need the same columns. People open one conversation and read its newest messages. Every night, a job called the export reads the whole table.

Design the database that holds it.

{{figure: question}}

Here's one problem to keep in mind. The table had 15 rows. Last night, the export wrote 12 of them and said "done". Nobody had deleted anything, and no read had failed.

{{figure: last-night@export}}

{{fig:last-night}} shows both lists. Three of Maya and Leo's messages are missing. How did the export lose them, and why didn't it notice? Step 11 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What is one row? | One message. Its key, the name it's found by, is the conversation and the message's number. |
| What goes in a row? | It varies: a text, a photo, who has read it, each person's reaction. Most rows have only a few. |
| Which ranges do people read? | Mostly one conversation's newest messages, sometimes a run of many conversations, and the whole table every night. |
| What must a confirmed write survive? | Losing any one server for good, or a whole data centre building for a while. |
| When a server dies, may some conversations wait? | Yes, up to {{allowed_stop_s}}. But never show an old answer as if it were the newest. |
| Must the export show the table at one exact moment? | No. But every row that was there all along must be in it, once. |
| Do changes cover several rows at once? | No. One row at a time is enough. |

So the database saves one row at a time, and reads any range of keys in order. It never loses a confirmed write, never says "done" with rows missing, and grows while people use it.

We're not building joins between tables, or a search for words inside messages. A second region and backups can come later.

## The numbers that matter {#numbers}

These are assumptions. In an interview, agree on them out loud.

The table holds {{row_count}} today. One copy is {{table_bytes}}, many times what one server holds. So the table has to be cut into pieces.

It grows by {{new_rows_day}}. With every row kept three times, that fills another server about every {{days_per_server}}. So adding one is routine work, and can't stop traffic.

An export takes about {{scan_hours}}. In that time pieces will be cut and moved under it, so it has to expect that.

Size breaks one server here, and the rate of writes doesn't. Averaged over a day, with all copies counted, each server takes about {{server_writes}}. Several times that, in the evening, is still ordinary work.

Every assumption and sum is listed here. Some of its words are new, and the steps explain them.

{{all-numbers}}

## Step 1: Keep a conversation's messages side by side {#sorted-rows}

Leo opens his conversation with Maya. He wants its newest messages, in order, and nothing else. 

> Think first: Leo opens one conversation among millions. How should the rows be laid out so that's one short read?

Start with one server and one file, and keep the rows sorted by key. A **row key** is the name of a row, and it's what the rows are sorted by. Ours is the conversation, then the message number, such as `maya-leo/6`.

{{figure: sorted-list}}

{{fig:sorted-list}} shows fifteen messages twice. In the order they arrived, Maya and Leo's messages lie scattered. Sorted by key, they're side by side, so one short read takes them all. For the newest, start at the end of `maya-leo` and walk backwards.

```text
read  from: the end of maya-leo   direction: back   at most: 20 rows
```

The request comes from the chat service, the company's own servers that people's phones talk to. Our database knows nothing about conversations. Whoever chooses the key chooses what lies together.

| Option | Verdict |
|---|---|
| Key by the time of the message alone | Breaks: a conversation is scattered among everyone else's messages, so opening it reads the whole table |
| Find each row by a hash, a number worked out from its key | Breaks: it finds one message quickly, but the next one could be anywhere |
| Key by conversation, then message number | Our pick |

Text sorts letter by letter, so 10 would come before 9. Pad the stored numbers with zeros. We leave them out here.

The cost is that only reads in the key's order are quick. "Everything Maya ever sent" would read the whole table. And so far we've treated all rows as alike.

## Step 2: Store only the columns a row has {#cells}

One message is a text. The next is a photo with a caption, and another has forty reactions. A table with a fixed column for everything would be mostly empty.

> Think first: One message has a text, another a photo and forty reactions. How do we store both without thousands of empty columns?

Don't store rows as units. Store one line for each value. A **cell** is a row key, a column name and a value. Cells are sorted by row key, then by column name, so a row is simply a run of neighbouring cells.

{{figure: row-cells}}

A column that a row lacks takes no space at all. A column name can also carry data. Leo's heart goes in a column called `reaction/leo`, and if Maya reacts at the same moment, hers goes in `reaction/maya`. They're two cells, so neither overwrites the other.

| Option | Verdict |
|---|---|
| A fixed column for everything a message could have | Breaks: there can't be a column for each person's reaction, and every new feature changes the table |
| One document for each message, holding everything | Works at a cost: two people reacting at once both rewrite the same document, and one can be lost |
| One cell for each column a row has | Our pick |

This is what "wide-column" means: a row can have two columns or two thousand, and nobody declares them first.

Each cell repeats its row key and column name, but neighbours are so alike that they compress well. And the database can't check that a message has a text. That's now the chat service's job.

The list can be read. How does a new message get into the middle of it?

## Step 3: Add a row in the middle of the list {#sort-in-memory}

Maya sends "See you at six". Its place is between `maya-leo/5` and `zoe-kim/1`, in the middle of a sorted file. Making room there means rewriting everything after it.

> Think first: A new message belongs in the middle of a huge sorted file. How do we save it without rewriting the file?

Don't touch the file. Keep new cells in memory in a small sorted table, called a **memtable**. When it's full, write it out in order as a new sorted file, and start an empty one. A file never changes once it's written.

{{figure: middle-row}}

Now the list is in several pieces, each of them sorted. A read walks them all at once, and always takes the smallest next key. In {{fig:middle-row}}, that puts Maya's message back in its place.

Two pieces may hold the same cell, for example after Maya edits a message. Every write gets a number, one higher than the last. The cell with the higher number wins.

| Option | Verdict |
|---|---|
| Rewrite the file for each new message | Breaks: one short text rewrites every row sorted after it |
| A B-tree, which changes small pages in place | Works at a cost: each small write rewrites a whole page somewhere on disk. Reads are simpler, and many databases do it |
| Sort in memory, then write a new file | Our pick |

The cost falls on reads, which may have to look in several files. So the server merges files in the background, and drops values that newer ones replaced. That rewrites each cell a few times over its life, and needs spare disk. Go deeper shows how a read skips most files.

There's a worse problem. The newest messages are only in memory, and memory is empty after a power cut.

## Step 4: Keep a message through a power cut {#log-first}

Maya's phone shows "sent". A second later, the power goes. Her message was in memory and in no file, so it's gone.

> Think first: Maya sees "sent", and the power goes before the memtable is written to a file. What should have happened before "sent"?

The write should have been on disk. So each write takes three steps, in this order.

1. Add it to the end of a file on disk, and wait until the disk has really stored it.
2. Put its cells in the memtable.
3. Say "sent".

That file is a **write-ahead log**: every write is added to it before it's confirmed. Adding to the end is quick, because nothing has to move.

{{figure: power-cut}}

After a power cut, the server reads the log and fills its memtable again. It starts from the last write that reached a finished file, so a restart reads only the tail. Once a memtable is safely in a file, the log before it can go.

One change to one row is one log entry, even when it sets several cells. After a crash, all of the change is there or none of it.

The cost is that each confirmed write waits for the disk. Writes that arrive together share one wait, so a busy server keeps up.

It all still rests on one server, and its disk is filling up.

## Step 5: Cut the list across many servers {#tablets}

One copy of the table is {{table_bytes}}. We put {{server_room}} on a server, and leave the rest of its disk free for merging files and for taking over from a dead server.

{{figure: table-size}}

> Think first: The list no longer fits on one server. How do we share it out and still read a range in order?

Cut the sorted list into runs of neighbouring keys, and give each run to a server. A run is a **tablet**: every key from its start up to, but not including, its end. Some systems call it a region or a range.

{{figure: cut-list}}

In {{fig:cut-list}} the list is cut at `c` and at `p`. So all of `maya-leo` is in the tablet from `c` up to `p`, on Server 1. A real tablet holds millions of rows.

Each tablet has its own memtable, log and files. It starts at about {{tablet_bytes}}, so there are at most {{tablet_count}}, and each server holds many. Their logs share one file on disk, so one wait covers writes to many tablets.

A short range is usually one read on one server. A range that crosses a cut takes two. A row is never cut in two.

| Option | Verdict |
|---|---|
| Hash every row's key to pick a server | Breaks: one conversation's messages land on every server, and a short range asks them all |
| Hash the conversation, and keep its messages sorted | Works at a cost: load spreads evenly, but a run of many conversations is on every server, and a huge one can't be cut |
| Cut by key range | Our pick |

The cost is that the load is only as even as the keys. If keys started with the time, every new message would go to the last tablet, and one server would take all the writes. Starting with the conversation spreads them, as long as conversation ids don't count upwards too.

Now Leo's app wants `maya-leo`. Which of the servers has it?

## Step 6: Find the tablet that holds a key {#find-tablet}

The chat service needs `maya-leo/6`. It's in one of up to {{tablet_count}}, and asking every server each time won't do.

> Think first: The chat service remembers which server has maya-leo. What happens on the day that's no longer true?

Keep a list of the tablets: where each starts, where it ends, and which server has it. This is a sorted list too, so it lives in a tablet of its own, the **metadata table**. It's only about {{metadata_bytes}}.

Each caller keeps what it has looked up in its own memory. Next time it goes straight to the right server. {{fig:ask-once}} follows three reads.

{{figure: ask-once}}

The third read finds that the tablet has moved. The chat service's list was out of date, and that's allowed: the list is only a hint.

The server decides. Before it answers, it checks that the key is inside a tablet it holds. If not, it refuses, and the caller looks it up again.

| Option | Verdict |
|---|---|
| Look it up before every read | Works at a cost: one more trip each time, and the answer can still change just after |
| Tell every caller whenever a tablet moves | Breaks: a caller that misses the news reads from the wrong server, and nothing stops it |
| Send every request through a router | Works at a cost: callers stay simple, but every request makes an extra hop |
| Callers remember, and servers refuse what isn't theirs | Our pick |

And where's the list of the list? Every caller is set up with the addresses of the servers that hold the metadata table. Whoever takes over a tablet writes its new place there.

The cost is one wasted trip after each change. Callers also need our client library, which holds the list and tries again.

Every tablet, this one included, is still on a single server. That server will die one day.

## Step 7: Keep a message when its server dies {#three-copies}

Server 1 burns out. Its log was on its own disk, so "See you at six" is gone with it, though Maya saw "sent".

> Think first: We keep three copies. How many must have Maya's message before she sees "sent"?

Keep each tablet on three servers, in three buildings. One of them is the leader, and takes the writes. It gives each write the next number in the tablet's log, and sends the entry to the other two. When two of the three have it on disk, the write is confirmed.

{{figure: three-logs@confirmed}}

"See you at six" is entry 57. Two of the three have it, so Maya sees "sent" while the third is still slow.

| Option | Verdict |
|---|---|
| Confirm at once, and copy a moment later | Breaks: if the server dies in that moment, a confirmed message is gone |
| Wait for all three copies | Works at a cost: nothing is lost, but one slow or dead server stops every write |
| Wait for two of three | Our pick |

Now Server 1 dies. The other two hold an election, and two votes win it. Three rules keep entry 57 safe.

- Each election has a number, one higher than the last. Every log entry carries the number of the election its leader won.
- A server gives one vote in each election, and writes it on disk first. So it can't restart, forget, and vote twice.
- A server never votes for a copy whose log is behind its own. Compare the last entries: the higher election number is ahead, since that leader was chosen later. If those are equal, the longer log is.

{{figure: three-logs@vote}}

Server 1 won election 3. Server 3 stands first, in election 4, and votes for itself. Server 2 refuses it, because its log ends one entry earlier. So nobody wins election 4.

Server 2 then starts election 5. Server 3 hasn't voted in that one, so it can say yes, and Server 2 leads.

A confirmed write is on two of the three, and a winner needs votes from two of the three. Any two of three share a server. So at least one voter has the write, and it refuses every copy that lacks it.

At first, a new leader can't tell which of its entries were confirmed. So it gets one entry of its own, here 58, onto two copies. Everything before that is then safe too, and only now does it answer reads.

{{figure: three-logs@caught-up}}

Agreeing on one log this way is **consensus**, and Raft is a well-known way to do it.

It costs three times the disk, and each write waits for a trip to another building. With two of the three gone, the tablet stops taking writes. That's on purpose: one copy alone can't tell whether it has everything.

It takes about {{loss_window_min}} to make a dead server's copies again elsewhere. If a second server burns out before that, the last copy of a few tablets may lack their newest writes. We were asked to survive one.

Server 1 was dead here. What if it's alive, and only cut off from the others?

## Step 8: Stop a replaced leader from answering {#one-leader}

Suppose instead that Server 1 is still running, and only the network between the buildings broke. The others have elected Server 2. Maya changes her text to "See you at seven", and Server 2 confirms it. Leo's app still asks Server 1, and reads "six".

> Think first: Server 1 is cut off and doesn't know it has been replaced. Leo's app asks it for the newest messages. What must it do?

{{figure: old-leader}}

Server 1 can't confirm a write, because it can't reach a second copy. But it can still answer reads, from old rows. To Leo, Maya's confirmed change has vanished. And Server 2 can't tell it to stop, since no message gets through.

So a leader leads only for a short time, and has to keep asking for more. A **leader lease** is a few seconds, here {{lease_s}}, in which it may answer.

About once a second it renews the lease with at least one other copy, so two of three agree. A server that renews promises not to vote for anyone else until the lease runs out. That leaves no two votes for a rival.

Cut off, Server 1 can't renew. For each read, it finds the rows, then checks its lease just before it answers, and refuses if it's over. Leo's app tries the other copies, finds Server 2, and reads "seven".

{{figure: lease-time}}

Both sides time the lease on their own clocks. Server 1 counts from when it sent the renewal, and the others from when it arrived, which is later. So Server 1 stops first, as {{fig:lease-time}} shows. Clocks run at slightly different speeds, so the others wait a little longer still.

A server that restarts has forgotten whether it promised. So it assumes it just did, and waits one whole lease before it votes.

| Option | Verdict |
|---|---|
| Ask a second copy before answering each read | Works at a cost: always right, with no clocks, but every read waits for another building |
| Read from any two copies, and take the newer | Breaks: the newer value may never have been confirmed. Leo reads it, and later it's gone |
| Let the leader answer alone while its lease runs | Our pick |

Cut off, Server 1 may still add entries to its own log. It can't confirm them, so nobody saw "sent". When the network is back, its log may even be the longest. It still loses any vote, because its last entry is from an older election, and Server 2's entries replace those extra ones.

When a leader dies, its tablets wait for the lease to end, then for a vote. That's about {{failover_s}}, inside the {{allowed_stop_s}} we were given. And we trust clocks to run at nearly the same speed.

A leader can also be half alive: its disk hangs, but it still renews. Its work would stall, and nobody would replace it. So a leader that can't write to its own log for {{lease_s}} stops renewing, and the others elect a new one.

The list is safe where it is. But the tablets keep growing.

## Step 9: Split a tablet while it takes writes {#split}

Messages only get added, so a tablet grows without end. One leader does all of its work, and when a server dies, its copies have to be made again. Size makes that slow. {{split_bytes}} takes {{copy_full_s}}. A tablet left to reach {{unsplit_bytes}} would take {{copy_unsplit_min}}.

> Think first: Three copies of a tablet must cut it at the same place, between the same two writes. What do they already agree on?

At {{split_bytes}}, cut the tablet in two. Pick a row near its middle as the **split key**, here `maya-leo/4`.

The three copies already agree on one thing, the order of their log. So the leader writes the split into the log: "from here on, this is two tablets". Each copy cuts when it reaches that entry.

{{figure: split-entry}}

No rows move. At first both halves use the same files, and each ignores keys outside its range. Later merges give each half its own, so that one can move without the other. Each half has its own log, which counts on from the split's number, so a newer value still has a higher number.

Each half also elects its own leader. The old leader asks at once to lead both. The metadata table is told afterwards. Until then, a caller who asks the left half for `maya-leo/6` is refused, as in step 6.

| Option | Verdict |
|---|---|
| Stop writes, copy the rows into two new tablets, start again | Breaks: those conversations stop while the copy runs |
| Change the metadata table, and let the servers follow it | Breaks: callers go to a right half that doesn't exist yet |
| Write the split into the tablet's own log | Our pick |

What if the leader dies just after? If two copies have the split entry, any new leader has it too, by the voting rule, and cuts before it answers. If they don't, the split may never have happened, and the tablet carries on whole.

Two leaders never both own `maya-leo/6`. The whole tablet takes no writes after its split entry. And the promises made to its leader cover both halves, so nobody else can lead a half until that lease is over.

Writes to this tablet wait for a moment while the halves elect their leaders. And a tablet's range can now change at any time, under anyone who is reading it.

Both halves are on the same three servers as before. Nothing has more room yet.

## Step 10: Add a server without stopping anyone {#add-server}

The table fills another server about every {{days_per_server}}. Server 5 arrives empty, and the others are nearly full.

> Think first: Copying a tablet to Server 5 takes {{copy_s}}, and messages keep arriving. How does the new copy end up complete?

Move tablet copies to it one at a time, and add before you remove. {{fig:move-copy}} moves one copy of Maya and Leo's tablet from Server 1 to Server 5.

{{figure: move-copy}}

The leader sends Server 5 a **snapshot**: the tablet's files as they stood at one log entry. Writes go on meanwhile. Then it sends the entries since, until the new copy has caught up.

Only then does Server 5 join and count towards a majority. After that, the old copy leaves, and its disk space is free.

Joining and leaving are log entries too, so all copies agree on who belongs. Server 5 stands in Server 1's building, so the copies stay in three buildings.

| Option | Verdict |
|---|---|
| Remove the old copy, then build the new one | Breaks: with two copies left, one more failure stops the tablet for as long as the copying takes |
| Count the new copy from the start | Breaks: it's empty, so every write needs all three old copies. One slow or dead one stops them until Server 5 catches up |
| Add the new copy, let it catch up, then remove the old | Our pick |

A small service called the coordinator decides what moves where. It's no part of any read or write, so those go on if it stops. But nothing moves then, and a dead server's copies aren't made again. So a standby is ready to take over.

The same move rebuilds the copies of a dead server on the servers that are left. There, the copy removed at the end is the dead one. If it stayed on the list, the tablet would count four copies and need three of them for each write.

We hold the copying speed down so that readers don't feel it. Server 5 then fills in about {{fill_hours}}, well inside the {{days_per_server}} before the next one. For a moment there are four copies, and a write needs three of them.

If the copy that leaves is the leader, it hands over first. It stops answering, and then tells the others that its lease is over. Only then do they vote, and callers try again.

One catch: the two halves of a fresh split still share files. Merge those apart before either half moves, or the move copies both halves' rows.

The list now splits and moves all day. What does that do to someone reading all of it?

## Step 11: Read the whole table and prove it {#whole-scan}

An export runs for about {{scan_hours}}, and about {{splits_in_scan}} happen in that time. That brings back the problem from the start: "done", with three rows missing.

> Think first: The export read every tablet on its list, and no read failed. How can three rows be missing?

{{figure: last-night@why}}

The export took its list of tablets at the start, then read each one. Before it reached the middle one, that tablet split at `maya-leo/4`.

It asked that tablet to read from `c`. That key was still inside, so the check of step 6 let it through. The server sent the three rows it had left, and said "end of tablet".

The export took that to mean "up to `p`", and went on to `p`. The right half had never been on its list.

So follow keys, not tablets. Every answer says which range it covered, and the next request starts exactly where that range ended.

```json
{ "rows": ["maya-leo/1", "maya-leo/2", "maya-leo/3"],
  "covered": { "from": "c", "before": "maya-leo/4" } }
```

Here the next request starts at `maya-leo/4`. That key is a **continuation token**: the exact place where the next request starts. 

{{figure: last-night@joined}}

The export may say "done" only when the covered ranges join up, from the first key to the end of the table. Read this way, last night's export gets all 15 rows. A real export runs {{export_readers}} side by side, each on its own run of keys. Each run must join up, and so must the runs.

Anything the export can't read is an error, never a skip. It tries again from the same key, and if it must give up, it says where.

That includes a damaged file. Each block of a file carries a checksum, a short number worked out from its bytes. If it doesn't match, the server reports an error, and fetches the block again from another copy.

| Option | Verdict |
|---|---|
| Stop all splits while an export runs | Works at a cost: servers still die and tablets still move. An export that hangs holds up every split |
| Count the rows, and compare with the last export | Breaks: rows are added all night |
| Stop at the first answer with no rows | Breaks: a range can be empty because its messages were deleted, with more rows after it |
| Join the ranges that the answers say they covered | Our pick |

The promise has a limit. A row that was there for the whole export is in it exactly once. A row added or deleted meanwhile may or may not be. And an export that meets a stopped tablet waits, or fails out loud.

## The final design {#final}

Here's the whole system, as the chat service and the export see it.

{{figure: map}}

It draws one tablet and its three copies. Server 2 leads, and the other two keep the same log and the same parts inside. The other servers hold the other tablets in the same way.

Two flows run through it. The first is Maya's next message.

{{figure: flow-save}}

It waits for two disks in two buildings, and for nothing else. The coordinator takes no part.

The second is Leo opening the conversation, which now crosses a cut.

{{figure: flow-read}}

Leo's read takes two requests, since step 9 cut his conversation in two. Each answer names the range it covered, just as the export's do. Server 1 leads the left half by now: the coordinator moved that lead off Server 2 to share the work. {{fig:stores}} shows what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time between servers, where this question is hard. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a row is, which ranges are read, what a write must survive |
| 8 | Steps 1 to 4: sorted rows, cells, and one server that survives a power cut |
| 8 | Steps 5 and 6: tablets, and how a caller finds one |
| 12 | Steps 7 and 8: three copies, the vote and the lease |
| 12 | Steps 9 to 11: splits, a new server, and the export |

Inside one server, say "sorted files, a memtable and a log", and move on unless they ask.

Expect a push on one of these. Each is answered under Go deeper.

- A whole building loses power. What happens in the next minute, and in the next hour?
- One group chat is far busier than the rest. Does a split help?
- A save times out. Is it safe to send it again?
- How do you delete a message from files that never change?
- Does a read have to look in every file?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a sorted list on one server. Each step kept it whole against one more thing that could break it.

1. Sort by conversation, then message, and store only the cells a row has.
2. Sort new writes in memory, after they're safe in a log.
3. Cut the list into tablets. Callers remember where they are, and servers refuse what isn't theirs.
4. Confirm a write when two of three copies have it, and give the leader a lease.
5. Write a split into the log, so all copies cut at the same place.
6. Let a new copy catch up before the old one leaves.
7. Join the ranges that were really read, and only then say "done".

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When a whole building goes dark {#building-down}

Each tablet has one copy in each of three buildings. When a building loses power, every tablet still has two copies. Writes go on, because two of three is all they need.

About a third of the tablets had their leader there. All of them elect new ones at once, and for about {{failover_s}} their conversations wait. Then each of the servers left leads half as many tablets again. It answers that many more reads and takes that many more writes, so size it for that on top of the evening peak.

Every caller's list is now wrong for those tablets. The dead leaders can't refuse, so a call to one times out. The caller then tries the tablet's other copies, and they say who leads now. So callers don't all go to the metadata table at once.

Nothing is spare now. If one more server dies, its tablets stop taking writes until it or the building is back. So does a tablet caught mid-move, with two of its four copies in the dark building.

The coordinator must not start making the lost copies again. The building comes back. And {{fig:building-disk}} shows the cost: {{crowded_bytes}} on each server left, on a disk of {{disk_bytes}}.

{{figure: building-disk}}

So when many servers in one building go silent together, the coordinator waits for a person. One silent server is different. It gets {{gone_wait_min}}, since most only restart. Then the others each rebuild a small share of its copies, in about {{rebuild_min}}.

### When one tablet is too busy {#busy-tablet}

One tablet's leader takes about {{leader_rate}}, far above the average. Trouble comes from one key range that is unlike the rest. The first fix is to split by load as well as by size.

A split can't help when all new rows land at one end. That happens when keys start with the time, and when conversation ids count upwards, since the newest conversations are the busy ones.

{{figure: time-first}}

The fix is in the key. Use random conversation ids, or put a few letters of the id's hash in front.

One huge group chat is harder. Say it has {{group_members}}, and {{group_msgs}} at its busiest. If each person marks each message as read, that's several times what the leader takes: {{receipts_rate}}.

So move the receipts. Keep one cell for each person, "read up to message 900", in a row whose key starts with that person. Those writes then spread over the whole table, and a phone sends one every few seconds at most.

The cost is on the other side. "Who has read this?" now takes a small read for each of the {{group_members}}. So the chat service asks only when someone opens that list, and remembers the answer for a few seconds.

### Deleting a message {#deletes}

Files never change, so a delete can't remove anything from them. It writes a **tombstone**: a marker cell with a higher number that hides every older value. Leo's next read walks past the old text, meets the marker, and leaves the message out.

A merge drops the old value and, at some point, the marker. {{fig:marker}} shows the trap.

{{figure: marker}}

If the marker goes while an older file still holds the text, the text comes back. So a merge drops a marker only when no older file could still hold that row. To promise that deleted text is really gone by some date, schedule a merge of every file that old.

A range full of markers is slow, since a read may pass thousands and find nothing to return. So a server stops after a while, sends an empty answer, and says which range it covered. The next request goes on from there.

### A write that times out {#timed-out}

Maya's phone saves "six" and hears nothing. That doesn't mean the save failed. The write may be confirmed, with only the answer lost.

{{figure: no-answer}}

Sending it again is usually safe, because it sets the same cell to the same value. It stops being safe when something changed in between. In {{fig:no-answer}}, Maya has already changed the text to "seven" on her laptop. A plain second save from her phone would put "six" back.

So the second save carries a condition: only if this cell was never written. A deleted cell counts as written, or the retry would bring a deleted message back. So merges keep a marker for at least as long as an app may retry.

For an edit, the condition is "only if it's still the version I saw". The leader checks the condition and writes the log entry as one step, with no other write to that row between them. If the check fails, it returns what's there now, and the phone can tell that its first try worked.

### Reading less from disk {#read-less}

A tablet has several files, and the row Leo wants may be in any of them. Three things keep a read from opening them all. {{fig:which-files}} looks for one message.

{{figure: which-files}}

First, each file knows its first and last key, and has a small index with one entry for each block. A read skips files outside its range, and fetches only the blocks it needs.

Second, each file keeps a **Bloom filter** in memory. It's a small summary of the file's keys that answers "not here" for sure, or "maybe". It helps when you ask for one key, but not for a range. Leo's read of a conversation relies on the index, and on merges keeping the files few.

Third, a **column family** is a group of columns kept together on disk. Put texts in one and read receipts in another, and opening a conversation skips the receipts. Keep to a few families. Each has its own memtable and files.

### Other ways to keep the copies {#other-ways}

**One owner, and a shared file system.** Each tablet belongs to one server, and its files sit in a replicated file system that every server can reach. Moving a tablet then copies nothing. But that's a second system to run, and a lock service must say who owns each tablet.

**Copies with no leader, on a hash ring.** Any copy takes a write, even when copies are cut off from each other. But they can then differ for a while. So the database needs a rule for which value wins, and a full scan must compare copies.

The second suits writes that must never stop. Ours must never vanish, and a scan must never skip, so one leader for each tablet is simpler.
