## The question {#question}

Design a content delivery network. It's a fleet of servers around the world that keep copies of other companies' images, pages and video, and send them from near each viewer. A viewer should get a file in well under a second, even when the publisher's own copy is on another continent.

Publishers change files often. A file withdrawn for legal reasons must stop being sent everywhere, fast. And the network must keep serving when a whole region loses power.

{{figure: question}}

We'll follow one viewer. Mira, in Lisbon, opens Larkspur's page for a red shoe. Larkspur is a shoe shop whose own server sits in Oregon. That evening Fernway, a streaming service, releases a series called Harbour Lights, and Mira starts episode one.

Here's one problem to keep in mind. A court orders Fernway to withdraw episode three. We accept the order just as Lisbon loses its link to our control service, where publishers send their orders. The link stays down for two minutes, as {{fig:cutoff}} shows.

What is Lisbon sending a minute later? Step 9 answers it.

{{figure: cutoff@link-down}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What is served, and how much? | Images, web pages and video for many publishers. At peak, the busiest hour, {{web_rps}} for images and pages, averaging {{web_bytes}}, and {{viewers}} watching video. |
| How is video sent? | As small files of {{clip_s}} of video each, asked for one after another. A viewer needs about {{viewer_bytes}}. |
| Is anything private, or different for each viewer? | Treat everything as public. Logged-in pages stay with the publisher. |
| When a publisher changes a file, how soon must viewers see it? | A page may be a minute old. A replaced photo or video shouldn't be served in its old form for long either. |
| And a file withdrawn for legal reasons? | No server may send it more than {{takedown_s}} after we accept the order. That's a promise, not a target. |
| What does losing a region look like? | Every server in one metro area goes dark at once. Viewers there keep watching, maybe after a short pause. |
| How fast must a file arrive? | The first byte in tens of milliseconds when a copy is near, and a whole image well under a second when it isn't. |
| Where are our servers? | Assume {{regions}}, each a metro area. A server's link, its connection to the network, sends about {{node_link}}. |
| Who owns the origin? | The publisher. The origin is their own server, where each file really lives, often in one place and sized for their own needs. |

So each viewer goes to a nearby, healthy region with room, which asks the origin only when no copy nearby has it. A withdrawn file stops everywhere within {{takedown_s}}, and the publisher sees which regions are done. A dark region's viewers keep watching.

We're not building how publishers store files, how video is encoded, logged-in pages or billing. Nobody can recall bytes already in a browser or a player, so the promise covers what our servers send. Files for paying viewers and live events are left as variants to practise on your own.

## Step 1: Cache the publisher's files {#one-cache}

Viewers everywhere ask for Larkspur's files. Larkspur's server is sized for a shop, not for the world.

> Think first: Larkspur's server can't take the world's requests. What's the least we can put in front of it?

Put one cache in front of Larkspur's origin. A cache is a server that keeps a copy of each file it sends.

When a request comes in and the cache has a copy, that's a hit, and it answers at once. If not, that's a miss: it fetches the file from the origin, sends it on, and keeps a copy.

Each copy has a **time to live**: how long the cache may keep it before it must ask the origin again. The publisher sets it for each file. A page might live a minute, and a photo a year. {{fig:copy-life}} follows one copy of Larkspur's page.

{{figure: copy-life}}

Larkspur's server now sees only the misses. A bigger server would do less: every request would still reach it, and the next publisher would need one too.

The origin is safe. But Mira's request for shoe.jpg goes from Lisbon to the cache in Oregon, crossing an ocean and back several times before the first byte.

## Step 2: Answer from near the viewer {#edges-near}

The cache keeps Larkspur's server safe. Mira, though, is far from it.

> Think first: Mira waits {{far_first}} for the first byte of a photo from Oregon. Where should the answer come from?

> Know first: a round trip is a message there and its answer back. A browser opens an encrypted connection before it asks for anything. Set up the older way, which many browsers and servers still use, that takes {{trips}}. With the request itself, that's four round trips before the first byte.

Lisbon to Oregon is {{rtt_far}} a round trip. So Mira's first byte comes after {{far_first}}.

A server in Lisbon is {{rtt_near}} away, so the same four trips take {{near_first}}. {{fig:first-byte}} draws both to scale.

{{figure: first-byte}}

A faster link to Oregon wouldn't help. The round trips are set by distance, not by the link.

| Option | Verdict |
|---|---|
| One big cache near the origin | Breaks: Mira waits {{far_first}} for the first byte |
| Copy every file to every region ahead of time | Works at a cost: every region stores and pays for every file, most of which nobody near it watches |
| Servers in every region that fill on demand | Our pick |

So we put servers in every region, close to the viewers. An **edge server** is a cache in the viewer's own metro area. Mira's photo now comes from an edge in Lisbon.

Edges fill on demand. A file lands on an edge the first time a viewer there asks for it, not before. For now, say Mira's browser just reaches Lisbon; step 4 says how.

The price: each region misses on its own the first time. And a popular file now has a copy on every edge server that was asked for it, not one.

## Step 3: Size the fleet by bytes {#size-by-bytes}

With edges everywhere, how many do we need? Most requests are for images and pages, so it's tempting to count requests.

> Think first: What limits how many edge servers we need, requests or bytes?

Look at what one request carries. Video is played in pieces, each a **segment**: a small file of a few seconds of video, which the player asks for after the one before.

One segment is {{segment_bytes}}. An image or a page averages {{web_bytes}}.

So the picture flips. Images and pages are most of the requests, but video is most of the bytes: {{video_out}} against {{web_out}}. {{fig:bytes}} shows both shares.

{{figure: bytes}}

Count requests, and the fleet looks small. One server can read and answer {{cpu_rps}}, so {{total_rps}} would take {{req_servers}}.

But each would then have to send {{req_server_out}}, against a link of {{node_link}}. A request count says nothing about how full the link is.

So we size by bytes. We plan each server at {{target_use}} of its link, not full; step 10 shows what the room is for. That's {{planned_out}} a server.

Sending {{total_out}} then takes {{servers}}, about {{per_region}} in a region. Each one answers only {{server_rps}}, far below what it could read. Bytes decide, not requests.

But Mira's browser still knows only Larkspur's name.

## Step 4: Send each viewer to a good region {#steer}

Something must pick Lisbon for Mira. And on an evening when Lisbon is near the limit of its links, it must pick another region.

> Think first: Mira's browser knows only Larkspur's name. What decides which region answers her, and how fast can we change it?

> Know first: DNS turns a name into an address. A browser asks a resolver, a server that looks names up for it, often run by the viewer's internet provider. The resolver asks the name's own DNS server, keeps the answer for its time to live, and hands it to everyone who asks meanwhile.

| Option | Verdict |
|---|---|
| One address announced from every region, so the internet's routers pick one | Works at a cost: routes follow each network's own preferences, not the shortest delay, and can move viewers off a full region only crudely |
| A redirect from one central server | Works at a cost: every new viewer pays a far round trip first, and that one place sits in front of everything |
| A DNS that answers by measured delay, health and load | Our pick |

Larkspur points its name at our DNS. A **GeoDNS** answers each lookup with one region's address, picked for that viewer. We'll call ours the routing DNS. It runs on many servers in many regions.

It ranks regions by delay, measured from real viewers on the lookup's network. Distance on a map would mislead, because networks join cities unevenly.

It never hands out a region that fails its probes, the checks it runs on every region every few seconds. Nor one near the limit of its links. {{fig:lookup}} shows one lookup, on a normal evening and on a busy one.

{{figure: lookup}}

Lisbon has several addresses, in a group for each neighbouring region; step 10 says why. They land on a few load balancers, servers that spread new connections across the region's {{per_region}} edge servers. No one load balancer's link could carry what a region sends. So they pass on only what viewers send in, and each edge answers the viewer directly.

The catch: the DNS sees the resolver, not always Mira, though some resolvers pass along part of her address. And it steers only new lookups. Resolvers keep its answers for {{dns_ttl}}, some for longer.

## Step 5: Keep misses off the origin {#shield}

Lisbon now answers Mira. But each Lisbon edge that misses still asks Larkspur's origin in Oregon.

> Think first: {{shield_rps}} still miss at the edges. Must every one go to the publisher?

Edges answer {{web_hit}} of image and page requests, and {{video_hit}} of segment requests. The rest miss, and each goes to some publisher's origin. That's {{shield_rps}}.

Worse, each Lisbon edge misses on its own, so a new photo is fetched once per edge.

| Option | Verdict |
|---|---|
| Split files among the edges; on a miss, an edge asks the edge assigned that file before the origin | Works at a cost: most misses become a fetch from another edge, so those bytes cross two edges' links, and links are what we sized by |
| One shield per continent | Works at a cost: every miss pays a far round trip to reach it |
| One shield in each region | Our pick |

An **origin shield** is a second layer of cache in each region: a few large servers that every edge there asks before the origin. Each edge keeps the region's popular files. The shield holds the region's long tail, the many files each asked for now and then.

The shield keeps each file once, split across its servers by a hash of the file's name. A hash is a number worked out from the name, so each file always has the same home.

{{fig:miss-path}} follows three requests through the two layers.

{{figure: miss-path}}

A miss at both layers still lands in about {{miss_first}}. The edge and the shield keep their connections open, so they skip the setup round trips.

The shield answers {{shield_hit}} of the edges' misses, so {{origin_rps}} reach origins. {{fig:origin-load}} draws both to scale.

{{figure: origin-load}}

The edges alone already worked, so the shield is a trade. We pay one more hop on a miss and a few more servers in each region. In return, origins get a fifth as much traffic.

One case is left. A file no region holds yet is a miss everywhere at once.

## Step 6: Survive a new episode's first minute {#premiere}

At eight, Fernway releases Harbour Lights. In the same second, thousands of Lisbon viewers ask for segment one of episode one. No edge has it, and neither does the shield.

> Think first: Thousands of Lisbon viewers ask for segment one in the same second, and nobody holds it. What reaches Fernway?

Every request misses at both layers, as {{fig:rush}} shows. Thousands of fetches for one file reach Fernway's origin in one second. The shield only helps once it holds the file.

{{figure: rush@everyone}}

Pushing the episode to every edge before eight works at a cost: Fernway must tell us ahead, and every edge stores the whole series.

Instead: when a server is already fetching a file, later requests for it wait for that one fetch. That's **request collapsing**.

Walk it through. Each of Lisbon's {{per_region}} edges sends one request to the shield, and the rest of its viewers wait at the edge. The shield sends one request to Fernway, and the edges wait at the shield. When the file arrives, everyone waiting gets it.

{{figure: rush}}

So when the fetch succeeds, segment one reaches Fernway once per region: {{regions}} requests across the world.

A stuck fetch would hold everyone, so the wait has a limit. A waiter waits at most {{collapse_wait}}, more than twice a normal miss. Then a few waiters fetch on their own, and their first byte comes in about {{stuck_first}}.

Each origin also has a cap on how many of our fetches it gets at once. The other waiters, and fetches over the cap, wait a few seconds at most. Then they get an error, and the player asks again.

The first viewers still wait for one trip to the origin. And all of this stays right only while nobody changes a file.

## Step 7: Show a publisher's changes {#new-names}

Larkspur replaces the shoe photo under the same name, shoe.jpg. The photo was cached for a year, because it's big and popular.

> Think first: Larkspur replaces the shoe photo. How do viewers everywhere see the new one without every request asking Oregon?

Lisbon's edges keep sending the old photo until their copies run out, a year from now. {{fig:shoe-photo}} shows why: nothing tells an edge to ask again.

{{figure: shoe-photo@same-name}}

| Option | Verdict |
|---|---|
| Short lives for everything | Works at a cost: origins are asked again and again, and a copy is still stale for a whole life |
| Keep the name, and send every server a purge, an order to drop its copy, for each change | Works at a cost: a message to every server for every change, and a copy is stale until its purge lands |
| New names for new bytes, and short lives with a check for pages | Our pick |

A file that changes gets a new name made from its bytes. That's a **content hash**: a short code worked out from a file's bytes, so new bytes always get a new name. The new photo is shoe-c27e.jpg. To every cache it's a new file, cached for a year, and nothing has to chase the old copies.

{{figure: shoe-photo}}

The page names the new file, so the page changes. Pages get a short life: a minute.

When a page's copy runs out, the edge checks it. It sends the tag it holds, a short code for that version of the page. If nothing changed, the origin answers "not modified" in a few bytes, as {{fig:page-check}} shows.

{{figure: page-check}}

Two caches sit between Mira and the origin. If each counted its own minute, a page could be two minutes old. So a copy's life counts from the origin's last confirmation: the shield passes the copy's age down, and the edge counts from there.

Larkspur uploads the new photo before the page that names it. Otherwise a fresh page could name a photo the origin doesn't have yet. Fernway's segments get such names too, inside each episode's folder.

What we give up: every page that names the photo changes when the photo does. And a page can be up to a minute old while the origin answers; Go deeper covers an origin that's down.

## Step 8: Withdraw a file from every server {#takedown-log}

A court order is different from a change. Fernway must withdraw episode three, and no server may send it more than {{takedown_s}} after we accept the order.

> Think first: Episode three must stop everywhere within {{takedown_s}}. Its segments were cached for a year. What do we send, and how do we know it landed?

A new name is no use, since the old name must stop working. And expiry takes a year.

Send a delete to every server, then? Most apply it. But a server restarting at that moment never hears it, and nothing tells it later.

It serves the episode from its disk, and nobody knows which server missed it. {{fig:lagging}} shows five servers.

{{figure: lagging@deletes}}

Resending each delete until every server answers works, at a cost. The sender must track every server for every delete. And a restarted server can serve from its disk before the resend comes.

So we number the withdrawals. The control service writes each takedown under the next number in a log, a list that only grows and is read in order. It copies each entry to a majority, more than half, of several machines before it says yes. So an accepted takedown can't be lost.

An entry names a path or a whole folder. Fernway's entry is the folder of episode three, so every segment at every quality is covered, whatever its name.

Each region has two relays, servers that stream the log to every server there, so one can fail. Each server applies entries in order. It deletes its copies under the path, and adds the path to its refuse list, which it checks before every answer.

Each path on that list is a **tombstone**: a mark that says the path is withdrawn, kept so no copy is served again, even one fetched later. The server saves the list and its number to disk together, then reports the number it has reached.

{{figure: lagging}}

Numbers make gaps visible. A server that restarts reads its list and number from disk, asks its relay for everything after that number, and serves nothing until it has them. Reports make progress visible: Fernway sees which regions are done. {{fig:takedown}} follows the whole path.

{{figure: takedown}}

This costs little. Every answer checks the list, held in memory, first. When nothing is wrong, an entry reaches every server in about a second, far inside {{takedown_s}}.

But a server that can't hear the log learns nothing new until it hears again. That's the problem from the start: Lisbon can't hear us.

## Step 9: Keep the deadline when a region can't hear {#cut-off}

Fernway's takedown is accepted while Lisbon's link to the control service is down for two minutes. Lisbon's servers never see the entry.

> Think first: Lisbon can't hear the log when episode three is withdrawn. How does the deadline still hold, without Lisbon's help?

Catching up when the link is back is too late: Lisbon would send the episode for two minutes. Resending can't reach Lisbon either. And taking Lisbon out of the routing DNS doesn't stop it. Resolvers keep the old answer for {{dns_ttl}}, some for longer, and viewers already connected keep asking Lisbon.

So each server must keep proving that it's up to date, or stop on its own.

The log's leader, the one machine that writes entries, sends a heartbeat every second. A heartbeat is a short message that says the log is alive. It carries the newest number and the leader's time. Relays pass heartbeats on, and never make their own.

Each server keeps the time of the newest heartbeat whose entries it has all applied. It may serve until {{lease_s}} after that time. That's a **lease**: permission that runs out on its own unless it's renewed.

Why is that enough? The leader notes the time, then has a majority of the log's machines confirm it still leads, and only then sends. So any heartbeat timed after the takedown was accepted carries its number. An old leader cut off from the majority can't send one at all.

A server that missed the takedown therefore holds only heartbeats timed before acceptance. By {{lease_s}} after acceptance, its lease has run out, and it has stopped.

{{figure: deadline}}

{{fig:deadline}} puts Lisbon's case on one line. The newest heartbeat Lisbon applied came at 20:30:00, and the takedown was accepted at 20:30:03. Lisbon stops at 20:30:15, before the deadline at 20:30:33.

That gap is a little more than {{spread_s}}, because Lisbon's heartbeat came before the order. In the worst case it comes just before acceptance, and the margin is exactly {{spread_s}} of the {{takedown_s}}. The margin covers clocks that disagree a little, and answers under way: a big file half sent checks the lease before each chunk, and is cut when it runs out.

A stopped server doesn't go silent. It redirects each request to a neighbour region, from a preset list of the neighbours' own names, so a page's address changes to the neighbour's name. A neighbour that is stopped too answers with an error, never another redirect. The routing DNS also stops handing out Lisbon, which helps but isn't the guarantee.

{{figure: cutoff}}

So a minute on, Lisbon sends no episode at all, as {{fig:cutoff}} shows. Mira's next segment request gets a redirect, and her player fetches it from a neighbour. When the link comes back, Lisbon applies the entry, and then serves again.

The same rule stops a server that hears heartbeats but can't apply an entry.

The price: a region cut off from the control service for more than {{lease_s}} stops serving, even with nothing withdrawn. Its viewers go to neighbours and start a little slower. If the log itself went silent that long, every region would stop. So the log runs on several machines in separate places, and picks a new leader well inside {{lease_s}}.

## Step 10: Lose a whole region {#dark-region}

A cut-off Lisbon hands its viewers to neighbours. Now take the harder case. At the evening peak, Lisbon loses power, and every server there goes dark at once.

> Think first: Lisbon loses power at its peak. What happens to Mira's episode, and to the neighbours?

Start with the load. An average region sends {{region_out}}, and Lisbon has {{neighbours}} near enough to take its viewers. Spread over them, each neighbour rises from {{target_use}} of its links to {{use_after}}.

That stays under the {{skip_use}} at which the routing DNS would skip a region, as {{fig:neighbours}} shows. This is the room step 3 kept free. Had every region run near full, the neighbours would pass their links, get skipped, and push viewers on to further regions. The loss would spread.

{{figure: neighbours}}

Next, how the viewers get there. Changing the DNS isn't enough. Resolvers keep handing out Lisbon's dead address for {{dns_ttl}}, some for much longer.

Recall Lisbon's groups of addresses from step 4. Each neighbour announces one group all the time.

To announce an address is to tell the internet's routers to send its traffic here. A neighbour announces as a backup, so routers use it only once Lisbon's own announcement is gone. One address announced from several places like this is **anycast**.

When Lisbon goes dark, its own announcements vanish. The routers at each end of Lisbon's links check them every second. So in about {{route_s}}, counting the time to notice, routes carry Lisbon's viewers to the neighbours.

Mira's player loses its connection, opens a new one to the same address, and lands on a neighbour. It has {{buffer_s}} buffered, downloaded ahead of where she's watching, so it keeps playing, as {{fig:buffer}} shows.

{{figure: buffer}}

Routers further away may take longer. If they outlast her buffer, the video pauses until they catch up. Images and pages asked for during the switch fail, and show as broken until the browser asks again.

Meanwhile, probes from several regions agree that Lisbon is down. The routing DNS then splits new lookups across the same neighbours.

This costs room kept free in every region, all year: a neighbour may run at most {{max_before}} at peak. And the neighbours' disks don't hold Lisbon's files, so they miss more for a while. Waiting at both layers merges misses for the same file. The other misses still reach origins, within each origin's cap.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Mira opening the shoe page on a normal evening.

{{figure: flow-photo}}

1. Mira's resolver asks the routing DNS for Larkspur's name, and gets Lisbon's address.
2. Her browser connects through one of Lisbon's load balancers to an edge server.
3. The edge checks that its newest heartbeat is fresh, and that neither the page nor the photo is on its refuse list.
4. The page's minute has passed, so the edge checks it with the shield, sending its tag. The answer is "not modified".
5. The page names shoe-c27e.jpg, which the edge holds on disk, and sends it.

The second is Fernway withdrawing episode three.

{{figure: flow-takedown}}

1. Fernway asks the control service to withdraw episode three's folder.
2. The control service writes it under the next number, on a majority of the log's machines, and says yes.
3. Each region's relays stream the entry to every server there.
4. Each server deletes its copies, adds the folder to its refuse list, saves both to disk, then reports its number.
5. The leader's next heartbeat carries that number. Each server that applied it may serve until {{lease_s}} after that heartbeat's time.
6. Fernway reads which regions have applied it.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Most candidates can draw edges and a cache. Spend your time on steering, freshness and the takedown. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's served, how fresh, the takedown promise, losing a region |
| 8 | Steps 1 to 3: a cache, edges near viewers, the fleet sized by bytes |
| 10 | Steps 4 to 6: steering, the shield, a premiere |
| 15 | Steps 7 to 9: new names, the takedown log, a region that can't hear |
| 7 | Step 10: a dark region and the neighbours' room |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something. Here, that's the first byte from far and near, bytes against requests, what reaches origins, and the neighbours' room.

Expect a push on far resolvers, full shields, an origin down after an edit, a log entry no server can read, a quiet control service, or a region coming back. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one cache, and let each pressure break it. Each fix lives somewhere on the final map.

1. One cache keeps the origin safe, with a life for each copy.
2. Distance: edges in every region, filled on demand.
3. Video bytes: the fleet is sized by links, kept well below full.
4. Finding a region: a routing DNS ranks regions by delay, health and load.
5. Misses: a shield in each region holds the long tail once.
6. A premiere: later requests wait for one fetch, at the edge and the shield.
7. Changes: new names for new bytes, and short lives with a check for pages.
8. A takedown: a numbered log every server applies and reports on.
9. A region that can't hear: each server stops a fixed time after its newest heartbeat.
10. A dark region: neighbours that announce its addresses, with room to take its viewers.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Far resolvers and a full region {#far-or-full}

Some viewers use a resolver far away, such as a public one in another country. The routing DNS may then pick a region near the resolver, not the viewer.

A resolver can pass along part of the viewer's own address with each lookup. That's the **client subnet**. With it, the routing DNS answers for the viewer's network, as {{fig:far-resolver}} shows.

{{figure: far-resolver}}

When a resolver passes nothing, timings help. Now and then the player looks up a one-off name, made for that viewer alone, and fetches a small file from the region it got. Our DNS sees which resolver asked for that name, and the edge times the fetch. Over time, that pairs each resolver with where its viewers really are.

Now a full region. When Lisbon nears the limit of its links, new lookups go to the next region, and connected viewers stay. If that's not enough, players are told to drop a video quality, which sheds bytes without refusing anyone.

### What edges and shields keep, and throw away {#what-edges-keep}

A region asks for {{daily_bytes}} of distinct files a day, counting each file once. Most requests go to a small part of that, the hot set, about {{hot_bytes}}.

The hot set fits on each edge's {{edge_disk}} disk, with {{edge_room}} left for less popular files.

An edge keeps a file only on its second request. Otherwise a file asked for once a day would push out one asked for every minute.

The shield holds the long tail. Its {{shield_servers}} hold {{shield_held}} of a day's files, as {{fig:full-shield}} shows.

They split files with **consistent hashing**. Picture every hash number placed around a circle, the ring. Each server sits at a few points on it, and each file belongs to the next server along. A shield server joining or leaving moves only the files next to it.

{{figure: full-shield}}

Now Fernway releases a whole season at once, onto shields full of yesterday's long tail. Each shield drops the files used least recently to make room. The origin sees one fetch per segment per region, spread over the minutes viewers take to start, and the shield fetches a few segments ahead within each origin's cap.

### The origin goes down after an edit {#stale-on-error}

A news site edits a headline on a page with a minute's life. Ten seconds later, its origin goes down for five minutes.

An edge whose copy has just run out may serve it a few seconds longer while one request checks. That's **stale while revalidate**.

A second rule covers a check that fails because the origin is down. The edge keeps serving its copy rather than show an error, up to a limit the publisher sets, such as an hour. That rule is often called stale if error.

So regions disagree for the outage, as {{fig:stale-regions}} shows. An edge that checked just after the edit shows the new headline. One whose copy is from before the edit keeps the old one. No viewer gets an error, and the next check that succeeds brings every region to the new page.

{{figure: stale-regions}}

A withdrawn file is never served this way. The refuse list comes first.

### A file that keeps its name {#purge-now}

Sometimes a file can't be renamed: a page's own address, or a file other sites link to. If it must change now, the publisher sends a refresh. A refresh is an entry on the same takedown log, of a different kind.

A refresh doesn't stop serving. It marks every copy under that path as expired, so the next request checks with the origin. It rides the same log, so it reaches every server in order, and a server that can't hear it stops when its lease runs out anyway.

Two races need care. An edge may apply the refresh before its shield does, and refetch the old copy from the shield for another year.

So an edge sends its log number with each request, and the shield answers only once it has applied that number. And a fetch that began before the refresh may finish after it. Such a fetch is sent on to the viewer, but not kept.

Refreshes are for the rare file that must keep its name. A new name needs no message at all.

### Folders, answers under way, and lifting a block {#folders-and-lifts}

A refuse list with folders in it is kept as a tree of path parts. A request walks down its path one part at a time. It stops at the first part on the list. One folder entry covers every file under it, as {{fig:folder-tree}} shows.

{{figure: folder-tree}}

A response may be under way when its entry arrives, such as a big file half sent. The server checks the list, and its lease, before each chunk it sends, and cuts the response there.

To lift a block, the publisher sends a later entry, and each server drops its tombstone. Log entries are never removed, so a replay always reaches the same answer. The copies went when the takedown was applied, so the next request fetches the file fresh. At a few hundred takedowns a day, the list stays small for years.

Could one bad entry stop every region? Say an entry names a path the servers' software can't read. The log is the same everywhere, so every server would get stuck on it.

So the control service reads each entry with the servers' own reader before it accepts it. New server software rolls out one region at a time. If a server still can't read an entry, it refuses that publisher's whole site and carries on with the replay. Its relay reports the entry, so someone fixes it.

### The control service goes quiet {#control-down}

Every server's lease depends on heartbeats from the log's leader. If they stop for {{lease_s}}, every region stops.

So the log runs on several machines in separate places, say five in three regions. If the leader goes quiet, the others pick a new one within a few seconds, well inside {{lease_s}}. The new leader carries on the numbers and the heartbeats.

Only the leader sends heartbeats, and only once a majority confirms it still leads. A machine cut off from the majority may have missed an entry, so its heartbeat could vouch for a server that missed a takedown.

If all of them were down past {{lease_s}}, viewers everywhere would get errors. That's the price of a promise that holds for servers we can't reach. A server whose clock drifts more than a few seconds from the heartbeats' times stops too.

### A dark region comes back {#coming-back}

Power returns to Lisbon. Its servers restart with what they saved on disk: files, refuse lists and numbers.

First, each server replays every entry it missed, and serves nothing until it has. By now much on its disk has expired, and each such copy is checked again when it's next asked for.

Then Lisbon takes back its viewers a share at a time, over several minutes, as {{fig:comeback}} shows. It announces its address groups again one at a time, and the routing DNS hands it new lookups the same way. With so much expired, all of Lisbon missing at once would hit origins hard.

{{figure: comeback}}

### Other ways and other files {#other-ways}

Files for paying viewers: the publisher signs each link for one viewer, with a short life. A signature is a code only the publisher's secret key can make. The edge checks it itself, and leaves it out of the name the copy is kept under, so every viewer shares one copy.

Live events use the same segments, but a new one comes every few seconds, along with a list of segments that changes as often. The list gets a life shorter than a segment, and waiting at both layers matters even more.

Every publisher's name needs a certificate on every edge, a file that proves to a browser the server may answer for that name. They're kept centrally, and loaded when a name is first asked for.
