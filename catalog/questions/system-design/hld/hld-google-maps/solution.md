## The question {#question}

A navigation company wants a map service for the whole world. People look at the map at any zoom, search for places, and ask for driving routes with live traffic and an arrival time. Design it.

We'll follow one person through it. Lena lives in Brindle. On a Friday she opens the map on Kestrel, a city about two hours' drive away.

She types her sister Mira's address, 12 Alder Road, and asks for a route. She leaves at 16:30.

{{figure: question}}

Here's one problem to keep in mind. Our routes will be fast because of work done ahead of time, on the roads as they were.

At 17:20 a crash blocks the highway ahead of Lena. She reaches that stretch at 17:35. Can her route avoid it before she gets there? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people, and doing what? | Phones fetch about {{daily_tiles}} a day; a screen of map is about a dozen squares. People ask for about {{route_requests}} a day, and {{nav_sessions}} are navigating at the evening peak. |
| Which ways of travelling? | Driving only. Walking, cycling and public transport can come later. |
| How fast must a route come back? | Well under a second from tap to screen. So the server has a few hundred milliseconds at the slowest. |
| Where does traffic come from? | From phones of people who agreed to share their position while navigating, about every {{ping_s}}. |
| How often does the map change? | Edits to roads, places and house numbers arrive all day, and must be live by next morning. A road that closes suddenly must leave routes within minutes. |
| How big is the road network? | About {{graph_edges}}, counting each direction of a two-way road on its own. |
| How good must the arrival time be? | On an hour's drive, most within a few minutes of what we said, even when traffic builds on the way. |

So we're building four things. A map at every zoom, in any language, light or dark. A search that turns typed words into a pin.

The fastest driving route, with an arrival time that counts live traffic. And a way to get each day's edits into all three by morning.

At peak, the busiest hour, load runs about twice the day's average. Then phones ask for {{tile_rps}}, and route searches reach {{all_route_qps}}. Each of those numbers will break a simple design on the way.

We're not building routes for walking or transit. Nor offline maps, reviews of places, or the editors' tools. The phone speaks each turn itself, from the route we send.

## Step 1: Show the map around Lena {#draw-on-request}

Lena opens the map on Kestrel, and her screen needs its streets. Start with the simplest thing that works.

> Think first: What's the simplest way to show Lena the streets of Kestrel?

Keep every road, area and place in one **database**, a store that answers questions about the data it holds. When a phone asks for a view, the area on its screen, a map server reads what lies inside it and draws a picture. A server is just a machine that answers requests.

{{figure: one-view}}

Lena pans, sliding the map a little to the east. Her phone asks for the new view, and the server draws it again. She zooms in, bringing Alder Road closer, and the server draws once more.

Sending the phone the roads themselves won't do. The world's roads are far too big for a phone to fetch, and it needs only a few streets of them.

For one city, drawing on request is fine. But every pan and every zoom, by every person, means a fresh drawing on our servers.

## Step 2: Serve billions of map views a day {#tiles}

Measure the map in squares, since a screen holds about a dozen of them. At peak, phones ask for {{tile_rps}}.

> Think first: Phones ask for {{tile_rps}}. Drawing them on request keeps {{draw_cores}} busy. What can we do once instead of every time?

Drawing one square takes a core about a twentieth of a second. A core is one of the processors inside a server. So at peak, drawing on request keeps {{draw_cores}} busy, a whole farm of machines.

| Option | Verdict |
|---|---|
| More map servers, drawing on request | Breaks: a farm of servers, drawing the same busy streets again and again |
| Cache each drawn view | Breaks: no two screens show exactly the same area, so a view is almost never asked for twice |
| Fixed squares, made once and kept near people | Our pick |

So cut the world into fixed squares, called tiles. A zoom is how close in the map is drawn. At the top zoom, one tile holds the whole world, and each zoom in cuts every tile into four.

A tile is named by its zoom, its column and its row. This stack of zooms, each four times the one above, is a **tile pyramid**.

{{figure: zooming-in}}

From where its screen is and how far it's zoomed in, a phone works out by arithmetic which tiles cover it. Then it asks for each by name.

