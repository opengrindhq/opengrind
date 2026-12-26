## The question {#question}

A marketplace keeps its product listings in a document database. A document is one record with fields inside it, and a field can hold more fields. A kettle has a maker, and the maker has a name and a city. A lamp has different fields altogether.

Apps look for listings by any field, and change them from many servers at once. Design the database.

{{figure: question}}

We'll follow one change through it. Mira sells a kettle at 40. On sale morning she cuts the price to 35, and her screen says "confirmed". A moment later, the server that told her so dies for good.

What must have happened before that word appeared, so that the price is still 35? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Can apps query any field, even one inside another? | Yes, nested fields and lists too. An app tells us which fields it queries often. Other queries still work, but may be slow. |
| Must every document have the same fields? | No, and an app can add a field at any time. |
| How much data is there, and how busy is it? | {{listings}}, about {{listing_bytes}} each. At peak, {{peak_changes}}, with about five reads for each. Most reads are by id. |
| What does "confirmed" promise? | The change is still there if any one server is lost for good. If two of a document's three servers are down, refuse changes rather than risk one. |
| May a read be a little old? | Not a normal one. After a change is confirmed, the next read shows it. A long report may run a little behind, but it must count each listing exactly once. |
| Does one change ever cover two documents? | Not for now. One document at a time. |

So the database must do four things:

- Store documents of any shape, and fetch one by its id.
- Find documents by any field, including nested ones and lists.
- Make each change to a document whole or not at all, with many servers writing.
- Never lose a confirmed change when a server is lost.

When a server is lost, changes should flow again within seconds, without a person. User profiles work the same way as listings, so we'll talk about listings only.

We're not building changes that cover two documents, ranked search inside long text, or copies in other regions of the world. Go deeper comes back to the first.

## The numbers that matter {#numbers}

Two numbers decide something here. The rest is about one small change, and what can go wrong with it.

- **{{data_bytes}}** of listings is far too much to read for one query. So everything has to be found, not searched for.
- **{{peak_changes}}** is more than one server takes. That matters only in the last step.

{{all-numbers}}

## Step 1: Store a listing of any shape {#whole-record}

Kettle has a price, two tags, and a maker with a name and a city. Lamp has a bulb instead. No single list of columns fits both, and both must be saved and read back.

> Think first: Kettle has a maker and tags. Lamp has a bulb. How would you save both, so that one read brings a listing back?

Start with one server and one file. Write each listing whole, as one record, with its nested parts inside it.

{{figure: shapes}}

In {{fig:shapes}}, each record carries its own field names. So Kettle and Lamp needn't match. If tomorrow's kettles have a capacity, their records have one more field, and nothing else changes. This is a **flexible schema**: each record says which fields it has, and no table fixes them in advance.

| Try | Verdict |
|---|---|
| One table for listings, one for makers, one for tags | Works at a cost: one page needs rows from every table, and each new kind of field needs a new column or table |
| The listing whole, as one record | Our pick |

One read now brings back everything the page shows. The cost is repetition. Field names are written again in every record. The maker's name is copied into each of the maker's listings too, so renaming the maker means changing them all.

And to find Kettle, the server reads the file from the start.

## Step 2: Find one listing by its id {#id-tree}

Every listing has an id, and Kettle's is 638. But the file is in no order. Reading all of it to find one listing takes {{scan_time}}.

> Think first: Reading the whole file takes {{scan_time}}. How do we get to Kettle without reading the rest?

Keep the listings sorted by id, in a **B-tree**. That's a tree of pages, and a page is a small block of the file that is read or written as one. Each upper page says which page below holds which range of ids. The bottom pages hold the listings themselves.

{{figure: id-walk}}

{{fig:id-walk}} is a small one. To find 638, start at the top page. It says 601 to 900 is in the third page below. That page says 601 to 700 is in its first page, and Kettle is there.

One upper page can point to {{children_per_page}} below it, so the real tree has only {{tree_levels}}. All of its upper pages together come to {{inner_bytes}}, which fits in memory. So the walk costs one read from disk, for the bottom page.

