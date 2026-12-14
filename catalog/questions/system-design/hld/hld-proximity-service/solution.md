## The question {#question}

A local discovery app helps people find places near them: cafes, shops, services. It ranks what's nearby by distance and by rating. Places open and close all the time, and city centres pack thousands of places into a few streets. Design the search behind it.

{{figure: question}}

Here's one problem to keep in mind. Maya stands in Linden Square, downtown, and asks for cafes within a kilometre. Her circle holds {{dense_in_radius}}, and she wants a page of twenty.

Must a search look at all of them? Step 7 answers it.

{{figure: crowded-square@full}}

## What we're building {#scope}

Ask before you design. The answers shape every step.

| You ask | They say |
|---|---|
| How many places, and how many searches? | About {{places}} worldwide, and {{daily_searches}} a day. The busiest hour is about {{peak_factor}}. |
| What does a search ask for? | A location, a radius of {{radius_km}} unless the person widens it, and maybe a kind of place and "open now". |
| How should results be ordered? | By a mix of distance and rating, or by distance alone if the person asks. A place with a handful of reviews shouldn't win on stars alone. |
| What if fewer than a page of places are inside the radius? | Show the nearest ones beyond it, and say how far they are. |
| What happens after a search? | Each search leads to about {{views_per_search}}, with details, hours, photos and reviews. |
| How often do places change? | About {{daily_changes}} a day: openings, closures, new hours, moves, and each day's new ratings. An owner's change shows in search within {{fresh_s}}. |
| How uneven is the density, the places per square kilometre? | Very. The densest centres have about {{dense_density}}, a suburb {{suburb_density}}, farmland {{rural_density}}. |
| How fast must a search be? | Within {{latency_ms}} at the server, downtown or on a farm road. |

So we're building one search: a location and a radius in, a ranked page of nearby places out, with filters for kind and open now. If the radius holds less than a page, it widens and says so. Behind it sit the pages people open, and the changes owners make.

At the peak, which is the busiest hour of the day, that's {{peak_qps}}.

We're not building reviews themselves, maps, directions, search by a dish or a name, ranking that's personal to each person, or several regions. Reviews matter only through their count and stars.

## Step 1: Find the places around a person {#one-table}

Maya wants the cafes within {{radius_km}} of where she stands, nearest first. Start with the simplest design that does that.

> Think first: What's the simplest way to find the cafes within a kilometre of Maya?

Keep a table of places, one row each, with its latitude and longitude: how far north and how far east it sits. Put an index on each of the two columns. An index is a sorted copy of a column that lets the database jump to a range of values without reading every row.

{{figure: places-table}}

A circle is hard to ask for, so ask for a box around it. A kilometre is about 0.009 degrees of latitude, and at Maya's latitude about 0.0127 degrees of longitude. The box is her **bounding box**: the smallest box of latitudes and longitudes that holds her circle.

```sql
-- Maya stands at 45.01000, 22.49970
SELECT id, name, lat, lng
FROM places
WHERE kind = 'cafe'
  AND lat BETWEEN 45.00101 AND 45.01899
  AND lng BETWEEN 22.48698 AND 22.51242;
```

The server then works out each row's true distance from Maya, drops the corners of the box, and sorts. For a town of a few thousand places, this is all you need.

At our size it isn't. An index orders one column, so the latitude index finds every place in a thin band at Maya's latitude, all the way round the planet. That's about {{band_rows}}, each checked for longitude.

{{figure: latitude-band}}

At the peak, that's {{band_rows_s}}, nearly all of them thousands of kilometres away. One index on both columns sorts by latitude first, so it reads the same band. Using both indexes and keeping the rows found in both fails too: each still reads its own band round the planet.

The work grows with the whole catalog, not with what Maya asked for. We need one key that keeps places close on the map close in the index.

## Step 2: Give neighbours a shared prefix {#cell-string}

A latitude index sorts the world into stripes. We want an order where close on the map means close in the index.

> Think first: How can one ordinary index keep places that are close on the map close in the index?

Take a small town map and halve it by longitude. The west half is 0, the east half 1. Now halve each half by latitude: south 0, north 1. Each quarter gets two digits: its first halving, then its second.

{{figure: town-halves@quarters}}