The tile for Alder Road is the same for everyone who looks at it. So it is made once and kept in a tile store. The job that makes tiles from the map data is the builder.

Copies go to edge caches. A cache is any fast store that keeps answers ready, so they aren't made again. An edge cache sits near people and keeps the tiles it has already sent.

Most requests stop there. When an edge doesn't have a tile, that's a miss: it asks the tile store, keeps the answer and sends it on. We assume the edges answer {{cdn_hit}} of requests, so only {{origin_rps}} reach the tile store, as {{fig:tile-traffic}} shows.

{{figure: tile-traffic}}

The price is small: about a dozen tiles per screen instead of one picture. But if each tile is a picture, made ahead for every zoom, the store gets very big.

## Step 3: Fill each tile with data, not a picture {#map-data}

So far each tile holds a picture. A picture blurs when it is enlarged, so street names need pictures all the way down to zoom {{raster_zoom}}.

> Think first: A picture of every tile in every language comes to {{raster_store}}. What could a tile hold instead?

The map must speak every language and suit very different screens. It also comes in a light and a dark look, a look being its set of colours. One picture for each comes to {{raster_store}}. Worse, a new language or look means drawing it all again.

| Option | Verdict |
|---|---|
| Pictures of every zoom, drawn ahead | Breaks: far too big, and drawn again for each new language or look |
| Pictures drawn when first asked, then cached | Works at a cost: the first view of a quiet place waits, and a new look starts every cache empty |
| Map data to zoom {{max_zoom}}, drawn by the phone | Our pick |

So a tile holds map data: roads as lines, areas as shapes, and labels, names placed at points. The phone draws it, in Lena's language and her dark look. A tile like this is a **vector tile**; the old kind, a picture, is a raster tile.

{{figure: two-looks}}

Lines stay sharp when they're enlarged. And by zoom {{max_zoom}}, a tile holds every road there is, so the store stops there. When Lena zooms deeper, her phone takes the zoom {{max_zoom}} tile and draws part of it larger.

{{figure: past-last-zoom}}

Only about {{land_share}} of tiles cover land. Open sea looks the same everywhere, so all of it shares one tile. That leaves {{stored_tiles}}, {{pyramid_bytes}} in all. {{fig:tile-sizes}} puts that beside the pictures, to scale.

{{figure: tile-sizes}}

The phone pays for this. It redraws the map whenever the screen moves, so it needs a fairly recent phone. Old phones get pictures, drawn on request from the same tiles and cached at the edge.

Lena can see Kestrel now. Next she types her sister's address.

## Step 4: Find the house Lena typed {#find-address}

Lena types 12 Alder Road. The map knows Alder Road: one segment, a stretch of road between two junctions. Its even side has houses 2 to 42, but number 12 has no point of its own.

> Think first: Number 12 has no point of its own. Where does Lena's pin go?

Most houses are like this. For each segment, editors record only the house numbers at each end, on each side.

> Know first: A search index finds words by their beginnings, so "Ald" already finds Alder Road. It also matches words a letter off, so a typo still lands. It ranks matches by how well they fit, how near they are to the screen, and how well known they are. So Kestrel's Alder Road comes first.

{{figure: alder-road}}

So the pin goes along the segment by its number. The even side runs 2 to 42. Number 12 is ten past the start, out of forty, so it sits a quarter of the way along. It goes on the even side, set back from the road.

Turning typed words into a point like this is **geocoding**.

Putting the pin in the middle of the street would be simpler. But on a long road the middle can be hundreds of metres from the house. And a plain text search finds the street, but never says where on it the house is.

There's a catch: on a street with uneven plots, a pin placed by number can be a few houses off. And the index of places, streets and house numbers is {{place_index_bytes}}, more than one server's memory. So it's split by region, an area of the world, across search servers.

A search asks the server for the region on Lena's screen, plus a small index of famous places worldwide. If the words name a town or a postcode, it asks that town's region instead.

Lena now has a point to drive to. She needs the way there.

## Step 5: Find the fastest way there {#road-graph}

Lena asks for the fastest drive from Brindle to the pin on Alder Road.