A new listing goes into the page that covers its id. When a page is full, it splits in two, and the page above gets one more range.

| Try | Verdict |
|---|---|
| A hash table, which turns an id straight into a place in the file | Works at a cost: one id is quick, but it keeps no order, so it can never answer a range |
| Sorted files that are merged in the background | Works at a cost: changes are cheaper, but a read may look in several files. That suits a load of mostly writes, and ours is mostly reads |
| A B-tree | Our pick |

The cost is where a change lands. It used to go at the end of a file. Now it goes to one exact page, somewhere on the disk.

But you must know the id, and nobody shopping for a kettle does.

## Step 3: Find listings by a field inside them {#field-index}

A shopper asks for listings whose maker is in Porto. The tree is sorted by id, so the server is back to reading everything.

> Think first: A shopper wants listings whose maker is in Porto. What would let the server find them without reading them all?

Build a second tree for that field, sorted by its value. Each entry is a value and the id of a listing that has it. This is a **secondary index**: a tree whose entries lead back to the listings.

{{figure: field-entries}}

{{fig:field-entries}} shows two of them. The first is on the maker's city. It names the field by its path, `maker.city`, so a field can sit at any depth. Lamp has no maker, so it's filed under "missing".

The second is on tags. A list gives one entry for each item, so Kettle is there twice, under copper and under kitchen.

To answer the shopper, the server walks the city index to Porto. It reads the ids that sit beside each other there, and fetches each listing from the first tree.

Which fields get one? The app names those it queries often. A query on any other field still works, by reading everything.

Each index is one more tree on disk, and one more place to update when a listing changes. Index every field, and a single change touches dozens of trees that nobody queries.

Each match is still one more fetch. That's fine for a few matches. What about millions?

## Step 4: Answer a two-part query in one walk {#compound}

A shopper wants the cheapest kitchen listings, one page of {{result_page}}. The tags index finds {{kitchen_listings}}, and doesn't know their prices.

> Think first: The tags index finds {{kitchen_listings}}, and the shopper wants only the cheapest few. How do we avoid fetching them all?

Fetching every match to learn its price takes {{kitchen_time}}, one after another. Fetching many at once shortens the wait. It's still millions of reads to show one page.

So build one index on both fields together: the tag first, then the price. This is a **compound index**. Its entries are sorted by tag, and inside each tag by price.

{{figure: two-part}}

{{fig:two-part}} finds the cheapest two of four. With the tag alone, all four must be fetched. With tag and price together, the first two entries under kitchen are the answer.

So the query walks to the start of kitchen, reads as many entries as the page needs, and stops. Then it fetches just those listings, in {{page_time}}.

The order of the fields matters. Put first the one the query fixes to a single value, then the one it sorts by.

| Try | Verdict |
|---|---|
| The tags index: fetch every match, then sort | Breaks: millions of fetches for one page |
| An index on price: walk from the cheapest, and skip what isn't kitchen | Works at a cost: about one listing in {{others_per_kitchen}} is a kitchen one, so a page takes thousands of fetches |
| One index on price, then tag | Works at a cost: nothing extra is fetched, but the walk still passes every other tag's entries |
| One index on tag, then price | Our pick |

The two that start with price get worse for a rarer tag, because the walk passes more of the others. It also answers a query on the tag alone, so it replaces the tags index.

The cost is one index for each common shape of query. And Kettle's price is now written in the listing, and again under each of its tags.

So what happens when Mira cuts it?

## Step 5: Land a change all at once {#log-first}

One new price touches five places, as {{fig:five-places}} shows. The server has written the listing, and then the power goes. Now the listing says 35, and both index entries still say 40.

{{figure: five-places}}

After a restart, a shopper finds Kettle at 40 and opens it at 35. Nothing on the disk says which listings were left half done.

{{figure: power-cut@pages-first}}

> Think first: The power can go after any of the five writes. What could the server do first, so that a restart always ends with all five or none?