Keep going, and alternate. Two more halvings split each quarter into four, sixteen cells in all, each named by four digits. A cell's name is the path of halvings that leads to it.

{{figure: town-halves@prefix}}

Look at quarter 10, the south-east one. Every cell inside it starts with 10. So places in one small cell share all four digits, and places in one quarter share the first two. Close on the map means a shared start, which a sorted index keeps together.

That's a **geohash**: a string for each cell, made by halving the world again and again. Every five halvings are written as one character, a digit or a letter, so the strings stay short. Six characters name a cell of about {{fixed_cell_km2}} at middle latitudes. Maya's cell is `u2pbpc`.

Each place's full string goes in one more column, with one ordinary index. A cell is then a prefix read: every row whose string starts with the cell's.

```sql
-- every place in Maya's cell
SELECT id, name, lat, lng
FROM places
WHERE cell >= 'u2pbpc' AND cell < 'u2pbpd';
```

A cell is a box, not a circle, so the read brings places outside Maya's circle. True distance trims them, as before.

## Step 3: Find the cafe across the street {#neighbour-cells}

Maya stands a few metres from her cell's east edge. Ember, the nearest cafe, is across the street, in the next cell. That edge is one of the world's early halvings, so Ember's string is `u80001`. It shares only its first character with Maya's.

> Think first: Ember is across the street but in another cell, with a string that shares almost nothing with Maya's. How does her search find it?

A read of Maya's cell misses Ember. On the town map, it's the same: Maya in cell 0110, Ember in 1100, a street apart and with nothing in common.

{{figure: across-street@miss}}

A bigger cell doesn't fix it: it still has an edge, and the cafe just across is still missed. Reading the cells next in the index fails too, since the cell across an early halving is far away in the order.

So read every cell the circle's box touches, not only Maya's. List those cells, read each by its prefix, measure true distance, and drop what's outside. The cells that together hold a search's circle are its **covering**.

{{figure: across-street@cover}}

To find a neighbour's string, move the point one cell's width and encode that point. Editing letters of Maya's string won't get there: Ember's shares only its first.

You may have heard "the cell and its eight neighbours". That's enough only when the radius is no longer than the cell's shorter side. Maya's kilometre is longer than her cell is tall, so her circle's box touches about {{cover_cells}}.

That costs a dozen-odd prefix reads per search instead of one, and the box's corners are read and thrown away. Every cell is also the same size everywhere. Before asking what size, look at how much a search reads.

## Step 4: Answer every search from memory {#in-memory}

Take a quiet suburb. A search there reads about {{suburb_reads}} from its covering. If every search were a suburb one, the peak would read {{search_rows}}.

One database copy reads about {{db_rows_s}}.

> Think first: Searches read {{search_rows}} at peak, and one database copy reads {{db_rows_s}}. Where should the index live?

Copies of the database would work, at a cost. That takes {{db_copies}}, and every search ships thousands of rows over the network to be filtered and ranked.

A cache, a fast store in memory that keeps answers to repeated reads, does better. Keyed by cell, it would hit often, since searches near Maya read the same cells. But then it's the index in memory, a network hop away, still shipping those rows. If the index fits, it can live inside each search machine instead.

Look at what a search needs about a place: its position, string, kind, rating and hours. That's {{index_bytes}} for the whole catalog. Each place's card, its name, rating, price and thumbnail link, adds {{card_total}}, so a page of results needs no second call.

{{figure: machine-memory@index}}

Together that's {{node_total}}, {{node_share}} of one machine's {{node_memory}} of memory.

So every search machine holds a full copy, a **replica**, and answers any search alone. Checking a place in memory takes about {{score_us}}, with no network in between.

A load balancer in front, a server that spreads requests over the machines, can send each search to any of them.

| Option | Verdict |
|---|---|
| Add copies of the database | Works at a cost: {{db_copies}}, and thousands of rows shipped on every search |
| Cache cells in front of the database | Works at a cost: it hits, but still ships those rows on every search |
| Split the index across machines by area | Works at a cost: it fits on one machine, so the split buys nothing, and the downtown machine gets the busiest searches |
| A full copy in every search machine | Our pick |

The database stays the source of truth, the copy every other one is loaded from. For now, a machine loads every place from it when it starts, and nothing changes after that. We count machines in step 7, once a search is cheap.