> Think first: The roads are junctions joined by segments with a time each. How do you find the fastest path from Lena's home to Mira's?

Treat the roads as a graph: junctions, where roads meet, joined by segments. Each segment runs one way and has a cost in seconds, its length over its speed. A two-way road is two segments. The fastest route is the path whose costs add up least.

The search grows out from the start. Each round, it settles the nearest junction it hasn't settled yet. Settled means we know its fastest time for sure.

It stops when it settles the end. This is **Dijkstra's algorithm**.

{{figure: small-graph}}

{{fig:small-graph}} has five junctions: Home, A, B, C and Mira's. Home to A takes 60 seconds, Home to B 120, A to B 30, A to C 300, B to C 90, and C to Mira's 60.

The search settles Home at 0, then A at 60. B is 120 straight from Home, but 90 through A, so it's settled at 90.

C is 360 through A, but 180 through B. Mira's comes last, at 240. The direct road from A to C is never used.

Heading for whatever points most toward Kestrel would have taken it. A direct road can be slow, and the fastest way is often round.

Settling the nearest first is what makes it right. Take the nearest unsettled junction. Any other way to it must first pass another unsettled junction, already at least as far. Costs are never below zero, so that way can't come out shorter.

{{figure: long-drive}}

For a short trip, the search settles a few junctions. But it spreads in every direction, not only toward Kestrel. Lena's two hours settle millions. A drive across a country settles {{dijkstra_settled}}, which takes {{dijkstra_s}} on one core.

That's seconds for one route, against a budget of a few hundred milliseconds.

## Step 6: Answer a long drive in milliseconds {#cells}

A long drive takes {{dijkstra_s}} of search. And routes come at {{all_route_qps}} at peak. That counts the other routes we offer beside the first, and navigating phones asking for a better one.

> Think first: Seconds a route, against a few hundred milliseconds. What could be worked out before anyone asks?

Saving every route anyone asked for won't work. There are too many pairs of points, and almost no one asks the same pair twice.

| Option | Verdict |
|---|---|
| Search from both ends, leaning toward the goal | Breaks: a few times fewer junctions, still seconds a route |
| Rank junctions by importance, and add shortcuts that skip the minor ones | Works at a cost: faster than cells, but its ranking is built from the costs, and we'll want those to move |
| Nested cells, with crossing costs worked out ahead | Our pick |

So do most of the work before anyone asks. Cut the graph into cells, using only the roads. Small cells sit inside town-sized cells, which sit inside country-sized ones. This is **graph partitioning**.

A road that crosses a cell's edge meets it at a border point. Each cell keeps the cost from every border point to every other, through the cell. We call those its crossing costs.

{{figure: crossing-table@cells}}

{{fig:crossing-table}} takes one cell with three border points, P, Q and R. Inside it are fifty streets. But the cell keeps one number for each pair: P to Q is 400 seconds, P to R 650, and Q to R 300. A search entering at P reads those three, never the fifty streets.

Now Lena's search reads every street only near the two ends, in the small cells round Brindle and round Alder Road. Further out, it reads the crossing costs of small cells. In the middle, it reads those of the biggest cells, as {{fig:lena-search}} shows.

{{figure: lena-search}}

That's about {{cell_settled}}, in {{cell_ms}}. The answer is a path through cells. The server unpacks each cell's part back into its segments, so the phone gets real roads.

In exchange, cutting the cells takes hours, but only when the roads themselves change. Working out the crossing costs takes seconds. And the costs take memory beside the graph.

## Step 7: Share the graph across many servers {#every-server}

Searches over cells keep {{busy_cores}} busy at peak. That's many servers, and each search needs the graph.

> Think first: The search needs {{busy_cores}}. Do we split the graph across servers, or copy it?

{{figure: graph-placement}}

| Option | Verdict |
|---|---|
| A server per region of the world | Works at a cost: a drive across a border needs two servers, with their halves joined into one route, and a busy region can't borrow another's servers |
| One graph split across servers | Works at a cost: a network hop, a trip between servers, each time a route crosses parts, and a harder search |
| The whole graph on every server | Our pick |