Write the change down once, before touching any page. The server keeps a **write-ahead log**: a file of changes that only grows at the end. Entries are numbered in order. Kettle is at version 7 when Mira's change arrives, and her change becomes entry 412.

1. The server adds the entry to the log: "Kettle, version 8, price 35".
2. It waits until the entry is safely on disk.
3. It changes the five places, in memory.
4. It tells Mira "confirmed".
5. Later, it saves the changed pages to disk.

Run the same power cut again. Now it ends well.

{{figure: power-cut@log-entry}}

A restart begins from the last **checkpoint**: a complete set of pages, saved together. The server then applies every log entry made after it, in order. If entry 412 is whole on disk, all five places get the new price.

What if the power went halfway through writing the entry? Each entry carries a checksum, a short number worked out from its bytes. In a half-written entry it's wrong, so the entry is ignored. None of the five places change, and Mira was never told "confirmed".

One entry decides. The rest of the design leans on that.

The cost: each change is written twice, to the log and later to its pages. And it waits for the disk before it's confirmed. Changes that arrive together are saved together, so they share that wait.

So far, one change at a time. But Theo, on the marketplace's staff, is changing Kettle in the same second.

## Step 6: Let two servers change one listing {#two-changes}

Mira's app server and Theo's both read Kettle at version 7. Hers writes back price 35. His writes back his whole copy with the tag sale added, and that copy still says 40. Her new price is gone.

{{figure: two-writers@whole-copies}}

> Think first: Both servers read version 7, and each writes back its own full copy. Whose change is lost, and how would you stop it?

The log can't help. It only makes each write land whole, and both did. The second one carries an old price.

So send what should happen, not the listing that results. Mira's app says "set the price to 35". Theo's says "add the tag sale".

The database applies them one at a time, each to the newest version. Hers makes version 8, his makes version 9, and both survive.

{{figure: two-writers@sent-changes}}

Some changes hang on what the app has just read. Say one kettle is left. Two shoppers both see it, and both apps send "take one". Both would get a kettle, and there's only one.

{{figure: last-kettle}}

So the app sends its condition along: "take one, only if there's one left". The database checks and changes in one step, and nothing gets in between. This is **compare-and-set**. The second shopper's condition fails, nothing is written, and the app shows "sold out".

Mira's app can add one too: "set the price to 35, only if it's still 40".

| Try | Verdict |
|---|---|
| Lock Kettle while an app reads it, edits it and writes it back | Works at a cost: an app that stalls holds up everyone else until the lock times out |
| Read Kettle again just before writing | Breaks: the other write can still land between that read and this write |
| Send the change with its condition, checked inside the database | Our pick |

The cost falls on the app. When its condition fails, it must read and decide again. On a listing that many people change at once, some try several times.

Two writers are now safe. A report that reads for minutes while they write isn't.

## Step 7: Let a long query read while listings change {#versions}

Go back to the moment before Mira's change, and leave Theo out of it. A report is walking the kitchen listings, from the dearest down. It counts Kettle at 40.

Then Mira's change moves Kettle to 35, further along. The report walks on, and counts Kettle again.

{{figure: long-query@one-version}}

> Think first: The report has read Kettle at 40, and then the price drops to 35, further along its path. What should the report see?

It should see Kettle once, at 40, as it was when the report began. So don't overwrite. A change adds a new version of the listing and of its index entries, and the old ones stay for a while. Each version is marked with the number of its log entry.

When a query starts, it notes the newest confirmed entry. It then skips anything later.

{{figure: long-query@old-version}}

Our report started when entry 411 was the newest. The new price came with entry 412, so the report skips it. It reads the old version, which is still there. Every other listing also looks as it did at that moment.

This is **multi-version concurrency control**, or MVCC. Readers don't stop writers, and writers don't stop readers. It also settles step 5's five places: a reader sees all of entry 412 or none of it.

| Try | Verdict |
|---|---|
| Stop all changes while a report reads | Breaks: every seller waits until it ends |
| Let the report drop any id it has already seen | Breaks: that fixes the double, but a listing that moves the other way is never seen at all |
| Keep old versions until no query needs them | Our pick |

