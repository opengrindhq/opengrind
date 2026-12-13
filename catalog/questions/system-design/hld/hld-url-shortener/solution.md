## The question {#question}

Maya runs a bakery. She pastes the long address of her winter menu into our service, and gets back a short link to print on her flyers. Anyone who opens the link lands on the menu. Maya can see how many times it was opened each day, and she can delete it.

{{figure: question}}

Here's one problem to keep in mind. Her friend Leo opens the link on Monday. That night, Maya deletes it. On Tuesday, Leo taps it again.

Where does he land, and does Maya's count go up? Step 5 starts the answer, and step 8 finishes it.

{{figure: leo-week@problem}}

## What we're building {#scope}

Ask before you design. The answers shape every step.

| You ask | They say |
|---|---|
| How many links are made, and how often is each opened? | About {{new_per_day}}, and each is opened {{read_write_ratio}} times over its life. |
| How long do links last? | {{retention_years}}. The owner can delete one at any time. |
| Two people shorten the same address. Do they share a code? | No. Each owns their link, sees its count and can delete it. |
| What counts does the owner see? | Opens per link, per day. A few seconds late is fine. |
| Are links private? | No, anyone with a link may open it. But codes shouldn't be easy to walk through one by one. |
| Can people pick their own code, or set an expiry date? | Nice to have. Leave them for later. |

So we're building four things:

- make a short link from a long address;
- send anyone who opens it there;
- show the owner the opens day by day;
- let the owner delete the link.

It must work at that size, for years. Opens must be fast, and keep working while making links is down. A code never points to two addresses, and nobody can walk from one code to the next.

We're not building accounts, teams, billing or page previews, nor a way to change where a link points. Codes the owner picks, and expiry dates, come back under Go deeper.

## Step 1: Make a link and open it {#first-link}

Start with the simplest design that works: one server and one table.

> Think first: What's the least we need to make a link, and to send Leo to the menu?

The table has a row per link: a number, the long address and the owner. Making a link inserts a row, and the database gives it the next number, which is the code. Maya's row is 1041, so her link is short.example/1041.

```sql
-- Maya makes a link; the database numbers the row 1041,
-- and RETURNING hands that number back to the server
INSERT INTO links (address, owner)
VALUES ('bakery.example/menus/winter?lang=en&from=flyer', 'maya')
RETURNING id;
```

Opening the link looks the row up by its number. The server answers with a **redirect**: a reply that tells the browser to go to another address instead. Leo's browser follows it to the menu.

```sql
-- Leo opens short.example/1041
SELECT address FROM links WHERE id = 1041;
```

{{fig:make-and-open}} walks through both.

{{figure: make-and-open}}

We could fetch the menu ourselves and pass the page on to Leo. But we'd carry every page's bytes through our servers, and his address bar would show our link, not the bakery's.

For a small app, that's the whole design. But row numbers keep growing, and after years the codes get long.

## Step 2: Keep codes short {#code-length}

Over the years we keep {{total_links}}, so written in digits the last codes are long and hard to type off a flyer.

> Think first: How short can a code be, and still cover every link we'll ever keep?

Give each character more symbols: the digits, the small letters and the capitals. That makes 62 choices instead of 10.

Writing a number this way is called **base 62**. {{fig:code-lengths}} compares the lengths against the links we keep.

Digits alone need {{digits_length}}.

In base 62, {{code_length}} cover every link we'll keep, and one fewer is too few.

{{figure: code-lengths}}

| Option | Verdict |
|---|---|
| Digits only | Works, at a cost: the last codes are long and easy to mistype |
| Add two punctuation marks, for 64 symbols | Gains nothing: still {{code_length}}, and punctuation is easy to misread |
| Digits and both cases of letters | Our pick |

> Know first: base 62 works like ordinary digits. Divide by sixty-two, and the remainder is the last symbol. Divide what's left again, and stop when nothing is left. The digits count first, then a to z, then A to Z.

{{figure: base62-trace}}

In {{fig:base62-trace}}, Maya's 1041 is 16 sixty-twos, plus a remainder.

