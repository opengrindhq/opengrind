## The question {#question}

Website owners want to know how many people read their pages, and where those readers came from. Build the service that tells them. Each page opened sends us a small signal, and the owner's dashboard is at most two minutes old. And we may store nothing that identifies a person.

{{figure: question}}

We'll follow one blog. Mira bakes, and writes a blog called Crumb. Her spring newsletter links to two recipes. Leo, in Portugal, opens the first at 10:05, then goes back to the newsletter and opens the second.

{{figure: five-visits@visits}}

{{fig:five-visits}} shows five visits, two of them Leo's. So four people came. Here's the problem to keep in mind: how can we count Leo once, if we may not remember Leo? Steps 10 and 11 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Is a visit one page opened, or one person's whole stay? | One page opened. Two pages opened by Leo are two visits. |
| Do owners want to know how many different people came, too? | Yes, visitors per day. An estimate within about 1% is fine on a big site. |
| How can we tell people apart, if we may store nothing that identifies them? | For one day, on one site, is fine. Nothing we store may lead back to a person, or follow them to another day or site. |
| How current must the dashboard be? | Within two minutes. It should say how old its numbers are. |
| Which filters can owners combine? | Any of page, source, country, campaign and device, over the last {{combo_months}}. |
| Must every single visit be counted? | No. Some browsers block the script, and that's fine. But one visit must not count twice. |

So an owner sees visits and visitors per day, with the top pages, sources, countries, campaigns and devices. They can filter by any mix of those. And their own page never waits for us, even when we're down.

We're not building a way to follow one person across days, devices or sites, since the privacy rule forbids it. We also leave out funnels, which are steps a visitor takes in order, and events other than a page opened.

## The numbers that matter {#numbers}

Three numbers shape this design. Each comes back in the step it decides.

| Number | What it decides |
|---|---|
| {{month_visits}} in a month on the busiest site | Too many to add up each time a dashboard opens, so we add them up beforehand (step 3). |
| {{peak_visits}} at peak, over all sites | Too many to write one at a time, so they're added up in memory first (step 6). |
| {{promise_s}}, the oldest a dashboard may be | How long a count may wait on the way, added over every stop (step 9). |

{{all-numbers}}

## Step 1: Count a page being opened {#one-signal}

Mira wants to know how often each page of her blog was opened today. Right now she knows nothing.

> Think first: Mira can change her blog's pages, but not her hosting. What's the least that tells us a page was opened?

She pastes one line into her pages. It loads our script, a small file, after the page itself has loaded. The script sends a **beacon**: one small request that waits for no answer. It carries the page's address, and the address Leo came from, if there was one.

Our server adds a row to a visits table.

{{figure: visit-row}}

Mira's dashboard counts today's rows for each page.

```sql
SELECT page, COUNT(*) AS visits
FROM visits
WHERE site = 'crumb' AND day = '2026-04-12'
GROUP BY page
ORDER BY visits DESC;
```

It says 3 for /sourdough and 2 for /rye.

We could instead read what her blog's own server writes down about each request. But most owners can't reach those records. And a page served from a copy near the visitor never shows up in them.

If we're down, Mira's page still opens, and we miss the visit. The script never tries again, so a lost beacon is a lost visit. So is a browser that blocks our script. We agreed to both.

But look again at {{fig:visit-row}}. It holds whatever each browser sent, and that says a lot about Leo.

## Step 2: Keep only what the dashboard needs {#trim}

Leo's row holds his IP address, which is his network address, and the exact version of his browser. Mira's newsletter also put his email into the link he clicked. We may store nothing that identifies him.

> Think first: The server must see Leo's IP address to answer him. Which parts of his request do we write down?

Trim the request in memory, before anything is written. {{fig:trimmed}} goes through it field by field.

{{figure: trimmed}}

The IP address becomes a country. Our server looks it up in a file of its own, so the address is never sent to anyone else. The browser's description is cut down to "phone" or "computer".

Leo came from his email app and not from another site, so his source is "direct". For a visitor from another site, we'd keep that site's name only.

From the page's address we keep the path, /sourdough, and the campaign. A visit has a campaign only when its own page's address carries one. Both links in the newsletter do.