So copy the whole graph, with its cells, to every route server. It takes {{graph_bytes}}, {{graph_share}} of one server's memory. Keeping a whole copy on many servers like this is **replication**, and each copy is a replica.

Because the graph fits, the copy is the simple choice. A search never leaves its server's memory, and any server can take any route.

Each server also keeps every road's shape, to draw the route, and a grid of which segments lie where, to snap a point to its nearest road. Those take {{shapes_bytes}} more.

In front of the servers sits a load balancer, a server that spreads requests across the others. It sends each route request to any route server.

What it costs: every new graph is loaded on every server. And a second set of costs and the speed curves to come must fit in memory beside it.

So far, though, every cost is a speed limit. Lena's highway is about to jam, and nothing knows.

## Step 8: Turn moving phones into road speeds {#phone-speeds}

Routes must count live traffic, and every cost so far comes from speed limits. A jam on Lena's highway shows only in the phones of people driving it.

> Think first: A report says where a phone is, not which road it is on. How do reports become a speed for Lena's highway?

Navigating phones send {{ping_rps}}, each a point with some error. Lena's highway has a service road beside it, a few metres away.

{{figure: two-roads@nearest}}

Putting each report on the nearest road fails. A car on the highway lands on the service road whenever its report drifts that way. Using the speed the phone reports fails too. It still doesn't say which road, and one slow car becomes the road's speed.

So a traffic service matches the whole run of one phone's reports at once. It picks the segments near the reports that can really be driven between them, in the time between. No car hops between two roads every few seconds. This is **map matching**.

{{figure: two-roads@whole-run}}

That gives crossings: this phone crossed this segment in so many seconds. Crossings are also stored, so typical speeds can be made from them later.

Now turn crossings into a speed. Here's one highway segment at 17:21. Five phones cross it in 42, 45, 47, 50 and 300 seconds.

{{figure: one-minute}}

The 300 is a van stopped at the side. The average is about 97 seconds, which says the road is jammed. The middle is 47, which says it isn't. So each minute, a segment's speed comes from the middle of its crossings.

One more case. In a jam, a stopped car finishes no crossing at all. So for a phone still on a segment, we use the metres it has moved over the seconds taken. A crawling car shows within a few reports, and a road where every car is stuck looks slow, not quiet.

Few segments are as busy as the highway. Across the whole network, a segment with data sees about {{phones_per_segment}} on average. A highway sees many, and most side streets one or none. So the live speed is mixed with the road's typical speed for that quarter hour of the week, and the more phones crossed, the more the live speed counts.

A quiet road adds up a few minutes of crossings. And no speed is made from fewer than a few phones, so no one driver's speed shows. Each night, the builder makes typical speeds from the stored crossings.

Matching keeps {{match_cores}} busy, so the traffic service runs on many workers. Each report goes to a worker by its trip id, a number the phone picks for each trip, so one phone's run stays together. Crossings then go by segment id to the worker that takes that segment's middle. If a worker dies, its trips move to another, losing a few reports.

By 17:22 the highway's speed has fallen. But the cells' crossing costs still use the old one.

## Step 9: Route around a crash within minutes {#recost}

This is the problem from the start. At 17:20 the crash cuts one segment of the highway to a tenth of its speed. Every crossing cost through its cell was worked out from the old speed. Lena reaches it at 17:35.

> Think first: At 17:20 one segment of the highway gets ten times slower. What in the work done ahead has to change?

Waiting for the nightly build would send Lena into the crash. Cutting the graph again every minute would take hours each time. Look at what the cells are made of instead.

The cells were cut by the roads alone, so the crash changes none of them. Only the crossing costs change. Working out the crossing costs again from new speeds, while the cells stay as they are, is **re-costing**.

{{figure: crash-table}}

The crash sits inside the cell from step 6. At the new speed, its segment now costs 500 seconds, where it cost 50. So P to Q goes from 400 seconds to 850, as {{fig:crossing-table}} shows.

Say the only other way inside the cell is by R. That takes 650 + 300 = 950, still more than 850, so the path inside stays the same. P to R and Q to R don't cross the segment, and keep their costs.