In exchange, every change must reach every machine, which step 10 handles. The cell size is still open.

## Step 5: Serve a crowded square and a farm road {#split-cells}

A six-character cell holds {{fixed_dense}} in Linden Square and {{fixed_rural}} on Theo's farm road. {{fig:cell-counts}} puts a suburb between them.

> Think first: The same search runs in Linden Square and on Theo's farm road. With one cell size, what does each read?

{{figure: cell-counts}}

Maya's covering reads {{cover_dense}} to return twenty. Theo's circle holds {{rural_in_radius}}, so his search finds one or two places, maybe no cafe, and must start again, wider.

Smaller cells everywhere only move the problem: Theo's get emptier, and his search starts over more often. Choosing a cell size per search from a density map works, at a cost. The map must be kept up, and a busy street beside a park mixes both.

So let cells split when they fill. The world starts as one cell. When a cell holds more than {{leaf_cap}}, it splits into four, two halvings deeper.

The cells that haven't split are the leaves, and every place sits in exactly one leaf.

{{figure: filling-cell}}

This is a **quadtree**: a tree of cells in which a cell that fills splits into four. Leaves end up about {{dense_leaf_m}} across in Linden Square and {{rural_leaf_km}} across on the farm road.

The tree lives in each search machine's memory. Step 2's string now only tells a place which way to go down the tree to its leaf.

> Know first: a priority queue hands back its smallest item first, however items arrive. Here, the item is a leaf and the size is its distance from Maya.

A search walks the leaves nearest first. It measures each leaf by the distance from Maya to its nearest point, and keeps the leaves to visit in a priority queue. It reads each leaf, keeps the twenty nearest places so far, and stops when all twenty are nearer than any leaf left.

The walk skips anything outside the radius. If it ends short of a page, it carries on outward and marks those places with their distance.

{{figure: square-and-farm}}

Ember, across the edge, is found by distance alone, so step 3's list of neighbours goes. Maya's search reads a few leaves. Theo's carries on until it has twenty places of any kind, about {{rural_radius}} out; cafes alone need a much longer walk.

Keeping the tree up has a price as places open and close. A leaf splits above {{leaf_cap}}. It joins its three siblings, the cells split from the same parent, only when the four together hold well under it. Otherwise a leaf at the limit would split and join every time a food stall opens and closes.

Nearest first is right for distance. But results mix distance with rating, and the best cafe may be farther.

## Step 6: Rank by distance and rating {#rank}

Around Maya there are three cafes:

- Ember, 70 m away, with 3.6 stars from 400 reviews.
- Wren, 180 m away and new, with 5.0 from 3.
- Harbor, 250 m away, with 4.7 from 2,000.

Distance alone puts Harbor last. Stars alone put Wren first, on three reviews.

> Think first: Wren has three five-star reviews. Harbor has two thousand averaging a little less, and is a bit farther. Which comes first, and why?

{{figure: three-cafes@stars}}

Three reviews say little. A new cafe could ask three friends and rate itself to the top. Dropping places with few reviews is no better: a new cafe could never be found, so it would never get reviews.

So make the rating fair. Pull each place's stars toward the average of all places, as if it had {{prior_reviews}} extra reviews at {{mean_stars}}. Three real reviews barely move it, and two thousand outweigh it. That's a **Bayesian average**: a rating pulled toward the average until it has enough reviews.

```text
fair rating = (average × extra + stars × reviews) / (extra + reviews)
```

{{figure: fair-by-reviews}}

Here "extra" is {{prior_reviews}} and "average" is {{mean_stars}}. Then weigh distance. A distance factor halves a place's score at {{half_m}} for a one-kilometre search, and a place right beside Maya keeps all of it. Below, "half" is that distance.

```text
distance factor = half / (half + metres away)
score           = fair rating × distance factor
```

Ember's fair rating stays near its stars, at 3.61. Wren's falls toward the average, to 3.96. Harbor's barely moves, at 4.69.

Times their distance factors, the scores are Ember 3.07, Harbor 2.89 and Wren 2.73.

{{figure: three-cafes@score}}

Harbor beats Wren, though it's farther. Ember still comes first, because it's right across the street.