What matters is which list we write. There are three ways to do it.

| Option | Verdict |
|---|---|
| Save the whole request, and remove private fields each night | Breaks: it's stored for a day, and in the backups after that |
| List the private fields, and drop those | Breaks: the next site puts a phone number in a parameter that isn't on the list |
| List the fields we keep, and drop the rest before saving | Our pick |

This is **data minimization**. Anything new a browser starts to send is dropped by default. A web server usually also keeps its own record of each request, IP address included. Ours has to leave the address out.

A path can give someone away too, such as /u/leo@mail.example. So the collector hides any part that looks like an email address or a long id, and saves /u/hidden. It can't spot a plain name, as in /team/leo. Go deeper has a rule for those.

What we drop is gone. If Mira asks for cities a year from now, this year has none.

The table is safe to keep now. But it still gets one row for every visit, for ever.

## Step 3: Open a month of visits at once {#day-rows}

The busiest site gets {{month_visits}} in a month. Adding those up row by row takes {{month_scan}}, each time its dashboard opens.

> Think first: The busiest site has {{month_visits}}. Its owner opens the dashboard many times a day. What should we add up, and when?

Add up as the visits come in. Keep one row per site, page and day, with a count. When Leo opens /sourdough, the row for Crumb, /sourdough and today goes up by one.

```sql
INSERT INTO day_counts (site, day, page, visits)
VALUES ('crumb', '2026-04-12', '/sourdough', 1)
ON CONFLICT (site, day, page)
DO UPDATE SET visits = day_counts.visits + 1;
```

The statement makes the row if it's new, and otherwise adds one to it. This is a **rollup**: counts added up ahead of time, in place of the rows they came from.

{{figure: month-work}}

Now the busiest site's month is {{month_rows}}, one per page per day, however many visits it had.

An index, a sorted list that finds rows fast, wouldn't be enough: the dashboard still has to add up every row it finds. A database built for adding up, which step 5 brings in, takes seconds in place of minutes. But it repeats the work on every open, and keeps a row for every step each visitor took.

The day is the day in the site's own time zone. Mira sets it once, and it's kept in the site's settings.

The cost is that we can only answer what we counted. The visits are gone, so a question we didn't think of can't be asked about the past. And so far we know only pages and days.

## Step 4: Show sources, countries and campaigns {#panels}

Mira also wants her top sources, countries, campaigns and devices, next to her top pages. Our rows can't say where anyone came from.

> Think first: We have a count per page per day. What do we add so Mira sees the top countries and campaigns too?

Each of these is a **dimension**: one way to split the same visits. So keep the same kind of row for each. A row now says which dimension it counts, and which value.

| site | day | dimension | value | visits |
|---|---|---|---|---|
| crumb | 2026-04-12 | page | /sourdough | 3 |
| crumb | 2026-04-12 | country | Portugal | 3 |
| crumb | 2026-04-12 | campaign | spring | 3 |
| crumb | 2026-04-12 | all | all | 5 |

Leo's visit to /sourdough adds one to six rows: one for each of the five dimensions, and one for the site's total. Mira's first screen reads one site's rows for the days she picked, and every panel is there.

{{figure: five-visits@totals}}

{{fig:five-visits}} shows two of those dimensions. Each total is right: 3 visits from Portugal, and 3 from the spring campaign. But the squares in the middle are empty. No row knows how country and campaign go together.

## Step 5: Filter by country and campaign together {#filters}

Mira asks how many visits from Portugal came from the spring campaign. Her panels say Portugal 3 and spring 3, out of 5. The answer could be 1, 2 or 3.

> Think first: The panels say Portugal 3 and spring 3, out of 5 visits. How many came from Portugal on the spring campaign?

Two totals can't say how much they overlap. So keep the dimensions together, with one more row for each combination that happened. Leo's first visit adds one to this row:

```text
crumb, 2026-04-12, /sourdough, direct, Portugal, spring, phone: 1
```

A filter adds up the rows that match it. Any mix of dimensions works.

{{figure: five-visits@combinations}}

{{fig:five-visits}} cuts the rows down to two columns. Portugal and spring is 2, both of them Leo's. And Portugal alone is 2 + 1 = 3, which matches its total.