Counting from zero, a is 10, so 16 is g.

A is 36, so her remainder, 49, is N. Her code is gN.

The price: codes care about capitals, so one read aloud can go wrong.

The codes also still count up, so the ones next to Maya's belong to other people. In {{fig:walk-codes}}, Leo changes Maya's gN to gO, and lands on Priya's photo album.

{{figure: walk-codes@counted}}

A bigger problem remains. Every link we keep for years still sits in one table, on one machine.

## Step 3: Hold years of links {#split-store}

Each row takes a few hundred bytes. Every link we keep, with three copies against a dead disk, comes to {{stored_bytes}}. No one machine holds that.

> Think first: The links no longer fit on one machine. How do we split them so an open still finds Maya's link in one lookup?

Split the table over many machines. This is **sharding**: each part of the table is a shard, and each shard is kept as three copies on different machines.

What decides a row's shard? An open knows only the code, so the code must decide.

We use a hash: a function that turns text into a number, the same text always giving the same number. Divide that number by the shard count, and the remainder picks the shard. So a lookup by code goes to exactly one shard.

{{figure: shards}}

In {{fig:shards}}, Maya's gN hashes to one shard out of 256. Only that shard's three machines hold her row.

| Option | Verdict |
|---|---|
| Split by owner, so Maya's links sit together | Breaks: Leo's open knows only the code, so it would ask every shard |
| Split by code | Our pick |

What we give up: with no one table, there's no one counter handing out the next number. Adding shards later moves rows, which Go deeper covers.

That leaves two things open. A new code needs a source, and counting up still lets Leo walk from Maya's code to Priya's.

## Step 4: Pick random codes, insert if free {#pick-codes}

We now run many servers behind a load balancer, which spreads requests over them. Create servers handle what owners do: make links, and later read their counts and delete them. Redirect servers only open links, so if a release breaks making links, opens still work.

Here's the case. Maya and Tom shorten the same menu address in the same second, on two create servers, while Ana shortens another.

> Think first: Two servers make links in the same second, with no shared counter. How does each get a code no one else has, that Leo can't guess?

{{fig:code-compare}} runs Maya, Tom and Ana through four ways.

{{figure: code-compare}}

First, hash the address and keep the first {{code_length}}. Maya and Tom get one code and share one row, so Tom's delete kills Maya's link. Different addresses can share a code too, so every create must check anyway.

Second, pack a time and a server id into one number, as Snowflake does. It needs no counter, but it's {{time_id_length}} long, far past {{code_length}}. And Maya's and Ana's codes differ by one, so they can be walked.

Third, count in blocks. A small allocator, a service that only hands out numbers, gives each create server a block of a thousand. The server scrambles each number with a secret key, a shuffle that can be undone, so neighbours come out unrelated, and writes it in base 62.

That works, with no retries. But the allocator must save its high mark before handing out a block, and the key can never change, or new codes land on old ones.

Fourth, pick {{code_length}} at random, and insert the row only if that code is free. That's our pick. The random source must be secure, or codes could be guessed in order.

The shard holds each code once. So when two servers draw the same code, one insert succeeds and the other is refused. Two links drawing one code is a **collision**, and the loser draws again.

{{figure: insert-retry}}

In {{fig:insert-retry}}, both servers draw sato0dN. Maya's insert arrives first and is saved. Tom's is refused, so his server draws 5dK4LoE, which is free.

```sql
-- insert only if the code is free; a taken code changes nothing
INSERT INTO links (code, address, owner)
VALUES ('sato0dN', 'bakery.example/menus/winter?lang=en&from=flyer', 'maya')
ON CONFLICT (code) DO NOTHING;
```

Random codes need no shared counter, and they are hard to walk: Maya's new code tells Leo nothing about Priya's.

{{figure: walk-codes@random}}

The catch is retries. By the last year, {{fill_share}} of all codes are in use, so about that share of creates draws a taken code and tries again.

Random codes aren't secret, either. A scanner guessing at random finds a real link that same share of the time. Go deeper limits scanners.