{{figure: crossing-table@recost}}

Then the town-sized cell above adds up its new numbers from its small cells, and so on to the top.

Each minute, the traffic service sends every route server the segments whose speed changed. A server keeps two sets of costs: the one searches read, and an idle one, a minute behind. It writes this minute's and last minute's changes into the idle set, then works out the crossing costs of the cells they touch, smallest first.

Then it switches sets in one step, so a search never sees half of each. Even if every cell in the world changed, the work takes {{custom_s}}.

| Option | Verdict |
|---|---|
| Rebuild the importance ranking from step 6 with the new costs | Breaks: a ranking built from the costs takes hours for the world, so the crash reaches routes hours late |
| Search the plain graph near the crash | Breaks: every larger cell above it keeps a stale crossing cost, one from the old speed, and opening them street by street loses the speed-up |
| Keep the cells, and work out their crossing costs again | Our pick |

Lena's phone asks for a better route every {{recheck_min}}. The new costs make the highway through that cell much dearer, and a road round it now wins. {{fig:crash-timeline}} follows it minute by minute.

{{figure: crash-timeline}}

The crash at 17:20 shows in the segment's speed by about 17:22. The route servers have the new costs by about 17:23. Lena's phone has a route round the crash by about 17:25, ten minutes before she'd reach it.

A road that closes is the same: a cost too high to use, sent with the next minute's costs.

The cost: each server sets aside {{recost_cores}} for re-costing every minute. With that and room to spare, the fleet is {{route_servers}}, one of them spare. Surviving the loss of a whole data centre takes more, as Go deeper explains. And two servers can be a minute apart, so two requests may get slightly different routes for that minute.

Lena's route is right now. But her arrival time adds up today's speeds, for roads she reaches two hours from now.

## Step 10: Say when Lena will arrive {#arrival-time}

Go back to 16:30, when Lena asked. Kestrel's ring road is clear. She reaches it at 18:15, in the middle of its Friday rush, when it moves at half the speed.

> Think first: Lena reaches the ring road at 18:15. What speed should it get?

Today's speed is wrong: the ring road is clear now, and full when she gets there. Typical speeds alone are wrong too. They'd miss anything happening now, such as a crash in front of her.

So time the path segment by segment, in order, keeping a clock. Each segment gets the speed expected at the moment Lena reaches it. For the next fifteen minutes or so, that's the live speed. After that, it fades into the segment's typical speed for that quarter hour of the week.

{{figure: three-legs}}

Lena's drive has three legs. Brindle's streets take 15 minutes at today's speed. The highway takes 90 minutes, clear.

The ring road takes 20 minutes now, but 40 at 18:15, when she gets there. Today's speeds say 18:35. The clock says 18:55.

A road's typical speed for each quarter hour of the week is its **speed profile**. Stored in full for every segment, that's {{profile_raw}}. But most roads follow one of a few thousand weekly shapes: two rushes a day, or busy at midday. So each segment names a shape and a scale, and the curves take {{profile_small}}.

{{figure: weekly-shapes}}

Now we can check the memory from step 7. The graph, the road shapes, the second set of costs and the curves take {{memory_share}} of a route server's memory, with room to spare.

Last, a small model corrects the sum. It's a formula fitted to finished trips, and it knows that turns, lights and some kinds of road run slower than their speeds say.

One limit remains: the path is still chosen on this minute's costs, and only the timing looks ahead. Go deeper covers choosing it on future speeds. Each recheck times the rest of the drive again, from where Lena is.

That night, an editor adds a new road. The tiles, the graph and the index were all built from yesterday's roads.

## Step 11: Put a day's edits on the map by morning {#nightly-build}

An editor adds a road near Alder Road. By morning it must be on the map, in routes and in search.

> Think first: A day's edits changed {{dirty_share}} of the tiles. How do the new tiles get to phones without emptying the caches?

Each night the builder checks the day's edits, then rebuilds only what they touch.

The new road changes one or two tiles at zoom {{max_zoom}}. The tile above each, at every zoom, is built from its four children, so those change too, up to the top.

{{figure: one-edit}}