| Option | Verdict |
|---|---|
| Sort by stars, then by distance | Breaks: Wren leads on three reviews, and distance hardly counts |
| Sort by distance, then by stars | Breaks: stars only break ties, so a poor cafe next door beats a loved one a block away |
| Fair rating times a distance factor | Our pick |

Ratings change with reviews. Once a day a job works out each place's new count and stars, and writes them into its row, trickled over the day. The fair rating goes into the index with them. So ratings can be a day old, while an owner's edits show within a minute.

Now the order isn't by distance, so the walk can't stop at the twentieth nearest place. A better cafe may be farther, and Linden Square's circle holds {{dense_in_radius}}: the problem from the start.

## Step 7: Rank a crowded square without scoring it all {#cell-bounds}

Maya's circle holds {{dense_in_radius}}. Scoring them all takes {{dense_scan_ms}} of one core, one of a machine's processors.

> Think first: Maya's circle holds {{dense_in_radius}} and she wants twenty. Which ones must a search look at?

That's over the {{latency_ms}} a search may take, before any other work. Splitting the scoring across cores cuts the wait, not the work: if every search were downtown, the peak would keep {{scan_cores}} busy.

Scoring only the nearest few hundred is fast, but wrong. Harbor and other loved places a little farther out never get a chance.

From now on, a cell is any cell of the tree: a leaf, or a parent of four. Each cell keeps the best fair rating of any place inside it. Picture that best place standing at the cell's point nearest Maya. Its score there is the most any place in the cell could get: the cell's bound.

Open cells by their bound, best first, and keep the best twenty places so far. Stop when the twentieth beats every bound left. A cell wholly outside the radius is never opened. No unopened cell can hold a better place, so the page is exact.

{{figure: square-cells@leaves}}

Take four leaves near Maya and a page of two, to keep it small. Ember's leaf has the highest bound, so it opens first: Ember scores 3.07. Harbor's opens next: Harbor scores 2.89.

{{figure: square-cells@stop}}

Wren's leaf has a bound of 2.83. Even a place at its nearest point with its best rating can't beat Harbor's 2.89, the page's last score. So Wren's leaf and the far one stay shut. This is **branch and bound**: open cells by the best score they could hold, and stop when none left can win.

Back in Linden Square, say the twentieth place, of any kind, has a fair rating of {{page_quality}} at {{page_dist_m}}. The best rating nearby is {{top_quality}}.

Then the walk stops within about {{prune_m}}, having read about {{read_places}}. That's the problem from the start, answered. A search for one kind reads further, as step 8 shows.

{{figure: crowded-square@read}}

Some searches can't stop early, such as one where nothing nearby is any good. So a search opens at most {{leaf_budget}}. A capped search returns the best of what it read, in order, and may miss a better place farther out.

Now a search is cheap, so we can count machines. One machine serves {{node_searches}} at half its cores, leaving room for a burst. The peak of {{peak_qps}} needs {{nodes}}, with one spare. If a machine dies, the load balancer's health check drops it within seconds, and the spare takes its share.

Each cell's best rating must now follow rating changes up the tree. And Maya wants only cafes, and only open ones.

## Step 8: Show only what's open now {#filters}

At 3:00 at night Maya searches for cafes open now. The best twenty by score are all closed.

> Think first: At night the best twenty cafes near Maya are closed. When does the search drop them?

If the search filters the finished page, the page comes back empty, though open cafes exist a little farther away.

{{figure: night-search@after}}

So test the kind and open now while collecting, not after. A closed place never enters the twenty, and the walk keeps going in search of twenty open cafes.

{{figure: night-search@during}}

The bound must change too. A cell whose best place is a restaurant would promise too much to a cafe search. The search would open it and find no cafe good enough.

So each cell keeps nine best ratings: one for all places and one for each of eight broad kinds. A cafe search's bound uses the best cafe.

{{figure: cell-groups}}

Open now is worked out at search time, from the place's hours in its own time zone, by the search machine's clock. Storing an open-now flag on every place would work, at a cost. Every place opens and closes about twice a day, so that's {{open_writes}}, each a change every machine must apply.

| Option | Verdict |
|---|---|
| Filter the finished page | Breaks: at night the page is empty though open cafes exist |
| Store an open-now flag on every place | Works at a cost: {{open_writes}}, each a change every machine applies |
| Test while collecting, with hours worked out at search time | Our pick |