Making links is settled. Now back to the problem from the start.

## Step 5: Choose which redirect to send {#which-redirect}

Back to Leo. He opened Maya's link on Monday, and she deleted it that night. On Tuesday he taps it again.

> Think first: Should Leo's browser remember where Maya's link goes?

A redirect comes in two kinds. A 301 says "moved for good": the browser remembers it, and never asks us about that link again. A 302 says "moved for now", so the browser asks us every time.

With a 301, Leo's Tuesday tap goes straight to the menu from his browser's memory. We never see it, so we can't count it, and Maya's delete can't stop it.

{{figure: leo-week@permanent}}

With a 302, every tap reaches us. We count it, and we decide each time where it goes. On Tuesday, Maya's row is marked deleted, so we tell Leo the link is gone. Step 8 shows how.

{{figure: leo-week@temporary}}

So we send a **temporary redirect**, a 302, and mark it no-store, a header that says "don't keep this". Without that, a proxy on the way could keep it and answer for us.

{{fig:redirect-choices}} puts the choices side by side.

{{figure: redirect-choices}}

A content delivery network, which keeps copies of answers on servers near each reader, sits in between and keeps nothing marked no-store. We could let it keep each answer for a minute. It would take load off us, but the opens it answers never reach us, so the counts miss them, and a delete waits out the minute.

So the price is load. No browser takes any off us, and every open of every link reaches a redirect server and reads a shard.

## Step 6: Answer most opens from memory {#cache}

Each link is opened {{read_write_ratio}} times over its life, so opens reach {{peak_read_qps}} at the peak, the busiest hour. Spread over the shards and their copies, that load fits. But every open waits on a disk read, and most are for the same popular links.

> Think first: Most opens are for a few popular links. Must every one of them wait on a disk?

No. Put a **cache** in front of the shards: memory that holds pairs of code and long address, such as Redis. A memory lookup is far faster and cheaper than a disk read.

A redirect server asks the cache first. On a hit, it answers from memory. On a miss, it reads the row from the code's shard, then fills the cache so the next open is a hit. {{fig:cache-hit}} shows both.

{{figure: cache-hit}}

Each entry lives a day, say, and a full cache drops the entries used least recently.

We assume the {{hot_links}} opened most take most of the opens, so those are the links to keep.

At {{cache_entry_bytes}} an entry, they need {{cache_size}}.

That fits in one machine's memory, but the load doesn't. One cache node answers {{cache_node_ops}} at most, far short of the peak. So the cache is spread over nodes by code, like the shards, and each code lives on one node.

{{figure: cache-nodes}}

| Option | Verdict |
|---|---|
| Read the shards for every open, and add copies as opens grow | The copies keep up, but every open still waits on a disk |
| A cache in front of the shards | Our pick |

The catch: a copy in the cache doesn't change when its row does. Rows almost never change, but a delete does change one. Hold that thought for step 8.

Opens are fast now. Next, Maya's count.

## Step 7: Count opens without slowing them {#count-events}

Maya's stats need every open counted, and no open may wait for it.

> Think first: Every open should count, but no open may wait for its count. How?

Answer first, count later. After a redirect server answers, it puts an event on a **message queue**, such as Kafka. A message queue is a list of messages that one part writes and another reads later, at its own pace. Each event holds the code, the time and an event id.

A counter worker reads the queue. It adds up opens per code per day in memory, and writes the totals to a stats table every few seconds. Maya's stats page reads that table. Like her other owner requests, it goes through a create server.

{{figure: count-path}}

{{fig:count-path}} shows Leo getting his answer before his event is even on the queue. Opens answered from the cache count too: the event comes from the redirect server, not from the shard.

| Option | Verdict |
|---|---|
| Add one to a count in the link's row on every open | A write inside every open, {{peak_read_qps}} at peak, so a slow store slows every redirect |
| Read the servers' logs overnight | Adds nothing to an open, but the counts are a day late |
| Put an event on a queue, and add up later | Our pick |

What it costs: counts lag a few seconds. And a queue may hand over the same event twice, so the counter drops repeats by event id. Go deeper covers that.