Old versions take room, and one forgotten query would keep them all. So a query is stopped with an error after {{query_limit}}, well above the time a full read takes. A report that needs longer reads in parts, one range of ids at a time.

The change is now whole, and it appears all at once. It's also on one disk.

## Step 8: Keep the listings on three servers {#copies}

Our server's disk fails for good. The log and the pages were both on it, so there's nothing to restart from.

> Think first: We want the same listings on three servers. What should the first one send to the other two?

Call the servers North, East and West, and put each in its own data centre, a separate building with its own power. North is the **leader**, and takes every change. East and West are followers.

North sends them its log. They apply the same entries in the same order, so they end up with the same listings and the same indexes. We already write every change as one entry, so there's nothing new to invent. This is **log replication**.

| Try | Verdict |
|---|---|
| The app writes to all three servers itself | Breaks: two apps' changes can arrive in a different order on each server, and then the copies disagree |
| North sends its changed pages | Works at a cost: one price is up to five whole pages, against one short entry |
| North orders the changes, and the others copy its log | Our pick |

Two servers would be enough for this failure. The third is for the next step, where changes must go on while one server is down.

The library inside the app knows all three addresses, and finds the leader.

{{figure: three-logs@copies}}

The cost is three times the disks. And look at {{fig:three-logs}}. North has entry 412, and the other two don't have it yet.

## Step 9: Confirm only what two servers hold {#majority}

North saves entry 412 on its own disk, and tells Mira "confirmed". Then it dies, before East or West has copied the entry. On every server left, Kettle is back at 40.

> Think first: North said "confirmed" and died before anyone copied the entry. When would it have been safe to say it?

When a second server had it. So North now writes the entry and sends it to both followers at the same time. It says "confirmed" once two of the three have it on disk: itself, and whichever follower answers first.

{{figure: three-logs@majority}}

Now lose any one server, and entry 412 is still on another. Two of three is a **quorum**: enough copies to go ahead.

Until then, the new version stays hidden from readers too. Otherwise a shopper could see 35, North could die, and the price would go back to 40.

| Try | Verdict |
|---|---|
| Confirm when the leader has it | Breaks: a confirmed change can exist on one disk only |
| Wait for all three | Works at a cost: one server that's slow or down stops every change |
| Wait for two of three | Our pick |

{{figure: confirm-wait}}

The cost is a trip to another data centre and back, plus a save there. {{fig:confirm-wait}} adds them up to about {{confirm_ms}}, even at a slow moment. West is slow in the picture, and Mira doesn't wait for it.

If two servers are down, no pair is left. The third refuses changes, as we agreed, and the app says "try again soon".

So Mira's price is safe on North and East. But when North dies, who takes over?

## Step 10: Replace a leader and keep every change {#new-leader}

North goes silent. East has entry 412, and West stops at 411. If West takes over, Mira's confirmed change is lost.

> Think first: East has entry 412 and West doesn't. Neither can ask North. How do we make sure West never takes over?

Let the servers vote. This is **leader election**, and it has three rules.

- **Ask after a silence:** the leader sends a short signal many times a second. A follower that hears nothing for {{silence}} asks to lead. Every leader has a number, and it asks under one higher than the last.
- **Two votes of three win:** each server gives one vote per number, and saves it to disk before it answers. So two servers can't both win the same number.
- **Refuse an older log:** every entry carries the number of the leader that wrote it. To compare two logs, look at their last entries. The higher leader number is newer. On a tie, the higher entry number is.

{{figure: vote}}

{{fig:vote}} plays it out. North was leader number 4, and wrote both 411 and 412. West asks to be number 5. Both logs end with an entry from leader 4, and East's 412 beats West's 411. So East says no.

Then East asks to be number 6, and West says yes.

Why does this always work? Mira's change is on two servers, and a winner needs two votes. So at least one voter has her change, and it refuses anyone without it.