The bests per kind add {{bound_bytes}} of memory, a sliver beside the cards.

{{figure: machine-memory@bests}}

Open now can't tighten a bound, so a night search opens more cells. Downtown, its cap of {{leaf_budget}} reaches only a few hundred metres, so it may stop inside Maya's radius. Then she gets the open cafes it found, in order, under a line: "showing the open cafes closest by".

The page of cards is done. Now Maya taps Harbor to see its page.

## Step 9: Open a place's page {#place-pages}

Each search leads to {{views_per_search}}, so {{page_qps}} at the peak. A page is a full record with hours, photos and recent reviews. Search machines hold only cards.

> Think first: Maya taps Harbor. Where does its page come from, and what do we cache?

A place service reads pages from the database, which holds the full records. Reading the database for every page works, at a cost: every open is a database read, for records that rarely change.

So put a cache in front, keeping whole pages by place id.

A read tries the cache first. On a miss, a read the cache can't answer, it reads the database and fills the cache. This pattern is **cache-aside**.

{{figure: harbor-page}}

With {{page_hit}} of reads answered by the cache, the database sees {{page_db_reads}}. Photos come from an edge cache near the person, such as a CDN: servers spread across many cities that keep copies of files.

Caching search results by location saves little. A search from memory costs only about {{read_ms}} of scoring. And exact points never repeat. Rounding them would hand her friend a block away Maya's page: its distances could be measured again, but its twenty were picked for Maya's spot.

{{figure: block-apart}}

| Option | Verdict |
|---|---|
| Cache search results by location | Breaks: points never repeat, and a rounded page was picked for another spot |
| Read the database for every page | Works at a cost: a database read per open |
| Cache whole pages by place id | Our pick |

Pages can go stale, though, when their place changes. One morning, Ember closes for good.

## Step 10: Show a closed place within a minute {#changes}

At 9:00 Ember's owner closes it for good. Every search machine loaded Ember when it started. So at 9:10, Maya's friend is sent to a locked door. Ember must drop out within {{fresh_s}}.

> Think first: Ember closes for good at 9:00. How does every search machine stop showing it within a minute?

Rebuilding the index every night means people walk to a locked door all day. Having the place service send each change to every machine is fragile: a machine that's down misses it for good, and two changes can arrive out of order. Asking the database inside every search brings back the cost step 4 removed.

{{figure: ember-closes}}

So every change goes through the database first. The owner app sends the close to the place service, which commits it: the database saves it for good. The database copies each commit to a standby, a second copy ready to take over, before it answers. So if the standby takes over, no change an owner was told was saved is lost.

Then a change log carries it, read from the database's own log of commits, so it holds every change in commit order. It's called **change data capture**: reading every committed change from the database's log and passing it on.

1. Each change carries the whole new row, with a version that goes up by one on every change.
2. Every search machine reads the log in order. One writer, a single thread, applies the changes.
3. To apply a change, the writer copies the cell, changes the copy, and swaps it in. A search sees the old cell or the new one, never half.
4. It also fixes the cell's best ratings, and its parents' up the tree. A closed place or a lower rating can lower a best.
5. A repeat, or a version older than the one it holds, does nothing.
6. To find a place's leaf, even after it moves, each machine keeps a table from place id to leaf. At {{id_map_bytes}}, everything still fits.

{{figure: cell-swap}}

Ember is marked closed, not deleted. Deleting its row would make its page and reviews vanish, and the change would have no version to order it by.

The place service reads the log too, and drops old pages. But a plain delete races with a slow read. A race is two things happening at once, where the order decides the result.

{{figure: late-refill}}

Here a page read began just before the close and got Ember's old row. Then the log's change deleted the cached page. Then the slow read filled the cache with the old page.

To stop this, the delete leaves Ember's new version in the cache. A fill is a script, a small program the cache runs as one step. It writes the page only if its version is newer, so the old fill is refused. Cached pages also expire after an hour, in case anything slips past.

To measure lag, the database writes a heartbeat row every few seconds, and each machine checks the age of the last one it applied. A machine more than half a minute behind leaves the load balancer until it catches up. Only one may be out at a time, the spare's worth. If more lag, they keep serving, a little stale, and an alert goes out.