| Option | Verdict |
|---|---|
| Put the build number, one more each night, in every tile's address | Breaks: every address changes each night, so the edge caches start empty and the morning rush hits the tile store |
| Rebuild every tile each night | Works at a cost: all {{stored_tiles}} rebuilt and sent again, for a change to {{dirty_share}} of them |
| Rebuild the touched tiles at the same address, and tell the caches | Our pick |

So changed tiles keep their addresses. The tile store tells the edge caches which ones changed, by area, and they drop their copies. Telling caches that a copy has changed, so they drop it, is **cache invalidation**. {{fig:morning-load}} shows what new addresses would do to the tile store next morning.

{{figure: morning-load}}

Phones keep tiles too, and no message reaches them. So a phone keeps a tile a few hours, then asks whether it changed.

We could also let tiles expire at the edge, each dropped after a set time. That works at a cost: the new road would show up only as each copy expires, at a different time in each place.

The rest follows the same rule. The place index updates the streets and house numbers that changed. The graph is cut again, with its cells.

It goes to one route server first, which must route a set of test trips, fixed trips with known times, about as fast as before. Then each server loads the new graph with the current live costs before it serves, so routes keep the live traffic.

The cost: a day's edits change {{dirty_tiles}}, which one server rebuilds in {{dirty_build_min}}. And an edge that never hears a tile changed serves the old one until its copy expires, a few hours at most.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Lena asking for a route, on a normal day.

{{figure: flow-route}}

1. Lena's phone sends Brindle and the pin on Alder Road to the load balancer, which picks any route server.
2. The server snaps each end to its nearest segment.
3. It searches streets near both ends and crossing costs in between, on this minute's set of costs.
4. It unpacks the path through cells back into segments.
5. It times each segment at the speed expected when Lena reaches it, and corrects the sum.
6. The phone shows the route and its arrival time, and fetches tiles along it from the edge caches.

The second is the crash, reaching her route.

{{figure: flow-traffic}}

1. Phones on the highway report their positions every {{ping_s}}.
2. The traffic service matches each phone's run of reports to segments, and turns them into crossings.
3. Each minute, it takes the middle crossing of each segment, and mixes it with the typical speed.
4. It sends the segments whose speed changed to every route server.
5. Each server works out again the crossing costs those segments touch, and switches to the new set.
6. Lena's phone checks for a better route, and gets one round the crash.

Each night, the builder turns the day's edits into new tiles, a new index and a new graph. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Four systems is a lot for one hour. Spend the time on routing, where the pushes come. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's drawn, what's searched, how fast a route, where traffic comes from |
| 8 | Steps 1 to 3: tiles, made once, holding map data |
| 4 | Step 4: the pin from a house number |
| 15 | Steps 5 to 7: the graph, the cells, a copy on every server |
| 10 | Steps 8 to 10: speeds from phones, the crash, the arrival time |
| 3 | Step 11: the nightly build |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something. Here, that's tiles against drawing on request, pictures against data, a plain search against the budget, and the graph against one server's memory.

Expect a push on one of these. Each is answered under Go deeper.

- How do turns, tolls and a later departure fit in?
- How do you offer a second route that's really different?
- What if the traffic service, a route server or a data centre fails?
- How do you roll out tonight's graph safely?
- How do you keep trips from being traced to a person?

What each level should show:

{{levels}}

## Recap {#recap}

We followed Lena's Friday, and let each part of her trip break something simpler. Each fix lives somewhere on the final map.