| Option | Verdict |
|---|---|
| Multiply the shares: 3 of 5, times 3 of 5 | Breaks: it guesses 1.8 visits, as if country and campaign had nothing to do with each other |
| Keep a total for every pair of dimensions | Works at a cost: ten more rows to add to for each visit, and a filter on three still fails |
| Keep one row per combination that happened | Our pick |

There are far more combinations than totals. The busiest site has {{combo_month}} of them in a month, against {{month_rows}} for its pages.

We only ever add those rows up. So both kinds of row move to a **column store**, a database that keeps each column together on disk. A filter on country and campaign reads only the columns it needs, and skips the rest.

Adding up the busiest site's month then takes {{combo_scan}}. Mira's first screen still reads the small totals, so only a filter pays for this.

We keep combinations for {{combo_months}}, so that a month can be compared with the same month a year ago. Totals are small, and stay as long as the site does.

Everything Mira asked about visits now has an answer. But a column store is slow at small writes, and we give it one for every visit.

## Step 6: Take the busiest hour {#batches}

At peak, {{peak_visits}} arrive. A column store takes only {{store_inserts}} on one machine, though each write can hold many thousands of rows.

> Think first: We get {{peak_visits}}. The store takes {{store_inserts}} on a machine, but each can be huge. What now?

Add up first, then write. The one server that took every beacon so far becomes {{collectors}}: copies of it behind a load balancer, which shares the visits out among them. Each collector counts what it gets in memory for {{batch_s}}. Then it writes everything as one batch, as {{fig:many-to-one}} shows.

{{figure: many-to-one}}

This is **batching**. A batch has a row for each total and each combination, with its count. A thousand visits to one page become one row that says 1,000. So a batch grows with the number of different combinations, not with the number of visits.

The same combination comes back in the next batch, as another row. The store merges such rows in the background, and a read adds up any that are left.

| Option | Verdict |
|---|---|
| Write each visit on its own, over enough machines | Works at a cost: {{store_machines}}, to write one visit at a time |
| Go back to a database that adds one to a row | Breaks: the busiest site's total is still one row |
| Keep that total in 16 rows, add to any one of them, and sum them when read | Works at a cost: every busy row of every site needs it, and there's still a write for each visit |
| Add up in memory, and write a batch | Our pick |

The second one fails because adds to one row wait for each other. The busiest site sends {{busy_site_rate}}, and one row takes about {{row_rate}}.

Dashboards get servers of their own now, so a slow filter never holds up a beacon. The load balancer also sees IP addresses, so it must not write them down either.

A visit now waits up to {{batch_s}} before it counts. And all that time, its count is only in a collector's memory.

## Step 7: Keep visits safe while they wait {#log}

Say the store stops for {{outage_min}} at the busiest hour. Every collector's memory fills up, and {{outage_visits}}, from every site, are gone. A collector that crashes loses its own half minute too, up to {{collector_batch}}. We agreed to lose a beacon here and there, not ten minutes of everyone's.

> Think first: The store stops for {{outage_min}}, and the collectors' memory fills. How do we lose nothing?

Save first, count second. A collector now only trims a visit, and puts it on a **log**, such as Kafka. A log is a saved line of records that other programs read in order, and can read again.

Each visit is copied to several of the log's machines. The log says "saved" only once at least two of them have it. So losing one machine loses no visit that the log has accepted.

Aggregators, which are programs that add up, read the log. They do the counting now, and write the batches.

{{figure: store-stops}}

When the store stops, the aggregators stop reading. The visits wait on the log, which has room for {{log_days}}. When the store is back, reading goes on from where it stopped.

We could leave the counting in the collectors, and have no log to run. But a crash would lose visits, with nothing to read again. And each site's rows would come in pieces, one from every collector.

The log also fixes those pieces. It's cut into {{partitions}}, which are separate lines, and the site decides which one a visit goes to. One aggregator reads each partition. So all of Crumb's visits meet in one place, and come out as one row per combination.

One aggregator takes {{aggregator_rate}}, far more than the busiest site sends. At half load, the peak needs {{aggregators}}.

The other half is for catching up. When the store is back, {{outage_visits}} are waiting and new ones still arrive. The aggregators get through them in about {{catch_up_min}}. Until then the dashboard is behind, and step 9 makes it say so.