Now Maya deletes her link. Leo's Tuesday tap reaches us, but the cache still holds her code.

## Step 8: Delete a link everywhere {#delete-link}

Maya deletes her link at 21:00. The delete reaches her row on the shard, but the cache still sends her code to the menu until the entry runs out.

> Think first: Maya deletes her link. What must happen in the cache, and why isn't clearing the entry enough?

First, the row. A delete marks it deleted and keeps it, so the code is never handed out again. Otherwise a stranger could draw sato0dN, and Maya's old flyers would lead to their page.

The obvious next move is to clear the cache entry too. {{fig:delete-race}} shows why that falls short.

{{figure: delete-race@race}}

At 21:00:00.000, a slow open misses on Maya's code and reads her row. At .010, the delete marks the row and clears the cache. At .020, the slow open writes what it read into the cache, and Maya's link works again until the entry runs out.

So the delete writes a gone marker into the cache, where the entry was. This marker is a **tombstone**.

One more rule covers refills. A refill after a miss writes only where nothing is, using the cache's set-if-empty write, so it can never cover the marker.

{{figure: delete-race@marker}}

A redirect that finds the marker answers 410 Gone. The marker lives as long as an entry. After that, a miss reads the deleted row and writes the marker again.

So on Tuesday, Leo gets 410 Gone. A 410 isn't a redirect, so no open event is sent, and Maya's count stays where it was.

{{figure: leo-week@gone}}

| Option | Verdict |
|---|---|
| Clear the cache entry | Breaks: an open that read the row just before the delete refills the entry just after it |
| Leave the entry to run out | A deleted link keeps working for the rest of the entry's lifetime |
| Write a marker that refills can't cover | Our pick |

The price is small: markers take a little cache memory, and deleted rows stay on the shards.

The cache treats every code alike. One code far busier than the rest breaks that.

## Step 9: Survive a viral link {#hot-link}

A chef with millions of followers shares Maya's link, and it gets {{viral_qps}}. Her code lives on one cache node, sized for {{node_budget}} across all its codes.

> Think first: Maya's code gets {{viral_qps}}, all on one cache node. What do we do?

{{fig:viral}} draws the crowd against one node, to scale. No node can answer that many, however it's sized. Maya's code is now a **hot key**: one key that sends its machine more than it can take.

{{figure: viral@rates}}

More nodes won't help: her code still lives on one.

We could copy a busy code onto several. But we'd have to spot which codes are hot and move copies as that changes, and a delete would have to reach every copy.

A different route: give each redirect server a small local cache of its own. It keeps each answer for {{near_ttl}}, and drops the least used when it's full. Only a busy code is asked for again that soon, so busy codes are what it holds, and most of the chef's crowd is answered from the server's own memory.

{{figure: near-cache}}

The cache node now sees about one read of Maya's code per redirect server, every {{near_ttl}}, because on each server the misses for one code wait for a single read. Go deeper names this.

With the servers for the peak and for the crowd, that's about {{near_reads}}, as {{fig:viral}} shows. Redirect servers share nothing, so we add more as the crowd grows. And every open still puts its event on the queue, so Maya's count stays right.

{{figure: viral}}

We give up some delete freshness for this. The local caches never see the tombstone, so a deleted link can still redirect from one of them for up to {{near_ttl}}.

## The final design {#final}

{{figure: map}}

Three flows run through it. The first is Maya making a link.

{{figure: flow-create}}

The second is Leo opening it. The answer goes back before the event is counted.

{{figure: flow-open}}

The third is Maya deleting it. After it, Leo's next open gets 410 Gone.

{{figure: flow-delete}}

Last, what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: picking codes, the redirect, the cache and counting. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: links a day, opens per link, lifetime, deletes and counts |
| 5 | Steps 1 to 3: one table, short codes, shards by code |
| 10 | Step 4: picking codes on many servers, with the options compared |
| 15 | Steps 5 to 7: the redirect, the cache, counting off the request path |
| 10 | Steps 8 and 9: deleting everywhere, and a viral link |