Every machine applies every change, about {{change_rate}}, a light load. The log is one more system to run, and it's ordered, so a burst waits in line. That's why step 6's rating job trickles its writes: a day's ratings at once would hold Ember's close past a minute.

One gap is left. A machine that restarts loads everything from the database, and misses changes made while it loads.

## Step 11: Start a machine without the database {#restart}

At 9:30 one search machine restarts with empty memory. Reading every place from the database takes {{db_load_min}}. That's a heavy read on the store that owners write to, and a deploy, a release of new code, restarts every machine.

> Think first: A search machine restarts at 9:30 with nothing in memory. What does it do before it serves?

Loading from the database is slow, and changes made while it loads are missing: Ember's close could come back. Serving while it catches up is no better, since for a while its searches show closed places.

So an index builder follows the log, just as a search machine does. Every {{snapshot_min}}, it saves a **snapshot**: a saved copy of its index, with its log position, how far through the log it had read.

{{figure: load-times}}

A restarted machine loads the latest snapshot in about {{copy_load_s}}. It replays the log, applying each change since the snapshot's position. It joins the load balancer once it's within a few seconds of the log's end.

{{figure: machine-restarts}}

The latest snapshot is from 8:30, before Ember closed. So the replay applies the close before the machine serves anyone.

The price: the log keeps changes for days, far longer than the gap between snapshots, and the snapshots take storage. And with one spare machine, a deploy restarts machines one at a time.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one search, end to end.

{{figure: flow-search}}

1. Maya's phone sends her location, the radius, the kind cafe and open now.
2. A load balancer passes the search to any search machine that's up to date.
3. The machine opens the cells nearest Maya by their best possible score, using the best cafe rating each holds.
4. It scores each cafe it reads, skips the ones closed by their hours, and keeps the best twenty.
5. It stops when the twentieth beats every cell left, and returns twenty cards in one reply.
6. Maya taps Harbor. The place service answers from the page cache, and the photos come from the edge cache.

The second is an owner changing a place's hours.

{{figure: flow-change}}

1. Harbor's owner sets new hours, and the place service commits the row with a new version.
2. The change log carries the new row to every search machine and to the place service.
3. The place service deletes Harbor's cached page and keeps the version.
4. Each machine copies Harbor's cell, applies the row, and swaps the copy in.
5. Within a minute, every search works out Harbor's open now from the new hours.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the index, the crowded square, and keeping every copy fresh. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the radius, the ranking, how fresh, how uneven |
| 8 | Steps 1 to 3: a box query, cell strings, the cells a circle touches |
| 12 | Steps 4 and 5: the index in memory, cells that split |
| 12 | Steps 6 to 8: a fair rating, the bound per cell, filters |
| 8 | Steps 9 to 11: pages, changes through a log, restarts |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something. Here, that's the rows a search reads, the index's memory, and the scoring time in Linden Square.

Expect a push on one of these. Each is answered under Go deeper.

- Maya widens her search to five kilometres downtown. What changes?
- What happens to a leaf at its limit, or a mall with hundreds of places in one spot?
- How does the next page work?
- The catalog grows tenfold. What leaves memory first?
- The change log stops for ten minutes. What do people see?

What each level should show:

{{levels}}

## Recap {#recap}

We built the index a piece at a time, each piece fixing a search that went wrong. Then the system grew around it.