There are many more partitions than aggregators. So when an aggregator dies, its work moves to the others in small pieces. Together the aggregators make about {{batch_writes}}, well within one machine's limit.

Two things can go wrong on the way in.

- The log may take a visit, and its answer gets lost. The collector then sends the visit again. The log numbers each collector's records and drops a repeat, so the visit isn't on it twice.
- The log may not be reachable at all. A collector then holds a few seconds of visits in memory, and drops the rest. The dashboard reads low for that time, and owners' pages go on as before.

The visits are safe now. But an aggregator can still die halfway through a batch.

## Step 8: Count each visit once after a crash {#same-batch}

An aggregator writes a batch with 40 visits to /sourdough. It dies before it notes how far it had read. The one that replaces it reads the same 40, and writes them again.

> Think first: An aggregator wrote its counts, then died before noting its place in the log. What does the next one do?

{{figure: crash-twice}}

So the dashboard says 80. Noting the place first is no better: a crash in between would then lose the 40. Either order leaves a gap between two writes.

So make them one write. Each batch says which records it covers, here from 1,200 to 1,700. The store adds the batch and moves that partition's saved place in one step: both happen, or neither does.

The saved place is called a **checkpoint**. A new aggregator asks the store for it, and starts there.

{{figure: crash-once}}

One more case. The first aggregator was only stuck, and wakes up after it has been replaced. It still holds the same batch.

{{figure: stuck-batch}}

The step that saves a batch also checks where the saved place is. The old batch starts at 1,200, and the place is already 1,700. So the store refuses it, and nothing counts twice.

Giving every visit an id, and checking each one, would work at a cost. We'd have to remember an id for every visit of the day.

The store has to save two things in one step, so all of one partition's rows live on one machine of it. Not every column store can do this.

With one that can't, each batch first goes in as a part of its own. A small table in an ordinary database then lists the batch as finished. Until it's listed, reads skip that part, and the store may not merge it with other rows. So a batch left by a crash is never counted, and the next aggregator's copy is.

The saved place lives in that small table too. Listing a batch checks the place and moves it, all in one step. So a stuck aggregator is still refused.

The counts are now right after a crash. But they're late, because the new aggregator has to read again. Does Mira know?

## Step 9: Say how old the numbers are {#as-of}

One evening, counting falls ten minutes behind. Mira sends a second newsletter at 10:16. At 10:25 her dashboard hasn't moved, and it looks as if nobody came.

> Think first: Counting falls ten minutes behind. What does Mira see, and what should she see?

{{figure: stopped-clock}}

Show the time the counts reach. Each batch also saves the time up to which its partition has been read, even when it holds no visits. The dashboard prints it: "as of 10:15".

When counting falls behind, that time stops moving. Mira sees old numbers marked as old, not a newsletter that failed.

We watch the same gap. How far the readers of a log are behind its newest record is the **consumer lag**. An alarm calls us when it passes {{lag_alert_s}}.

Now check the promise of {{promise_s}}. Add up every wait at its slowest, not one of them at its average. An open dashboard asks again every {{refresh_s}}, so that wait counts too.

{{figure: wait-sum}}

Sending, the batch, the write and the next look come to {{normal_age}}. With a crash in the middle it's {{crash_age}}. Both fit.

Pushing each visit straight to Mira's screen would be faster, and works at a cost. It's a second count to keep right, and it disagrees with the first after every crash.

So the numbers are never live to the second. And when counting stops, the dashboard is honest but old. One number is still missing: how many different people came.

## Step 10: Tell visitors apart for one day {#daily-token}

Leo opened two pages. That's two visits, but one visitor. And in step 2 we dropped everything that could tell us both were Leo.

> Think first: Leo opens two pages today and comes back tomorrow. How do we count him once today, and know nothing about him tomorrow?

The collector does see Leo's IP address and browser, for the moment it takes to handle his beacon.

> Know first: a hash is a function that turns any text into a fixed code. The same text always gives the same code, and nobody can run it backwards.

Hashing his IP address isn't enough. There are only {{ipv4_addresses}} of the older kind, IPv4, so one machine can hash them all in {{try_all}} and look Leo's up. There are far more of the newer kind, IPv6. But anyone who already knows Leo's address needs only one try.