1. The map: tiles named by zoom, column and row, made once and kept at the edge.
2. What's in a tile: data that the phone draws, stored only to zoom {{max_zoom}}.
3. The address: a pin placed by number along its segment.
4. The route: a search over the graph, made fast by cells with crossing costs worked out ahead.
5. Many searches: the whole graph on every route server.
6. Live traffic: phones' runs matched to roads, the middle crossing each minute.
7. The crash: new crossing costs every minute, without cutting the cells again.
8. The arrival time: each road at its speed when Lena reaches it.
9. The edits: rebuild only what they touch, keep addresses, and tell the caches.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Turns, avoiding tolls, and leaving later {#turns-and-options}

A turn has its own cost. Turning left, across traffic, takes longer than going straight, and some turns are forbidden. So a turn's cost sits on a pair of segments, the one you leave and the one you join.

Cells and re-costing work the same, with turns inside the crossing costs. The search and the memory grow, though. Junctions keep tables of their turns, and the search steps from segment to segment through a turn, not from junction to junction.

Avoiding tolls, highways or ferries changes the costs, not the roads. So each option gets its own set of costs, in which a toll road costs too much to use. Each set needs its own crossing costs, re-costed every few minutes, since fewer people ask for it.

Each set also takes {{cost_set_bytes}} a segment, and some cores to re-cost. The fleet in step 9 leaves these out.

Leaving later uses typical speeds for the hour you'll drive. A few sets of crossing costs from typical speeds, one for each part of the day, are enough.

### Offering other routes {#other-routes}

Our search grows from both ends and meets in the middle. Other meeting points give other paths, each through a different place. Keep one if about half of it differs from the first route, and it isn't much slower.

Sending everyone down the same side road makes a new jam. So each route server counts the routes it has just sent down each road, and raises a busy road's cost a little at its next re-cost. A server sees only its own routes, so this is a rough spread, not an exact count. It acts before the phones' reports show the queue.

### A closed road, and parts that fail {#failures}

Silence alone can't close a road. A quiet road at night has no phones on it, and it's still open. So closures come from people: drivers reporting them, road authorities, and editors. A closure is sent like a speed, as a cost too high to use.

Each minute's changes carry a number, one more than the last. A route server that sees a gap knows it missed some.

{{figure: server-restart}}

A restarted route server must not serve from yesterday's costs, or it would route through the crash. So it loads the graph, takes every live speed in force from the traffic service, and works out every crossing cost. Only then does it tell the load balancer it can take routes.

A route server that dies loses nothing, since the load balancer sends its requests to the others. Route servers sit in several data centres, each with enough spare to take a neighbour's routes. The load balancer is itself more than one machine. Both add servers to step 9's count.

If the traffic service stops, the route servers keep their last costs, then fall back to typical speeds. Lena still gets a route and an arrival time, just without live traffic.

### Rolling out tonight's graph {#graph-rollout}

The builder first checks the edits: no road that leads nowhere, no one-way loop with no exit, no segment with a speed of zero. Then the new graph goes to one route server, which routes the test trips. If their times change much from last night, the rollout stops.

Each server keeps the old graph loaded until the new one is serving. A segment keeps its id across builds, so live speeds sent by id still land on the right road.

### An edge that never hears a tile changed {#missed-word}

{{figure: missed-word}}

Every tile copy has an expiry, a few hours long. An edge that misses the word keeps serving the old tile until it expires, then asks the tile store again. Telling edges by area, not tile by tile, keeps the message small.

For a few hours, two neighbouring tiles may come from two builds. A road may stop at a tile's edge. That's the price of not starting every cache empty.

Another way is to put a version in each changed tile's address. Unchanged tiles keep theirs, so caches stay warm, and no copy is ever stale. But every phone must first fetch a list of versions before it can name a tile.

### Keeping trips untraceable {#privacy}

A phone's reports carry a trip id that changes every trip, never the person. The traffic service leaves each trip's first and last stretch out of the crossings it stores, so no stored crossing shows where someone lives. And no speed is ever made from fewer than a few phones.

### Checking arrival times {#checking-arrivals}

Every finished trip is a test. Compare the arrival time we said at the start with when the phone really arrived, by region and by hour. That shows where the typical speeds or the correction are off.

For long drives, a second set of crossing costs from typical speeds an hour ahead lets the search choose its path on future speeds too.

### Other ways {#other-ways}

Ranking junctions by importance, with shortcuts that skip the minor ones, is **contraction hierarchies**. It answers in under a millisecond. Built from the costs, it takes hours to redo. A version that ranks by the roads alone, then re-costs its shortcuts each minute, works much like our cells.

Offline maps send a region's tiles, graph and index to the phone ahead of time.

Public transport needs timetables, not road speeds. A route there is a search over departures in time, which is a different design.