Don't open with arithmetic. Say the sizes from the scope, then do each sum when it decides something: the code's length, the storage, the opens at peak, and the viral link against one node.

Expect a push on one of these. Each is answered under Go deeper.

- How many servers and cache nodes, and what gives way first?
- You need more shards. What moves?
- The leader of a shard dies right after a create. Can a code point to two addresses?
- A create's answer is lost, and the browser sends it again. Does Maya get two links?
- The cache restarts at the busiest hour. What happens in the first second?
- How do you count each open exactly once?
- Someone scans random codes. What do they find, and how do you stop them?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server and one table, and met each need in turn. Each fix sits on the final map.

1. One table: a row per link, its number as the code, and a redirect to open it.
2. Short codes: base 62.
3. Years of links: shards, split by code.
4. Codes on many servers: random, inserted only if free.
5. Counting and deleting: a 302, so every open reaches us.
6. Opens at peak: a cache, spread over nodes by code.
7. Counts that never slow an open: events on a queue, added up later.
8. A delete that sticks: a tombstone in the cache.
9. A viral link: a small local cache in each redirect server.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Sizing it, and what breaks first {#sizing}

Size each part for the peak, and run it at half of what it can take, so a dead machine or a burst has room. One redirect server answers {{server_reads}} at most, so the peak needs {{redirect_servers}}.

The cache needs {{cache_nodes}} for the same peak.

The viral link alone needs about {{viral_servers}} more redirect servers. New ones take about a minute to start, each with an empty local cache. Until then, the running servers carry the crowd in the room that half load leaves.

Writes are small. New links come at about {{write_qps}}, which a handful of shards take easily. The shards are sized by their disks, for {{stored_bytes}} over the years.

The stats table keeps a row of a code, a day and a count, tens of bytes, for each code and day with opens. At worst every open falls on its own day, which is {{stats_rows}}. So it shards by code like the links, and old days roll up into one row a month.

{{fig:breaks-first}} lists what gives way first as opens grow, how you'd see it coming, and what you'd do.

{{figure: breaks-first}}

### The store, and adding shards {#store-choice}

Every open is a lookup by one key, the code. A key-value store, which only saves and fetches values by a key, fits that well.

A SQL database works too. The code is its primary key, a column that holds each value once, so "insert if free" is an insert that a taken code refuses. Pick the one your team runs well.

Shards fill up, so one day you add more. Picture four, and a fifth that joins. The shard is the code's hash mod the shard count, so most codes move. {{fig:store-growth}} shows six codes: five of them change shards.

{{figure: store-growth}}

**Consistent hashing** fixes that. Lay the hash values round a ring. Each shard takes many places on it, and a code belongs to the next place clockwise from its hash.

A new shard takes over only the codes just before its places, about a fifth of them here. In the figure, one code of six moves.

Another way: the hash picks one of thousands of small, fixed shards, and each machine holds many. To grow, you give new machines some of the small shards, whole, so no code changes its small shard.

Whichever you pick, creates go on while rows move. A range of codes is copied first, then handed over at once, and until then creates for it go to the old machine. So a code is never inserted on two machines.

Each shard keeps three copies. One, the leader, takes every write, and the others copy it. A create is confirmed only once two of the three copies hold it. So a dead leader never loses a link, and its code can't be drawn again.

Reads from the other copies may lag a moment, so a link opened just after it's made may miss on one. A redirect that finds no row asks the leader before it answers 404, not found.

If a whole shard is down, creates go on: a code drawn for that shard fails to insert, so the server draws another, which almost surely lands elsewhere. Opens of codes on that shard fail, unless the cache holds them.

### A create sent twice {#create-twice}

Maya's browser sends a create. The link is made, but the answer is lost on the way back, so the browser sends it again, and Maya gets two links. To prevent that, each create carries an **idempotency key**: an id the browser makes once, and sends with every retry of that create. It names one create, not one link.

The create server makes two writes, and each only adds what isn't there. First it saves the key with a freshly drawn code, only if the key is new. A retry finds the key already saved, and gets the same code back.

Then it inserts the link row on the code's shard, with the key inside the row, only if the code is free. If that's refused, the server reads the row that holds the code.

If the row carries our key, the link was already made, so the server answers with it. If it carries another key, someone else took the code first, so the server draws again and saves the new code with the key.

{{figure: create-twice}}

This holds if the first try died between the two writes: the retry gets the saved code, and writes the row itself. It holds if two copies of one create arrive at once, too. Both get one code, one insert wins, and the other finds its own key in the row. Keys are kept a day, which covers any retry.

### The cache restarts at peak {#cold-cache}

A cache restart at the busiest hour turns every open into a miss. Up to {{peak_read_qps}} would hit the shards at once.

Three things keep the shards alive. First, **request coalescing**: on one redirect server, misses for the same code wait for a single read. So a popular code costs at most one read per server, as {{fig:cold-cache}} shows.

{{figure: cold-cache}}

Second, warm the cache before it takes traffic, by loading the codes opened most yesterday from the stats table. Restart nodes one at a time, so only a share of the cache is cold. Third, cap the reads each shard takes, and answer the rest with a short retry, so the shards bend instead of falling over.

### Counting each open once {#count-once}

A queue may hand the counter the same event twice, after a restart or a timeout. Each event carries its id, so the counter remembers the ids it has seen for a few minutes, and drops repeats. That only works if both copies reach the same counter, so the queue is split into parts by code, and each counter reads its own.

{{figure: count-once}}

The counter saves each batch of totals with how far it has read, in one transaction: a group of writes that all happen, or none do. After a crash, it restarts from the saved point, so nothing is added twice.

If the queue is down, redirect servers keep answering. They hold events briefly, then drop them: losing a count beats slowing an open.

The queue's events also land in cheap files. A nightly job recounts each day from them, by event id, and corrects the stats table. So the counts are exact for every event that reached the queue. Events dropped while it was down stay lost.

Not every open is a person. Chat apps fetch links to preview them, and bots fetch them too. A HEAD request asks only for the reply's headers. The redirect server answers all of these, but sends no event for HEAD requests or known bots.

### Custom codes and expiry dates {#aliases-expiry}

An owner may ask for their own code, such as maya-winter. It goes through insert-if-free like any other code, so a taken one is refused. Keep a list of reserved words, such as the paths of our own pages, and refuse those too.

An expiry date is one more column on the row. A redirect past it answers 410, like a delete, and the cache entry's lifetime never runs past it. A cleanup job marks expired rows later, and never frees their codes, for the same reason a delete doesn't.

### Several regions {#regions}

A region is a group of data centres in one part of the world. Opens should be answered near the reader, so each region has its own redirect servers, cache and shard copies, and answers its own opens without asking another.

Creates may start in any region. Each insert still goes to the leader of the code's shard, wherever it lives, so insert-if-free holds. That makes a create a little slower, which is fine for something done once.

A delete must reach every region's cache, and unlike a count, it can't be dropped. So the delete writes a note to an outbox table on the shard, in the same transaction that marks the row. A relay reads the outbox and sends the delete to each region until that region has written its tombstone.

Meanwhile a far region may still send Leo to the menu, for the seconds the relay takes. That gap is like the local caches' {{near_ttl}}.

### Abuse and scanning {#abuse}

A scanner guessing random codes hits a real link {{fill_share}} of the time, by the last year. So a private page should never rely on its code staying secret.

Slow scanners down with **rate limiting**: cap how many links one source may make, and how many codes it may open, a minute. The cap sits in front of everything else, since each unknown code costs a read at the shard's leader before the 404, and a scan multiplies that read.

Remember unknown codes in the cache too, so a repeated guess stops there. Keep that not-found marker a few seconds only, because the code may be made a moment later. A create writes its new entry over whatever is there, unlike a refill, so a not-found marker never hides a new link.

Watch for a rise in opens of unknown codes, which is what a scan looks like. Check destinations when a link is made, against lists of known bad sites. A link that turns bad later can be deleted like any other.