East sends West the entry it lacks, and carries on.

{{figure: three-logs@new-leader}}

What if North was never dead, only cut off? East and West have voted for number 6, so they ignore number 4. North can't get a second copy of anything, so it can confirm nothing.

When it's back, it hears number 6 and becomes a follower. Any entry that only North had was never confirmed, and North drops it.

| Try | Verdict |
|---|---|
| Whichever follower notices first takes over | Breaks: it may be West, or both may lead at once |
| An engineer picks | Works at a cost: no change lands until someone is awake and has compared the logs |
| Two of three vote, and refuse an older log | Our pick |

The gap is usually a little over {{silence}}, and changes wait until it's over. An app that got no answer sends its change again with the same change id, so it counts once. And before a leader answers reads, it checks that two of three still follow it. Go deeper has both.

Nothing is lost now. But one leader still takes every change.

## Step 11: Take more changes than one leader can {#shards}

At peak we get {{peak_changes}}. One leader takes about {{leader_changes}}, with its reads beside them. Followers don't help, because every change goes through the leader.

> Think first: We get {{peak_changes}} and one leader takes {{leader_changes}}. How do we share the changes out, and still keep each one whole?

{{figure: change-load}}

Split the listings into parts, and give each part its own group of three servers. A part like this is a **shard**. It has its own leader, its own log and its own votes.

We plan each leader at half of what it can take. The other half is for a burst, or for a new leader that hasn't got the busiest listings in memory yet. So we need {{shards}}, and {{servers}} to hold them.

A hash of the listing's id picks its shard. A hash turns the id into a number that looks random, so the listings spread evenly.

Each shard indexes only its own listings. So Kettle, its index entries and its log entry are all on one shard. A change is still one entry in one log, and everything we built still holds.

Apps now talk to routers. A router looks the shard up in a small map, and passes the request on.

The map lives on three servers of its own, kept the same way as a shard. Each router holds a copy. If its copy is out of date, the shard says "not mine", and the router reads the map again.

{{figure: every-shard}}

A fetch by id goes to one shard. A query by tag goes to all of them, as {{fig:every-shard}} shows. Each shard sends its cheapest page of listings, and the router keeps the best of those.

| Try | Verdict |
|---|---|
| Split by ranges of id | Works at a cost: ids made in order all land on the last shard, so its leader takes every new listing |
| Spread each index over the shards by value | Works at a cost: a tag query asks one shard, but a price change now lands in several logs, and must land in all or none |
| Split by a hash of the id, with each shard indexing its own | Our pick |

So a query on a field is work for every shard, and the slowest one sets the wait. More shards don't make those queries cheaper.

A shard may not answer, for instance while it picks a new leader. The router waits {{query_wait}} for it. Then the shopper gets the page without that shard's listings, marked "some results may be missing". A report gets an error instead, because it must count every listing.

Each shard also reads as of its own moment. A report still counts each listing once, but one shard's prices may be a moment newer than another's.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Mira's price change on a normal day. North leads Kettle's shard, and nothing fails.

{{figure: flow-change}}

The second is a shopper looking for the cheapest kitchen listings.

{{figure: flow-query}}

Here's what each part keeps on disk.

{{figure: stores}}

Any one server can be lost, and no confirmed change goes with it. If two of a shard's three are lost, the one left refuses changes. It refuses reads as well, because it can't tell whether what it holds is the newest. Its listings are out of reach until a second server is back.

Changes and fetches by id on the other shards carry on. A query by tag asks every shard, so its pages are marked incomplete until then.

## In the interview {#interview}

Spend your time on one change: how it lands whole, and how it survives. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: any field, what "confirmed" promises, how old a read may be |
| 11 | Steps 1 to 4: whole records, the tree by id, indexes on fields |
| 11 | Steps 5 to 7: the log, two writers, a long query |
| 12 | Steps 8 to 10: three copies, two of three, a new leader |
| 6 | Step 11: splitting the listings |

You can say "Raft", a well-known way to do steps 8 to 10. Then expect to walk through one change and one vote by hand.

