## The question {#question}

Engineer a component that spreads keys across a changing group of cache servers, so each key always lands on the same server. Servers join at busy hours and fail now and then. Each change should move only a small share of keys.

Many services use it, for millions of lookups a second. How is a key mapped, how does the mapping change, how is load kept even, and how is it tested?

{{figure: question}}

A cache is a fleet of servers that keep values in memory, so most reads never reach the database. Pennant, a big online shop, keeps every shopper's cart in one.

Mira shops there. Every page Mira opens reads the cart under the key `cart:mira`, a name that says what the value is. We follow that key through the whole design.

Here's one problem to keep in mind. Say a new server takes only the keys it must, about one in a hundred.

Those keys still start empty on it. So each first read misses, finding nothing, and falls through to the database. {{fig:join-misses}} puts those reads beside what the database has to spare. Step 6 answers it.

{{figure: join-misses@question}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many lookups, and from how many callers? | About {{lookups}} at peak, the busiest moment, from about {{clients}}. Every cache request starts with one. |
| How many servers, and how often does that change? | About {{servers}} today. We add {{batch}} or so at the start of a busy hour, and take them out after it. A server also dies now and then. |
| Are the servers all the same size? | Mostly. Newer ones have twice the memory, and serve twice the reads. |
| What if a key lands on a server that doesn't have it? | That's a miss. The caller reads the database, which has only about {{db_spare}} to spare. |
| Does this component copy values between servers? | No. The cache layer stores and copies values, {{copies}} for each key, and expires any value after {{ttl_min}}. You decide which servers, and tell it when that changes. You may ask it for conditional writes and delete markers. |
| Which languages are the callers written in? | Several. Services in at least four languages read and write the same keys. |
| Are some keys read far more than others? | Yes. One key can be read at {{popular_reads}}. A server serves about {{server_reads}} with room to spare. |

A caller is one running copy of a service, such as the cart service on one machine. So we're building a small library that every caller runs, and the few services that keep it up to date. It must:

- map a key to its server, and to the servers that hold its copies, with the same answer in every caller;
- let servers join, leave and die, moving only the keys that must move;
- give each server a share of keys in line with its size;
- behave the same in every language and on every run, and prove it with tests.

It should take {{lookups}} with no network call per lookup. A join should move about one key in a hundred. Every caller should reach a new list within seconds. The database should never get more than it has to spare.

We're not building how values are stored, copied, evicted to make room, or expired after a set time: the cache layer does that. One placement per region can come later.

## The numbers that matter {#numbers}

Four numbers decide most of this design.

- {{lookups}}: too many for a network call each, so the lookup runs in memory inside each caller.
- {{servers}}: how many keys one join moves, and what it would cost to score every server, hashing the key with each one, on every lookup.
- {{db_spare}}: so a change can't just switch servers. The keys that move must be warmed, filled with their values, from somewhere else.
- {{server_reads}} for one server, against {{lost_reads}} each gets on average: the spare each has, and so whether one popular key fits.

## Step 1: Send each key to the same server {#one-server}

Mira's cart must live on one server, and every caller must look for it there.

> Think first: Thousands of callers must each find Mira's cart on the same server. What is the least that does it?

| Option | Verdict |
|---|---|
| Ask a lookup service for every key | Works at a cost: a network call before every cache request, and a service that must answer {{lookups}} |
| Keep a table of every key and its server | Breaks: {{keys}}, too many for every caller to hold |
| Hash the key and take the remainder, in each caller | Our pick |

A **hash function** turns any bytes into a number that looks random, but is always the same for the same bytes. Say `cart:mira` hashes to 41. We have three servers, Ash, Birch and Cedar, numbered 0, 1 and 2.

Divide 41 by three and the remainder, what's left over, is 2. So the cart lives on Cedar, as {{fig:key-to-server}} shows.

{{figure: key-to-server}}

Every caller runs this in its own memory, inside a small library that ships with each service. So a lookup costs no network call. The caller then asks Cedar for the cart. On a miss, it reads the database and fills Cedar, writing the value there, so the next read is a hit.

For now, assume every caller hashes the same bytes the same way. Step 10 makes that true.

This costs one hash and one division per lookup. But every key's server depends on the number of servers, and that number changes every evening.

## Step 2: Move few keys when a server joins {#server-joins}

At the evening rush, a fourth server, Elm, joins. Every key's remainder is now taken by four.

> Think first: Elm joins. By remainder, nearly every key moves. How could a key's server depend on its neighbours instead of on the count?

{{fig:twelve-keys}} has twelve keys with hashes 0 to 11. A key keeps its server only if its remainder by three equals its remainder by four. Only keys 0, 1 and 2 do, so nine of twelve move. Mira's cart, at 41, moves from Cedar to Birch.

{{figure: twelve-keys}}

At our size, one join moves {{moved_mod}} of keys. Each moved key misses on its new server, and the database has only {{db_spare}} to spare. Adding servers in multiples doesn't save it: doubling still moves half the keys, and a death changes the count anyway.

So stop using the count. Hash the servers too, into the same range of numbers as the keys, and bend that range into a circle. A key's hash is its spot on the circle, and a server's hash is its spot.

A key belongs to the first server at or after its spot, going clockwise and wrapping past the top. This is **consistent hashing**, and the circle is called a hash ring.

Take a ring of a hundred spots, 0 to 99. Ash sits at 20, Birch at 55 and Cedar at 85. `cart:mira` hashes to 41, so it goes clockwise to Birch at 55.

Now Elm joins at 47. It takes the spots from 21 to 47, both ends in, and all of them came from Birch. `cart:mira` moves to Elm. No other server loses a key.

{{figure: mira-and-elm}}

Every other key keeps its server. So a join moves only the arc, the stretch of circle, just before the new server. With {{servers}}, that's about {{moved_ring}} of keys, as {{fig:join-moves}} shows.

{{figure: join-moves}}

| Option | Verdict |
|---|---|
| Remainder by the server count | Breaks: {{moved_mod}} of keys move on one join |
| Score every server for the key, and take the highest | Works at a cost: just as few keys move, for one hash per server on every lookup. That's {{scoring_cores}} across the callers, against {{fleet_cores}} for the ring, and it grows with every server |
| A hash ring | Our pick |

A lookup is now one hash and a binary search of the sorted spots, halving the list until it finds the first spot at or after the key.

The cost: each caller keeps the spots in memory, and rebuilds them when the servers change. And look at the arcs. With one spot per server, they're as uneven as random numbers make them.

## Step 3: Give every server a fair share {#fair-share}

After Elm joins, the four arcs are Ash 35, Elm 27, Birch 8 and Cedar 30, out of a hundred spots. A fair share is 25.

> Think first: Birch owns 8 of the hundred spots and Ash owns 35. How do we even that out, without moving more keys on a join?

{{figure: four-arcs}}

This isn't bad luck in a small example. Our four servers are only a sketch, so we built a real ring of {{servers}}, one spot each, and measured it. The busiest server got {{busiest_one}} a fair share: {{busiest_one_reads}}, against the {{server_reads}} it serves.

Placing servers evenly by hand doesn't last. The next join or death makes it uneven again.

So give each server many spots, {{points_per_server}} each. Each spot is the hash of the server's name and the spot's number. One of a server's many spots is called a **virtual node**.

{{figure: same-four}}

A server's share is now the sum of many small random arcs. Some come out long and some short, and they mostly cancel. The typical gap from a fair share is about {{spread_pct}}, and the busiest server gets {{busiest_many}} a fair share. {{fig:share-of-each}} shows our four servers both ways.

{{figure: share-of-each}}

Scoring every server, step 2's other option, is this even with no extra spots. Many spots are how the ring catches up.

They help when a server leaves, too. It hands its arcs to many servers, not to one neighbour.

Weights fit the same way. A server's weight multiplies its spots, and every caller reads the weights from the list.

A weight follows whatever runs out first. Our newer servers have twice the memory and twice the reads, so they take weight two. With twice the memory but the same reads, weight two would send them more reads than they can serve.

| Option | Verdict |
|---|---|
| One spot per server | Breaks: the busiest gets {{busiest_one_reads}}, more than it can serve |
| {{points_per_server}} each, times the weight | Our pick |
| Thousands of spots each | Works at a cost: nearly even, but more memory in every caller, and a slower rebuild on every change |

The price is {{ring_points}} in all, or {{ring_bytes}} in each caller, rebuilt in milliseconds when the servers change.

But every caller builds the ring from the list of servers. When Elm joins, how do {{clients}} learn the new list? And what if two hold different lists?

## Step 4: Agree on the list of servers {#same-list}

Elm joins. One caller has heard, and reads `cart:mira` from Elm. Another hasn't, and reads it from Birch.

For a few seconds that's tolerable, and later steps make both reads safe. A caller that stays wrong is not.

> Think first: Elm has joined. How does every caller learn that, and never end up halfway between two lists?

{{figure: two-callers@two-lists-held}}

Say changes go out as small edits: "Elm joined", then "Birch left". A caller that misses the first edit and gets the second holds only Ash and Cedar. That list never existed. Nothing tells the caller, so it stays wrong for as long as it runs.

{{figure: two-callers@missed-edit}}

So send whole lists. One membership service owns the list, and servers ask it to join or leave. Each change is a whole new list with the next number and a checksum.

A checksum is a short code worked out from the whole file, so a damaged file shows. Each list goes to a store of plain files that callers download. A whole, numbered list like this is a **snapshot**.

Each library looks for a new list every {{check_s}}. It checks the checksum, builds the new ring off to the side, and swaps it in one step. A lookup sees the old ring or the new one, never half of each. A library only ever moves to a higher number, and throws away a list that fails its checksum.

{{figure: new-list}}

| Option | Verdict |
|---|---|
| Send small edits | Breaks: one missed edit leaves a caller on a list that never existed |
| Ask the membership service on every lookup | Breaks: that's step 1's lookup service again, at {{lookups}} |
| Whole numbered lists, fetched and swapped at once | Our pick |

Whole lists are cheap: one is {{snapshot_bytes}}, so {{fanout_bytes}} when every caller fetches it.

Still, a dead server stays on every list until the next one arrives. Who reads its keys meanwhile?

## Step 5: Keep a dead server's keys readable {#server-dies}

Now Elm owns `cart:mira`, and Elm dies. Every read it answered, {{lost_reads}}, now misses and goes to the database, which has {{db_spare}} to spare.

> Think first: Elm dies. Which servers should already hold its keys, so nothing has to be copied first?

{{fig:elm-dies}} draws Elm's reads beside the database's spare.

{{figure: elm-dies}}

So keep each key on {{copies}}: the owner, and the next two different servers clockwise from the key's spot. Each extra copy is a **replica**, a copy of a key kept on another server. The cache layer makes the copies; the library says where they go.

The library finds them with a walk: it goes on clockwise, spot by spot, and skips any spot whose server is already chosen. A copy on the same machine is no copy. The three servers, owner first, are the key's answer, which is what a lookup returns.

In {{fig:walk-from-mira}}, the owner is Elm. The next spot is Elm again, so the walk skips it, and takes Birch and Cedar.

{{figure: walk-from-mira}}

Now the key point. The first copy, the first server after the owner, is exactly the server that owns the key once the owner leaves the list.

On our ring of a hundred spots, `cart:mira` at 41 belongs to Elm at 47. Without Elm, its first server clockwise is Birch at 55. Once the cache layer has copied the cart there, Birch already holds it.

So callers read the first copy, and the next list agrees with them.

1. A caller asks the owner. If it doesn't answer in {{timeout_ms}}, the caller reads the first copy.
2. After three timeouts in a row, the caller skips that server for {{skip_s}}, then tries one request. So most reads never wait out the timeout.
3. A health checker probes every server, sending it a tiny request each second, from two places. A server that misses three in a row, from both, is dead.
4. The membership service publishes a list without Elm. Every caller holds it about {{detect_s}} after the death.

{{figure: reads-after-death}}

Changes need a rule of their own. A change to Mira's cart goes to the database first, since it holds the truth. Then the caller deletes the old cart from the cache, so the next read fetches the new one.

A lost delete would leave the old cart showing. So the caller sends the delete to every server in the answer itself. It retries one that doesn't answer until it does, or a list drops it.

A caller can also crash right after the database write, and its retries die with it. So a small worker reads the database's change log, its record of every change in order, and sends the same deletes. The cache layer's expiry, {{ttl_min}}, is the last backstop.

| Option | Verdict |
|---|---|
| The next spots clockwise | Breaks: about {{same_server_pct}} of keys get a copy on their own owner, {{same_server_keys}}, and nothing says so |
| A second ring just for copies | Breaks: a copy can land on the owner, and the next owner may hold no copy |
| The next different servers clockwise | Our pick |

A dead server's keys have one copy fewer until the cache layer copies them to a new third server.

A fill just before a death may not have reached the copies yet. The next read then just goes to the database. A caller that can still reach a half-dead owner may read the old cart until the next list drops it.

A death leaves copies that hold the key. A planned join is the problem from the start: Elm is alive, owns the key, and starts empty.

## Step 6: Add servers without a burst of misses {#cold-keys}

Elm joins with nothing in it. The keys it takes are read at {{moved_reads}}, and every first read misses. That's {{cold_over_spare}} the {{db_spare}} the database has to spare.

> Think first: Elm takes about a hundredth of the keys, and every one starts empty. Where else is the value?

The old owner still has the values, and the walk already names it. Elm took its arc from Birch, so the next different server after Elm is Birch. After one join, the old owner is the first copy, just as after a death.

So on a miss at the owner, the caller reads the old owner before the database, then fills the owner. The first read of `cart:mira` misses on Elm, reads Birch, and fills Elm. Every read after that is a hit, as {{fig:first-read}} shows.

{{figure: first-read}}

A batch breaks that shortcut. When {{batch}} join at once, two new servers can land between a key and its old owner. Then the first copy is new and empty too, and a third new one pushes the old owner out of the answer.

So each list also carries the earlier lists from the last {{window_min}}, with their times. From them, every library works out a moved key's old owner, even one started a second ago. The answer names that server on its own, and a miss reads it.

For the window, deletes also go to every server that held the key in one of those lists. When the window ends, each server drops the keys the newest list no longer places on it. Cache servers run the library too, so each can tell.

Otherwise Ash, pushed out of `cart:mira`'s answer by Elm's join, would miss Mira's next delete. When Elm left, Ash would be back in the answer, with the old cart.

A planned removal runs the other way. The leaving server is marked **draining**: out of the walk, so it takes no new keys, but still named as an old owner for the window.

| Option | Verdict |
|---|---|
| Switch at once | Breaks: {{cold_over_spare}} the database's spare, for the first minutes |
| Add Elm's spots a few at a time, waiting for each group to warm | Works at a cost: one server takes {{ramp_steps}} and fits, but a batch takes {{batch_ramp_steps}} |
| Copy all of Elm's keys before it takes reads | Works at a cost: the cache layer must scan for every key in each arc, while a read on a miss copies only what is read |
| Read the old owner on a miss | Our pick |

The old owners carry the moved keys' first reads. When {{batch}} join at once, that's {{fallback_per_server}} extra on each old owner. Each has {{server_spare}} spare, so it fits, as {{fig:join-misses}} shows.

{{figure: join-misses@cold-keys}}

Reads are now right. But Mira changes the cart while it moves, and a fill from Birch can land after the change.

## Step 7: Keep a change from losing to a fill {#stale-write}

Mira's cart holds a lamp. A caller misses `cart:mira` on Elm, and reads the cart from Birch, lamp included.

Mira removes the lamp. The database changes, and Elm, Birch and Cedar each get a delete. Then the caller's fill reaches Elm.

> Think first: A fill from Birch and Mira's change race to Elm. How does Elm know which one is newer?

{{figure: stale-fill@race}}

Elm now holds the old cart, and Mira sees the lamp come back. This is a race: two actions on one key, whose result depends on which lands first. The delete came first, so deleting alone can't stop a fill that's already on its way.

An add-if-absent fill, one that writes only when the key is missing, fails too. Right after the delete the key is missing, so the late fill gets in.

So number every value. The cart's row in the database has a version that goes up by one on each change, and every fill carries it. A delete carries the row's new version, and leaves a **tombstone**: a small marker with that version, kept for {{window_min}}. A server refuses a fill older than the version it holds, or older than its tombstone.

Say `cart:mira` is at version 8, with the lamp. A caller reads version 8 from Birch. Mira's change makes the row version 9, and Elm keeps a tombstone for 9.

The fill of version 8 reaches Elm and is refused. The next read misses, finds version 9 in the database, and fills Elm with it.

{{figure: stale-fill@late-fill}}

The check and the write are one step on the server: a conditional write, which lands only if its check passes. The cache layer offers it. A read, then a write, would leave room for the same race. This rule also closes the everyday race of a read and a change on one server, moved key or not.

The cache layer's own copying runs later than the write, so an old copy can reach Birch after the delete. Copies pass the same check, and no tombstone is evicted before its {{window_min}} are up.

The cost: every value carries a version, and every server keeps tombstones for {{window_min}}.

Yet the rule needs every writer to know that Elm exists. A caller still on the old list doesn't, so its delete never reaches Elm.

## Step 8: Tell every writer before a key moves {#late-caller}

A caller still on the old list has never heard of Elm. Mira removes the lamp through it, so its deletes go to Birch, Cedar and Ash, and none to Elm. A caller on the new list reads Elm, which was filled with the old cart, and shows the lamp.

> Think first: A caller on the old list sends Mira's deletes everywhere but Elm. How do we make sure no caller does that once anyone reads Elm?

Waiting a minute after publishing, and hoping, doesn't do it. A caller frozen by a long pause can be minutes behind, and nothing says when everyone has switched. Pushing lists to callers makes them switch sooner, but still not at one moment.

So a join takes two lists.

1. The first list names Elm as joining. Callers send Elm their deletes, but still read and fill Birch.
2. Each library reports the number of the list it holds, each time it looks. That's {{report_rate}} on the membership service.
3. The service waits until every caller heard from in the last {{stale_s}} holds the joining list, and at least that long since it went out.
4. Then it publishes the second list, which makes Elm the owner.

{{figure: join-timeline}}

By the time anyone reads or fills Elm, every caller the service has heard from sends it deletes.

One caller stuck on an old list, but still reporting, would stall every join. So the service raises an alarm that names it. A caller that has stopped taking changes no longer counts.

That leaves a caller the service hasn't heard from, one that can't reach the store of lists. Its deletes still go to the old servers.

Since cache servers run the library, each puts its list's number on every reply. A library that sees a newer number fetches that list at once, and resends its latest deletes to the new answer. Only then does the change count as done.

If it can't fetch, it keeps the delete pending, reports a failure, and its service stops taking changes until it can. A load balancer, which spreads requests over a service's copies, sends them to the others.

Stopping every caller that can't fetch, behind or not, would be worse. If the store were out, every caller would turn to the database at once.

A planned removal takes two lists the same way. The first marks the server leaving: reads don't change, but deletes also go to the servers that will take its keys. The second marks it draining, as in step 6, and after the window it's gone.

Either way, a change takes two rounds of lists, at least {{stale_s}} longer.

Keys are now placed fairly and moved safely. But a fair share of keys is not a fair share of reads.

## Step 9: Survive one very popular key {#popular-key}

A lamp goes on flash sale, and everyone reads its page. Its key, `item:lamp`, is read at {{popular_reads}}.

> Think first: item:lamp is read at {{popular_reads}}. One server has {{server_spare}} spare. What can placement do about it?

At average load each server gets {{lost_reads}} and serves {{server_reads}}, so it has {{server_spare}} spare. The lamp needs {{hot_over_copies}} the spare of all {{copies}} that hold it, as {{fig:lamp-load}} shows.

{{figure: lamp-load@load}}

`item:lamp` is a **hot key**: one key read far more than one server can serve. Placement decides where a key lives, not how often it's read.

So the layer above placement must fix it. Each caller counts its own reads of each key. A key it reads often in the last second goes into its own memory, for {{local_s}}. The servers then see one read from each caller each time its copy runs out: about {{hot_after_local}}.

{{figure: lamp-in-callers}}

{{figure: lamp-load@kept}}

| Option | Verdict |
|---|---|
| More spots or more weight for the lamp's server | Breaks: the lamp is one key, so it still lives on one spot |
| Read the lamp from all its copies | Breaks: {{hot_over_copies}} the spare of all {{copies}} |
| Extra read copies further along the walk | Works at a cost: it needs the spare of {{hot_servers}}, and each delete must reach all of them |
| Each caller keeps the hot key for a moment | Our pick |

The trade: a caller can show a value up to {{local_s}} old. A lamp's price that's a second old is fine. Mira's cart is never that hot, so it's never kept this way.

A hot key that can't be stale falls back on extra read copies along the walk. Each caller only sees its own reads, so the published list names these keys. Then every writer sends their deletes to the extra copies too.

Everything so far assumes every caller turns `cart:mira` into the same bytes, and the same number. Do they?

## Step 10: Give the same answer in every language {#every-language}

The cart service writes `cart:mira` as UTF-8, a standard way to write text as bytes. The checkout service, in another language, hashes it as UTF-16, another such way. The bytes differ, so the hash and the server differ. Nothing errors: the checkout service just misses, and its deletes reach the wrong server.

> Think first: Two services in two languages look up cart:mira and get different servers. How do we make that impossible, and prove it?

{{figure: two-encodings}}

Pin everything a lookup depends on.

- A key's bytes: its kind, a colon and its id, as UTF-8.
- The hash: one named 64-bit hash with a fixed seed, the starting value it mixes in. Never a language's own string hash, which differs between languages, and in some between runs.
- The order: hashes compare as unsigned numbers. Some languages read 64-bit numbers as signed by default, which puts half the spots out of order.
- A spot: the server's fixed name, a separator and the spot's number in decimal, hashed the same way. Not its address, or a server that moves to a new address would move all its keys.
- A weight: a server takes its weight times {{points_per_server}}, rounded down, numbered from zero.
- A tie: two spots with one hash go by server name.

Then prove it. Every library must match one shared file of fixed keys, lists and right answers, as part of its build, the step that compiles and tests it. Each case in it is a **test vector**: a fixed input with its known right answer.

Beside it, each library runs the same checks on random lists, as {{fig:language-tests}} lists. A join moves keys only to the new server, about {{moved_ring}} of them. The busiest share stays under a set limit.

The servers of an answer are always different. The order a list is written in changes nothing. And the stale-fill and old-list races, replayed, end with the new cart.

{{figure: language-tests}}

| Option | Verdict |
|---|---|
| Each library tested with its own tests | Breaks: two libraries that disagree each pass their own, and nothing errors in production |
| One shared file every library must match | Our pick |

What it costs: every rule is frozen. Changing the hash moves nearly every key, so it's a planned move with a new list format, never a setting.

## The final design {#final}

Here's the whole component.

{{figure: map}}

Two flows run through it. The first is one lookup, end to end.

{{figure: flow-lookup}}

1. Mira opens the cart page, and the cart service asks its library where `cart:mira` lives.
2. The library writes the key as UTF-8 bytes, and hashes them with the pinned hash and seed.
3. A binary search finds the first spot at or after the key, and the walk goes on to two more different servers.
4. It returns the three servers in order, the owner first, with the number of its list.
5. The service asks the owner, Elm. If Elm doesn't answer in {{timeout_ms}}, it asks Birch.
6. A hit. The lookup itself never left the service's memory.

The second is a server joining at the evening rush.

{{figure: flow-join}}

1. Elm passes its health checks for a full minute, and asks to join.
2. The membership service publishes the next list, with Elm joining.
3. Within {{check_s}}, each library fetches it, checks it and swaps it in. Its deletes now reach Elm too.
4. Each library reports the number of the list it holds.
5. Once every caller it hears from holds the joining list, and {{stale_s}} have passed, the service publishes the list that makes Elm the owner.
6. The first read of `cart:mira` misses on Elm. The caller reads Birch, the old owner, and fills Elm with the cart and its version.
7. Every read after that is a hit on Elm. Birch stays the first copy.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: why the remainder breaks, the ring and its spots, the copies, and moving keys safely. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: lookups, servers, how they change, the database's spare |
| 10 | Steps 1 to 3: hash and remainder, the ring, many spots |
| 10 | Steps 4 and 5: one list for every caller, copies and a dead server |
| 12 | Steps 6 to 8: warming moved keys, versions, two lists |
| 8 | Steps 9 and 10: a very popular key, and tests across languages |

Don't open with arithmetic. Do each sum where it decides something: a join's moved reads against the database, a dead server's reads, and the popular key against its servers' spare.

Expect a push on one of these. Each is answered under Go deeper.

- Why a ring, and not scoring every server or numbered buckets?
- How many spots, and how uneven can it get?
- Should copies sit on different racks?
- What stops a bad list from moving every key?
- What if the membership service is down?
- A server comes back after it was cut off. What does it hold?
- Why not cap each server's load?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one line of code, and let each change of servers break it. Each fix lives somewhere on the final map.

1. One lookup in memory: hash the key, and take the remainder.
2. A join moved nearly every key: a ring, where a join takes one arc.
3. Uneven arcs: many spots per server, times its weight.
4. Callers on different lists: whole numbered lists, swapped at once.
5. A dead server: copies on the next different servers, which the next list makes owners.
6. A cold join: read the old owner on a miss, then fill.
7. A fill racing a change: versions, and markers that deletes leave.
8. A caller that hasn't heard: two lists, and replies stamped with a list number.
9. A very popular key: each caller keeps it for a moment.
10. Different bytes: pinned rules, and one shared file of tests.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Other ways to place keys {#other-ways}

{{figure: placement-options}}

**Rendezvous hashing** scores every server for a key, by hashing the key with each server's name, and takes the highest. A join moves only the keys the new server wins, the same {{moved_ring}}, and weights fit in. Its shares are also far more even than the ring's, with no extra spots.

But each lookup costs one hash per server: {{scoring_cores}} across the callers, against {{fleet_cores}} for the ring. At {{servers}} that's fine, and it's a fair pick. It grows with every server, though, and the ring's arcs also say which keys moved.

Numbered buckets map a key to one of a numbered set with a short loop and no memory, and move the fewest keys possible. But they can only add or drop the last bucket. Our servers die anywhere, so something would have to renumber them.

A table of fixed slots hashes keys into many thousands of slots, and keeps a table of which server owns each slot. You choose exactly which slots move. But every caller must hold the same table, which is step 4 again.

### How many spots each server takes {#how-many-spots}

We built the ring with {{servers}} and the pinned hash, and measured the busiest share against a fair one, for different spot counts.

{{figure: busiest-server}}

One spot gives {{busiest_one}}. With {{points_per_server}} it's {{busiest_many}}, or {{busiest_many_reads}}, under the {{server_reads}} a server serves. The typical gap shrinks with the square root of the spots, so four times the spots only halves it. Past a few hundred, more spots cost memory and rebuild time in every caller, and buy little.

Spots set a server's share of reads and of memory together, so one weight can't follow both. A server with more memory but no more reads belongs in a pool of its own.

### Copies on different racks {#racks}

A rack is a frame of servers that share power and a network switch, so they can fail together. If all three copies sit on one rack, one fault loses them all.

So the walk adds a rule for the second copy, the third server in the answer: skip a server on a rack the owner or first copy uses. The first copy is still the next different server, whatever its rack, because it must be the next owner.

In {{fig:rack-walk}}, Elm and Birch are on the north rack. For the second copy, the walk skips Ash, also north, and takes Cedar on the south rack.

{{figure: rack-walk}}

With fewer racks than copies, the walk takes the next different server on any rack.

### Guarding the list {#list-guard}

A bad list could move every key at once: a typo in one name changes all its spots. So the membership service builds the ring from the old list and from the new one. It refuses to publish a list that moves more than a set share of keys, unless an operator, the engineer on call, says so.

A rollback is a new list, with the next number and the old contents. Libraries only move up, so an old number would be ignored.

Only one copy of the membership service writes at a time. Each list is written only if its number is new, so two writers can't both publish one number.

Two changes inside one window are fine. Each list carries every earlier list of the last {{window_min}}, so a key that moved twice can still be read from where it was.

### When the membership service is down {#membership-down}

Callers keep the last list, and still switch to copies on their own: timeouts and skipped servers don't need the service. Nothing joins or leaves until it's back, which is safe.

A server that flaps, dying and coming back every few seconds, would change the ring each time. So a server must pass its health checks for a full minute before it may join, and a death needs {{misses}} missed in a row.

A caller that stops updating is step 8's case: it keeps going until a reply shows a newer list it can't fetch.

### A server that comes back {#server-returns}

Say Elm is cut off by a network fault, and the next list drops it. Birch becomes the owner of `cart:mira`, and Mira changes the cart while Elm is away. When Elm comes back, it still holds the old cart. If it rejoined with its values, a reader would get the old cart, and no delete would come to fix it.

So a server that was dropped empties itself, and joins as new. Its keys warm the way any join's do, from the old owners. A server knows it was dropped because its name is gone from the list.

### Capping each server's load {#bounded-load}

**Bounded loads** cap each server at a little over its fair share, and send the overflow to the next server clockwise. That evens out load, even on a busy arc.

But it needs everyone to agree on each server's load, right now. Our callers each see only their own requests, so two would spill different keys and break step 4's rule of one answer for all. It suits a single balancer that sees every request. Here, many spots and step 9 do the job.

### Changing the hash {#change-hash}

Moving every key at once would not work. Nearly every read would miss, then read its old owner: up to {{lost_reads}} extra on each server, against {{server_spare}} spare. And keys nobody read in the window would start empty after it.

1. Ship libraries that know both hashes, and a list format that says which one applies to which keys.
2. At a quiet hour, publish a list that moves one slice of keys to the new hash. Keep each slice small enough for the old owners' spare.
3. Move each slice through the two lists, like a join, and wait out the window before the next slice.