So the collector mixes in a **salt**: a long secret, picked at random and new every day. It hashes Leo's IP address, his browser's description, the site and the salt together. The result is his token.

{{figure: one-leo}}

Leo gets the same token on both of Crumb's pages. Another site gives him another token, and so does tomorrow's salt. Only the token goes on the log.

Each total and each combination now keeps the set of tokens it has seen, next to its count. The size of that set is its number of visitors.

When the day is over, the salt is deleted. Then nobody can work back from a token, not even us. Changing the salt but keeping the old ones would undo that. Whoever finds last week's salt can hash an address they know with it, and look for that token.

An id kept in Leo's browser, in a cookie, would be simpler. But it comes back for months, and follows him from day to day.

All the collectors need the same salt, or Leo would get a different token from each. So a small service, the salt keeper, hands it out. It keeps the salt in memory on three machines, and never writes it to disk.

The count is an estimate. Two people in one office, with the same browser, count as one. Leo on his phone and his laptop counts as two.

Until the salt is deleted, someone with both the salt and the tokens could check a guess. So the two are never kept together.

Those sets of tokens are long, though. And side by side they show each visitor's whole day.

## Step 11: Count a filter's visitors {#visitor-sketch}

Mira filters by Portugal and spring again. Two rows match, one for /sourdough and one for /rye, and each has 1 visitor. Adding them gives 2. But both are Leo, so only 1 person came.

> Think first: Mira filters by Portugal and spring. Two rows match, with 1 visitor each. How many people came, and what must each row keep to know?

Counts of visitors can't be added up. A filter has to join the sets, so that Leo is in the result once. That's exact, and it costs too much. The busiest site's set for one day is {{token_list_bytes}}, and every row of every site keeps a set of its own.

Keep a **HyperLogLog** in place of each set. It's a small grid of cells that estimates how many different tokens it has seen. It works like this.

1. A token picks one cell. The same token always picks the same one.
2. It offers that cell a number. Half of all tokens offer 1, a quarter offer 2, an eighth offer 3, and so on.
3. The cell keeps the largest number it was ever offered.

So large numbers all over the grid mean that many different tokens came by. And a token that comes again changes nothing.

To join two rows, take the larger number in each cell. That gives exactly the grid we'd have had if every visitor had gone into one.

{{figure: visitor-cells}}

In {{fig:visitor-cells}}, a grid has only four cells. Leo's token picks cell 1 and offers 3, in both rows. Joined, they're unchanged, so it's one visitor.

Then Mira takes the campaign off the filter. Kim's row matches too, a new cell goes up, and that makes two.

Four cells are too few to estimate from. A real grid has {{sketch_cells}}, and is then within {{sketch_error}} about two times in three. That's inside the 1% we agreed on for most days, but not for all.

Each total and each combination gets a grid next to its count. A full grid is {{sketch_bytes}}, and for every combination of the busiest site that would be {{full_grids_day}} a day.

{{figure: grid-size}}

But most combinations see few visitors. So a small row keeps only the cells it has touched, as a short list. One visit touches one cell of its combination, so the lists take at most {{lists_day}} a day.

With that, the sets of tokens go. The tokens are only on the log now, which keeps {{log_days}}.

Three things it costs:

- Joining grids is slower than adding counts. For a filter that matches nearly all of the busiest site's month, it takes up to {{grid_filter_s}}. So the dashboard shows the visits first, and the visitors when they're ready.
- Grids of different days must not be joined, since Leo has a new token each day. A month shows its daily visitors added up, and the dashboard says so. How many different people came in a month we can't tell, and that's the promise we made.
- Until the log drops it, a visit still sits next to its token. So for {{log_days}} we could see what one unnamed visitor read in a day. Few of us may read the log.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Leo's visit to /sourdough, on an ordinary day.

{{figure: flow-visit}}

The collector's clock decides when a visit happened, not Leo's. His phone could be set wrong, and the trip takes about a second.

The second is Mira opening her dashboard, and then filtering.

{{figure: flow-dashboard}}

Here's what each part keeps, and for how long.

{{figure: stores}}