Expect a push on one of these. Each has an answer under Go deeper.

- How does the database pick an index when two would do?
- How do you add an index without stopping changes?
- A change got no answer. Did it land?
- A bad script deletes everything. Your copies repeat it. Now what?
- How would you change two documents at once, or keep an email unique?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one price change, and broke it a new way each time.

1. A listing of any shape: one whole record.
2. Finding it by id: a sorted tree of pages.
3. Finding it by a field: a second tree, sorted by that field.
4. A filter and a sort: one index on both, in that order.
5. Five places and a power cut: one log entry, written first.
6. Two writers: send the change with its condition.
7. A long query: old versions stay until nobody needs them.
8. A lost disk: followers copy the log.
9. A lost leader: "confirmed" waits for two of three.
10. A new leader: votes, and no to an older log.
11. Too many changes: shards, each with its own log.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Checkpoints, and a page torn in half {#checkpoints}

The power can also go while a page is being saved, and leave half of the new page over half of the old. Replaying the log can't mend that.

So a checkpoint never writes over a page. It writes each changed page to a new place, then its parent, up to the top page. At the end it switches one pointer to the new top page.

{{figure: checkpoint}}

The pointer has a checksum, and the last one is kept until the new one is safe. So after a crash, the old set of pages is whole or the new one is.

A checkpoint holds only confirmed changes. Otherwise a server could save an entry that a new leader later drops. We save one every {{checkpoint_every}}, so a restart replays about a minute of changes.

### Fields that are missing, mixed or lists {#messy-fields}

On disk, a record is a compact form of what the app sent. Each field has its name, type and length, so the server can skip to `maker.city` without reading the rest.

An index has to place every value it meets. Listings without the field are filed under "missing".

If one app saves a price as a number and another as text, the index puts all numbers before all text. A query for prices under 40 then misses the text ones. So let an app set rules for a collection, such as "price is a number", checked on every change.

An index with one entry for each item of a list is a **multikey index**. Two lists in one index would multiply: ten tags and ten sizes give a hundred entries for one listing. So we allow one list in an index.

A document also gets a size limit. Without one, a list of reviews could grow until every small change rewrites a huge record.

### Choosing an index for a query {#which-index}

A query may fit two indexes, or none well. The database tries each likely index for a short while, side by side. It keeps the one that finds results with the fewest reads, and remembers it for queries of the same shape. When that choice later reads far more, it tries again.

Sometimes no index is best. If most listings match, reading everything from start to end beats millions of separate fetches.

And sometimes the listing isn't needed. If a query asks only for tags and prices, the tag and price index already has them. An index that holds everything a query asks for is a **covering index**.

Keep a record of slow queries, with how many entries each one read and how many it returned.

### Adding an index while listings change {#index-build}

Building an index means reading every listing, which takes many minutes. Changes can't wait for that.

So the build uses versions. It notes the newest confirmed entry, and reads all the listings as of that entry. Meanwhile, every later change also goes into the new index.

{{figure: index-build}}

An old value must not come back. Say Kettle's price drops from 40 to 35 before the build gets to Kettle. The change puts 35 in the new index, and finds no 40 there to take out.

So it leaves a marker under 40, with Kettle's id and its own entry number. The build never writes over anything newer than what it read, so it skips that 40. The markers go once the build is done.

Queries may use the index only once the build is done, on every shard. The build runs slowly on purpose, and slows down more when changes start to wait.

On a busy server, the build can take longer than a query may run. So it reads in ranges of ids, and notes how far it got. A restart carries on from there.

### Reads and retries when the leader changes {#leader-change}

North is cut off, and doesn't know that East leads. Mira now sets the price to 30, and East confirms it. An app asks North, which still says 35.

{{figure: cut-off}}

So before it answers, a leader asks whether two of three still follow it. One question covers every read that's waiting, so it costs one short trip.

A **lease** saves even that: the followers promise not to vote for anyone else for a few seconds. It needs clocks that run at nearly the same speed. A report may read from a follower, if it says how old its answer is.

A refusal can mislead too. Say North refuses "take one", because an unconfirmed change took the last kettle. If that change is then lost, there was a kettle after all. So a refusal also waits until the version it was based on is confirmed.

A change that got no answer may have landed. So the app sends it again with the same change id. The id is in the log entry, so any new leader knows it, and answers "done" without taking a second kettle. Servers remember ids for an hour, far longer than an app keeps trying.

### A server comes back, or a script deletes everything {#comeback}

A server that comes back first drops any entries the new leader doesn't have. None of them was confirmed. Then it copies what it missed from the leader's log.

Each server keeps the last {{log_keep}} of its log. After a longer absence, the server takes a full copy of the shard. The listings alone are {{shard_bytes}}, about {{full_copy}}, and the indexes add more. Until then, losing one more server would stop changes, so it starts without waiting for a person.

A server that lost its disk has also lost its votes and its log. So it comes back as a new server, and has no vote until it has caught up. Otherwise it could help elect a leader without Mira's change.

Then one log entry takes the lost server out of the group, and a second puts the new one in. With one change at a time, a winning pair before it and one after it always share a server.

Two followers may ask for votes at the same moment, and each vote for itself. So each adds a random wait of up to {{stagger}} before it asks. After a tie, they wait and ask again.

A new leader can't tell whether its last few entries were confirmed. So it first writes a blank entry of its own. Once two servers have that one, everything before it is confirmed too.

Copies don't protect you from a bad script. It deletes a thousand listings, and all three servers repeat it.

So save a backup of each shard to separate storage every day, and send the log there as it grows. To undo the script, restore the backup on spare servers, and replay each shard's log to just before the script's first delete there. Then copy back the listings it deleted, each only if its id is still absent.

### Choosing how to split, and adding shards {#shard-key}

A hash of the listing's id spreads changes evenly. But a seller who opens "my listings" then asks every shard. A hash of the seller's id would put them all on one, which suits a marketplace of small sellers. One huge seller could fill a shard alone, and then the seller and the listing's id must be hashed together.

To add a shard, don't change the hash. It gives each listing one of {{slices}} from the start, and the map says which shard has which slice.

{{figure: slices}}

A new shard takes a few whole slices from each of the others, while they're in use. It copies a slice as of one entry, then follows the log. Changes to that slice wait for a moment while the map is switched. A query that started before the switch finishes on the old one.

One very busy listing still lives on one shard. If only reads are busy, routers can keep it in memory for a second or two, for pages that accept that. If many shoppers buy it at once, its leader can take their changes together in one entry.

### One change that covers two listings {#two-listings}

First, try not to need it. What changes together belongs in one document. If Kettle's stock and price must agree, keep them in the same record.

If both documents are on one shard, one log entry can hold both changes. That's as safe as one.

Across shards, it takes **two-phase commit**. Each shard writes "ready" to its log and holds its document. When all are ready, one shard, which acts as coordinator, writes "go" to its log. If one isn't ready within 10 seconds, it writes "abort" instead.

Whichever it writes first decides. On "go", each shard makes its change. On "abort", each lets its document go, and the app is told "try again".

If the coordinator's leader dies in between, the documents stay held until its next leader reads the decision. If it finds none, it writes "abort". That's seconds, because the coordinator is three servers too.

A unique email needs the same care. Two user profiles with one email are probably on different shards, and neither shard sees the other.

So keep a second collection whose id is the email. The app picks an id for the profile. It adds the email there first, as "pending" for that id, and only if it's absent. Then it saves the profile, and marks the email "used".

If the app dies in between, the email stays pending. After a few minutes, a new sign-up may take it over, but the first profile may have been saved, or may still be on its way. So the new sign-up writes "cancelled" under the first profile's id, only if that id is absent.

- If it now says "cancelled", a late save of the first profile is refused. The new sign-up takes the email, only if it's still pending for the first id.
- If the id is there with a real profile, the email is taken. The new sign-up marks it "used", and stops.