1. A box query read a band around the planet: a string per cell gave neighbours a shared prefix.
2. The cafe across an edge: read every cell the circle touches.
3. Too many rows a second: the index and cards in memory, on every machine.
4. A crowded square and a farm road: cells that split when they fill, walked nearest first.
5. A loved cafe a little farther: a fair rating times a distance factor.
6. A crowded circle: each cell's best rating bounds it, so the walk stops early and the page is exact.
7. Night: filter while collecting, with nine bests per cell.
8. Pages: a cache by place id. Changes: a log of commits to every machine. Restarts: snapshots and a replay.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A five-kilometre search downtown {#wide-radius}

Maya widens her circle to five kilometres. It now holds over a million places, and the walk mustn't wander through them.

The half distance grows with the radius. For a one-kilometre search a score halves at {{half_m}}; for five kilometres it halves at five times that. So a place two kilometres off still counts, as Maya asked.

{{figure: wide-walk}}

That makes the bound fall far more slowly. Take step 7's downtown page again. The walk now reads about {{wide_read_places}} before it can stop, against {{read_places}} for one kilometre.

That's close to what the cap of {{leaf_budget}} allows. It still stops well inside the circle, but a busier page ends at the cap: in order, though no longer provably exact.

A sort by rating alone, with distance only as a limit, is the hard case. Every cell in the circle could hold the best place, so bounds barely help. Then the search leans on the cap, and on each cell's best rating: it opens the best-rated cells first, wherever they are.

### A leaf at its limit {#leaf-limit}

A leaf splits above {{leaf_cap}}. If it also joined the moment its four children fell back to the limit, one food stall opening and closing would split and join it all day.

{{figure: split-join}}

So the four join only when together they hold well under the limit, say half. Between the two counts, a leaf stays as it is.

A mall can put hundreds of places at one point. Splitting never separates them, so the tree would split forever. Cap the depth, and let a leaf at the deepest level hold any number.

A food truck that moves is a change like any other: its row gets a new position and version. Each machine finds the old leaf through its table from id to leaf, removes the truck there and adds it to the new leaf, as one swap. If that splits or joins a leaf, the machine builds the new subtree aside and swaps it in whole.

### The next page {#next-page}

Maya scrolls for more. The next page is not "skip the first twenty". By then, places may have opened or closed, and the order may have moved.

So the first page ends with a **cursor**: a marker holding the last score and place id. The next search runs the same walk and keeps only places that rank after that marker. Two places with the same score are ordered by id, so none is skipped or shown twice.

The cursor also carries the location, radius and filters, so page two runs the same search. If a place changes between pages, it may show on both, or on neither. That's fine for a list of cafes.

Page two costs about as much as a search for two pages, so deep pages hit the cap.

### Ten times the places {#bigger-catalog}

With ten times the places, the index, cards and best ratings take {{tenfold_total}}, more than one machine's memory.

{{figure: machine-memory@tenfold}}

The cards go first, since they're the biggest part and needed only for the final twenty. Keep them in a cache beside the search machines, and fetch twenty per search in one read. The index itself stays in memory.

Only when the index alone outgrows a machine does splitting by area start to pay. Then each machine holds one set of areas, with a copy or two of each. A search asks the machines whose areas its circle touches, and merges their pages.

### When the change log stops {#log-stops}

Say the change log stops for ten minutes. Search machines keep serving what they have, a little stale. A new place doesn't show, and a closed one still does.

This is why lag is measured by heartbeat. Every machine has read to the log's end, so by that measure none is behind. But every machine's last heartbeat ages at once. The load balancer takes out only one, so the rest keep serving, and an alert goes out.

{{figure: log-pause}}

Place pages still work. A page whose place changed stays old in the cache until it expires, within the hour. Owners' changes still commit to the database, so nothing is lost.

When the log comes back, each machine applies the backlog in order. Changes are small, so a few minutes of them apply in seconds. A machine that restarts meanwhile loads an older snapshot and replays further back, which the log's days of history allow.

### Several regions {#regions}

People in another continent would wait on every search crossing an ocean. So run a search fleet in each region, a group of data centres in one part of the world. Each fleet is fed by its own copy of the change log.

Writes still go to the region that holds the database, so an owner abroad waits a little longer to save. Searches everywhere stay local. A change reaches far regions a second or so later, well inside the minute.

### Other ways {#other-ways}

Many databases have a spatial index of their own that answers "within this circle" directly. It suits a catalog one database can serve, but not the in-memory bounds this design needs.

A **space-filling curve** is a path through every cell of a map that keeps most neighbours close in its order. Cell strings follow one such curve, with jumps at the early halvings, as step 3 found. Other curves jump less, but every curve jumps somewhere, so the covering stays.

Hexagon cells have six neighbours, all the same distance away, which suits rings of distance. Square cells split into four more simply, which suits a tree.

Search by a dish near you needs a text index as well, with each word's places and the distance applied after.

Ranking that's personal to each person runs as a second pass: the walk finds the best hundred, and a learned model re-orders them.