Nowhere on that list is there an IP address, an email or a browser's exact version.

How big does the store get? A visit makes at most one new combination. At {{combo_bytes}} for that and {{pair_bytes}} for its visitor, {{combo_months}} of them take at most {{store_bytes}}.

That's {{store_disks}} at 5 TB each, and as many again for a second copy. The log's partitions are shared out among them. Totals come on top, and grow a little each year.

## In the interview {#interview}

Spend your time on two things: what you store so that any filter has an answer, and how you count people without knowing them. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a visit is, what "current" means, what may be stored |
| 7 | Steps 1 to 3: a beacon, what we keep of it, and a count per page per day |
| 8 | Steps 4 and 5: every panel, then any filter |
| 14 | Steps 6 to 9: the busiest hour, a stopped store, a crash, and "as of" |
| 11 | Steps 10 and 11: a token for one day, and visitors of a filter |

Say early what you throw away, and when. Interviewers listen for the IP address: who sees it, for how long, and whether it's ever written.

Expect a push on one of these. Each is answered under Go deeper.

- A count of one can still point at a person. What do you show?
- Whose midnight ends a day?
- Anyone can send you a beacon. What stops made-up visits?
- What if one site gets too big for one aggregator?
- You lose a store machine, or find a counting bug. What now?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one number on a dashboard, and added a part each time Mira's next question had no answer.

1. A script sends a beacon, and we keep only what the dashboard needs.
2. A month of visits: one count per page per day.
3. Every panel: one count per dimension. Any filter: one count per combination.
4. The busiest hour: add up in memory, and write batches.
5. A stopped store: save visits on a log first, and count second.
6. A crash: save the counts and the place together.
7. Late counts: show the time they reach.
8. People: a token that lasts one day, and a grid that counts tokens without keeping them.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When a count of one points at a person {#small-groups}

A company's site had one visitor from Malta today, and that visitor read /team/leo. The owner knows one person in Malta, and now knows what that person read. Nothing we stored names anyone, and the count still gave them away.

{{figure: small-group}}

So any result with fewer than 5 visitors shows "fewer than 5", in a filter or a panel. Showing a result only when it covers enough people is **k-anonymity**. By this rule, Mira would see "fewer than 5" for most of our own example. We kept its numbers small so that you could check them.

The rule has a gap. If Portugal shows 6 and Portugal on computers shows 5, then one came on a phone. So small numbers above the limit are rounded to the nearest 5. That blurs such a difference, though it doesn't rule out every trick.

Plain names can still hide in the paths we keep. So an owner can set a rule such as "/team/ and anything", and the collector then saves every such page as one. A campaign is kept only if it's short, with plain letters, digits and hyphens. An email address fails that, and is saved as "other".

A tiny page's grid gives away a little too. With one visitor, it shows one cell of one token. So owners see numbers, and never the grids.

### Whose midnight ends a day {#whose-day}

Mira's day ends at her own midnight, so her rows and her salt must end there too. If one salt served the whole world, it would have to live until the date was over everywhere. That's 50 hours, and for most of them Mira's visitors could still be checked against it.

So the salt keeper makes one salt for each time zone, and deletes it a few minutes after midnight there. There are about forty zones, and a salt is a few bytes.

{{figure: salt-days}}

The collector works out the day and picks the salt at the same moment, from its own clock. So a visit just before midnight gets that day's salt and that day's rows, even if it's counted a minute later.

A salt keeper that restarts copies the salts from the other two. If all three stop at once, the salts are lost, because they were never on disk.

The keeper then makes new ones and hands them to every collector. Anyone who comes back after that counts as a new visitor, once. The visits stay right.

When Mira changes her time zone, it starts with the next day. That one day is a few hours shorter or longer. Days already counted stay as they are, since the visits behind them are gone.

### Bots, fake visits and made-up pages {#fake-visits}

Crumb's id is in its pages, where anyone can read it. So anyone can send us beacons, and a program that loads pages sends real ones. We can't stop that, only limit it.

- Most honest bots say what they are in the browser's description, and the collector drops those.
- Each collector counts beacons per IP address in memory for a minute, and drops those past a limit. It never writes the address. An office shares one address, so the limit is generous.
- Someone can send a million page addresses that don't exist, and each would be a new row. So a site has a cap on different pages in a day. Past it, visits still count in the site's total, under the page "other".

A determined person can still raise a count. We say so openly, and don't promise a number free of bots.

### A site too big for one aggregator {#big-site}

One partition holds all of a site's visits, and one aggregator reads it. Say the busiest site has the biggest day of its life, at ten times its usual peak.

{{figure: big-site}}

That's {{surge_rate}}, and one aggregator takes {{aggregator_rate}}. It fits, but only on an aggregator with no other work, and with just {{surge_spare}} to spare.

That's too little after a crash. The replacement starts {{surge_gap_s}} of visits behind, and needs about {{surge_catch_min}} to catch up. One more crash or a short burst in that time can break the promise of {{promise_s}}.

So don't wait until it's full. Once a site's peak passes half of what an aggregator takes, split it by page over a few partitions.

Each one then writes its own part of the site's total and of each country. That's safe, because counts add up and grids join. A read puts the parts together.

The site's "as of" time is now the oldest of its partitions' times.

### Losing a store machine, or a wrong count {#store-lost}

Each store machine has a replica, a second machine that copies every batch. The copying runs a little behind. If the first machine is lost right after it saves a batch, the replica doesn't have it yet.

{{figure: replica-behind}}

But the replica doesn't have the new saved place either, because the batch and the place were saved as one. So it says 1,200, and the aggregator reads the log again from there. Nothing is lost, and nothing counts twice. When the old machine comes back, it copies from the new one, and its own last batch is thrown away.

A wrong count is fixed from the log too. Say we ship a bug on Friday evening, and the aggregators skip every visit without a campaign. We find it on Monday morning.

The rows we have aren't wrong, only too low. So a second group of aggregators reads the log again from Friday evening. It counts only the visits that were skipped, and adds them as new rows. It keeps its own saved place, as in step 8, so a crash adds nothing twice.

It has to start at once. The log keeps {{log_days}}, so on Monday evening Friday evening's visits begin to go. And it needs machines of its own, or today's counts would fall behind.

Swapping whole days for a fresh count is simpler, and it's the only way when the saved counts themselves are wrong. But it needs every visit of the day. On Monday morning the log still has all of Saturday and Sunday, and only part of Friday.

Visits older than the log are gone. A mistake in the trimming can't be fixed at all, because it happens before the log. So we try changes to the trimming on a few sites first.

### Inside a HyperLogLog {#grid-inside}

Why does a large number mean many visitors? Write a token as zeros and ones. Part of it picks the cell. In the rest, count the zeros at the front and add one: that's the number it offers.

One token in eight offers a 3, and about one in a thousand offers a 10. So a cell that holds a 10 has probably been picked by hundreds of tokens.

One cell alone is a bad guess. Leo's token offered a 3, as if several people had come. With thousands of cells, a few lucky tokens hardly matter. The estimate combines all the cells, in a way that gives very large ones less weight.

The error shrinks with the square root of the number of cells. Four times the cells gives half the error, and four times the size.

Small counts are better than that. When most cells are untouched, the number of untouched ones gives the count almost exactly. So a page with a few dozen visitors is nearly always right.

### Bounce rate and time on a page {#stays}

Owners often ask for two more numbers: how many people left after one page, and how long they stayed. Both need a **session**, one visitor's visits that follow each other closely.

{{figure: one-stay}}

The token makes this possible. Crumb's aggregator sees all of Leo's visits today, so it can group them in memory. The stay ends half an hour after his last visit.

Then the aggregator saves only totals: how many stays there were, how many had one page, and the time from first visit to last. Leo's own stay is never written.

Three limits come with it. The time on the last page is unknown, because nothing tells us when he closed it. A stay that crosses midnight is cut in two, since his token changes.

And an open stay lasts longer than one batch, so a crash would lose it. The aggregator therefore saves its open stays too, with each batch, tokens included. It deletes them as they end. So with this feature the store and its replica also hold tokens, for as long as a stay is open.

A very big site, split by page, has one more problem: Leo's two pages may go to two aggregators. Split such a site by token instead. Each page's count then comes in more pieces, but each visitor stays in one place.
