## The question {#question}

An online shop wants each customer to find their way back to things they keep looking at. So every product page gets a strip of up to ten products that this customer has viewed often lately. A view from seconds ago already counts, and a customer can clear the list. Design the system behind that strip.

{{figure: question}}

We'll follow one customer, Priya, who is shopping for camping gear. On day 0, she came back to one Kettle eight times. On day 21, she looked at a Tent in the morning and again in the evening.

Today is day 28. She has looked at the Tent once more, and at a pair of Socks once.

{{figure: twelve-views}}

{{fig:twelve-views}} shows all twelve looks. Here's the problem to keep in mind: in what order should the strip show the three products? Steps 1 to 4 answer it, with nothing but a small table.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Does "frequently viewed" mean all time, or lately? | Lately. Something viewed often this week should beat something viewed often last month. |
| How fast should an old view stop mattering? | Let it lose half its weight every {{fade_days}}. We may tune that later. |
| Where does the list show, and how soon must a view appear in it? | On every product page, up to ten products. A view should count within about {{fresh_target}}. |
| Is a product page the same for everyone today? | Yes. Copies of it are kept on servers near our shoppers. Only this list is personal. |
| Is it a disaster if we lose the odd view? | No, nobody would notice. But a slow product page costs us sales. |
| She reloads a page, or looks again a few minutes later. Is that another view? | No. Looks at the same product count once in {{repeat_gap}}. |
| What happens when a customer clears the list? | It must be gone when we say so, and it must not come back. Lists also go {{keep_days}} after the last view. |

So the system must do four things:

- Show each signed-in customer up to ten products they've viewed often lately.
- Count each look once, and never make the page wait for it.
- Let old views lose weight steadily.
- Show a list only to its owner, and clear it for good when they ask.

We're not recommending products she hasn't seen, or building the catalog, which holds names, prices and pictures. Shoppers who aren't signed in come under Go deeper.

## The numbers that matter {#numbers}

These sizes are assumptions, so say them as assumptions.

At the peak, {{peak_views}} arrive, and each comes with one read of a list. That's too many changes for one database, and it means a saved copy of a list is out of date almost at once.

Someone who shops every day leaves {{views_kept}} on file. No page can add those up each time.

Each list is tiny, but all of them, if full, take {{lists_bytes}}. That needs several servers.

{{all-numbers}}

## Step 1: Show what a customer views most {#one-table}

Priya opens the Tent's page, and nothing on it helps her find the Kettle again.

> Think first: What's the least we can build that shows Priya the products she views most?

One table and one query. Each time the shop's server builds a product page for her, it adds a row: who, which product, and when. {{fig:views-table}} shows some of them.

{{figure: views-table}}

For the strip, the server counts her rows for each product and shows the ten with the most. It leaves out the product whose page she's on.

```sql
-- the strip on the Tent's page
SELECT product, COUNT(*) AS looks
FROM views
WHERE customer = 'Priya' AND product <> 'Tent'
GROUP BY product
ORDER BY looks DESC
LIMIT 10;
```

One count for each product would be smaller. But it forgets when each view happened, and the shop asked for "lately". So we keep the times. A job runs each night and deletes any row older than {{keep_days}}, so a customer who stops coming is forgotten.

For now, the server builds every page itself, and every page she opens counts. Step 5 brings back the shared copies, and step 10 deals with reloads.

It costs one new row, and a count of all her rows, on every page. The order is the trouble. On the Socks' page today, the Kettle leads with 8 looks to the Tent's 3, though she hasn't looked at it for four weeks.

## Step 2: Let old views lose weight {#fade}

Counting looks puts a kettle from last month on top. Sorting by the latest look goes wrong the other way. The Socks and the Tent were both last seen today, so one look counts for as much as three.

> Think first: The Kettle has eight views, all four weeks old. The Tent has three, one of them today. How should we score them?

Give each view a weight that shrinks as it ages. A view from today is worth 1. After {{fade_days}} it's worth half that, and after another {{fade_days}} half again. The time something takes to lose half its value is its **half-life**.

{{figure: fading}}

A product's score is the sum of the weights of its views. Work it out for day 28:

- The Tent has two views that are a week old, at a half each, and one from today. That's 2.
- The Socks have one view from today. That's 1.
- The Kettle has eight views that are four weeks old, at a sixteenth each. That's 0.5.

{{figure: three-orders}}

{{fig:three-orders}} puts this next to the two simpler orders. The Tent leads, as Priya would expect. The query barely changes:

```sql
SELECT product, SUM(POWER(0.5, (:today - day) / 7.0)) AS score  -- 7.0, not 7: part of a week counts
FROM views
WHERE customer = 'Priya'
GROUP BY product
ORDER BY score DESC
LIMIT 10;
```

Why not count only the last 30 days? The Kettle still leads on day 28, then vanishes overnight on day 31. With a half-life, nothing falls off a cliff.

How fast views fade is a choice. Too fast, and the strip is just her latest looks. Too slow, and the Kettle is back.

But every weight changes all the time, so each page has to read every view she has and add them up again.

## Step 3: Stop adding up every view {#running-score}

Someone who shops every day has {{views_kept}} on file. If every page at the peak came from a shopper like that, the pages would add up {{rows_read}}, to show ten products each.

> Think first: Every page adds up all of Priya's views again. What could we save, so that a new view is one small change?

Save the sum. Keep one row for each customer and product, with two values: the score, and the day the score was true. When a view comes in, shrink the saved score for the time that has passed, then add 1.

{{figure: tent-row}}

{{fig:tent-row}} follows the Tent. On day 21, its row says 2. By day 28, one half-life has passed, so that 2 is worth 1.

Today's view adds 1, and the row says 2 as of day 28. The long sum in step 2 gave 2 as well.

The short way and the long sum always agree. In a week, a view worth 1 drops to a half, and a view worth a half drops to a quarter. Each keeps the same share, new or old. So their sum keeps that share too, and we never need the single views again.

The price: the single views are gone, so nobody can ask new questions of them later. And a view now changes a row, where before it only added one.

The page isn't fixed yet, though. The Kettle's row says 8 and the Tent's says 2, because the Kettle's 8 was true on day 0. Two scores from different days can't be compared as they are.

## Step 4: Turn each score into one date {#one-date}

Sorted as saved, the Kettle's 8 beats the Tent's 2. To get the right order, each page would have to read all her rows and shrink every one to today.

> Think first: Every score shrinks every second. Do Priya's products ever change order when she isn't viewing anything?

They don't. Both scores shrink by the same share, so whoever is ahead stays ahead. In {{fig:never-swap}}, three weeks go by without a view, and the Tent is always worth four times the Kettle.

{{figure: never-swap}}

So the order only changes when she views something. We need a number that stays put until then, and a date will do.

Two views today are worth the same as one view {{fade_days}} from now. So file two views from today under that later day, as if they were one. Four views go one more half-life later, because each doubling is one step.

{{figure: rank-dates@tent}}

Follow {{fig:rank-dates}} for the Kettle and the Tent:

- Kettle: eight views on day 0. Eight to four, four to two, two to one is three doublings, or 21 days. It's filed under day 21.
- Tent: two views on day 21 are worth one on day 28. Today's view is on day 28 too. Those two make one more doubling, so it's filed under day 35.

The Socks have one view from today, so they stay on day 28. Call this day a product's rank date: the day on which one single view would be worth the same as all of its views together.

{{figure: rank-dates@order}}

The strip is now her products sorted by rank date, latest first: 35, 28, 21. That's the Tent, the Socks, the Kettle, the same order as in step 2. Days pass, and none of the three numbers has to change.

A new view moves one date. The rule fits in two lines:

```text
worth    = 0.5 ^ ((now - rank_date) / half_life) + 1      -- today's score, plus this view
rank_date = now + half_life * log2(worth)
```

Here `^` means "to the power of", and `log2` counts doublings: log2(8) is 3.

When the old date and today differ, the view adds less than a full half-life to the later one. If Priya looks at the Socks again on day 35, their old view is worth a half. Together that's 1.5, so they move to about day 39, not 42.

This way of scoring is **forward decay**: new views are moved up, in place of shrinking all the old ones. A nightly job that shrinks every saved score would work too. But it rewrites every row of every customer, and no two products swap places.

The database can now help. An index, a sorted copy that a database keeps up to date, holds her rows in order of date. A page reads the first ten and stops.

Two costs come with the date. The half-life is baked into it, so changing the half-life means changing every row. And a wrong clock could file a product far in the future, where it would stay on top. So only our own servers stamp a view, never her phone.

The order is settled. But the server still builds the strip into the page.

## Step 5: Keep her list off the shared page {#own-request}

A product page is the same for everyone, so the shop keeps finished copies of it on a **CDN**, a network of servers near its customers. If we build Priya's strip into the Tent's page, the next person who opens the Tent sees Priya's list.

> Think first: Everyone gets the same stored copy of the Tent's page. How does Priya see her own list on it?

Leave the strip empty in the shared copy. Once the page is on her screen, her browser asks a new list service for the strip, on its own.

{{figure: shared-page}}

We could instead build every page from scratch with the list in it. Then every page waits for the list, to fill one strip.

The list service takes four steps:

1. It finds out who is asking from her signed-in session, the secret her browser holds since she logged in. Her id is never in the web address, or anyone could change it and read someone else's list.
2. It reads her first rows by rank date, a few more than ten, and leaves out the product on this page.
3. It asks the catalog for the names and prices, and drops anything the shop no longer sells.
4. It answers, and marks the answer so that no cache, a store of ready copies, may keep it.

Ten products a strip would mean {{catalog_lookups}} for the catalog at the peak. So the list service asks for all ten in one call. It also keeps each product's name and price for a minute, since those are the same for everyone.

If the strip isn't ready within {{list_timeout}}, the service gives up, and the page has no strip. The page itself never waited. It leaves room for the strip, so nothing jumps when it arrives.

It costs one more request for each page. And it opens a new gap. The stored copy comes from a server near Priya, so our own server never hears that she opened the page. Who records the view?

## Step 6: Record a view without holding the page {#after-page}

Our server doesn't see most pages any more, so it can't add the view. Whatever does must not slow the page. And if the table is down for a minute, a minute of everyone's views shouldn't go with it.

> Think first: Counting a view takes a few steps on our side. How do we make sure the page never waits for them?

The browser reports the view itself, in the background, once the page has been on screen for a second. The report goes to a view service, which stamps it with its own clock and takes the customer from the session.

The view service doesn't touch the table. It puts the view on a **log** and answers.

A log, such as Kafka, is a list of messages that only grows. Each reader works through it at its own pace, and can go back and read it again. Workers, servers that do jobs in the background, read the log and move the rank dates.

| Option | Verdict |
|---|---|
| The view service changes the table itself, then answers | Works at a cost: when the table is slow or down, reports pile up in the service and are lost |
| Save the views and count them in an hourly job | Breaks: a view would show up to an hour late |
| Put views on a log, and let workers apply them | Our pick |

Now a table that's down for a minute costs nobody a view. The views wait in the log, and the workers catch up when it's back.

Does a view still count in time? {{fig:view-path}} adds up the path at a slow moment, when each part takes as long as its slowest one in a hundred. That's {{fresh_slow}}, inside the {{fresh_target}} we promised.

{{figure: view-path}}

Some views get lost. A report that fails on the way isn't sent again, and if the log itself is down, views are dropped until it's back. We accept that, because one view barely moves a list.

No page waits for a view now. But each view still changes a row in one database.

## Step 7: Take a change on almost every page {#in-memory}

At the peak, {{peak_views}} each change a row, and its place in the index. One database takes about {{db_writes}}.

{{figure: write-load}}

> Think first: Far more views arrive than one database can write. Would a cache in front of it help?

It wouldn't. A cache helps when many people read the same thing between two changes. Priya's list is read by one person, and nearly every page she opens changes it.

{{figure: read-then-change}}

In {{fig:read-then-change}}, the copy is old by her second page. And every view still reaches the database.

Splitting the table over ten databases would hold. But that's a lot of work on disk, for a list that may lose a view anyway.

So keep the lists in memory. Stores that work there, such as Redis, have a **sorted set**: a set of items, each with a number, always in the order of the numbers. Priya gets one sorted set, with her products and their rank dates.

{{figure: priya-set}}

A page reads the first few. A view moves one product, as {{fig:priya-set}} shows for the Socks. The store works out the new date and moves the product as one step, so two workers can't overwrite each other's change.

One server takes about {{store_ops}}, read or changed. The peak, with one read and one change for each view, is {{peak_ops}}.

That only just fits. Step 9 will spread the lists over several servers, which leaves room. The views table goes.

Memory costs more than disk, and a crash empties it. So the store saves a copy to disk each day. After a crash, we load the last copy and read the log again from there. The log keeps {{log_days}} of views, enough for a copy that's a day old and a slow repair.

Reading it again means some views arrive twice, and step 10 makes that safe. Memory is now the scarce thing, and a list only ever grows.

## Step 8: Keep each list short {#cap}

In {{keep_days}} alone, someone who shops every day makes {{views_kept}}, of up to as many products. While she stays active, nothing takes them out of her list. We show ten, and hold all the rest in memory.

> Think first: Priya's list grows with every new product she opens, and we show ten. How many should we keep, and which one goes?

Keep at most {{cap}}. When a view adds one more, drop the product with the earliest rank date, in the same step. The set is kept in order, so that product is always the last one, and there's nothing to search for.

{{figure: last-place}}

Two other rules look simpler, and both drop the wrong product.

| Option | Verdict |
|---|---|
| Keep only the ten we show | Breaks: once ten products are worth more than one fresh view, a new one is dropped before it can earn a second |
| Drop the product viewed longest ago | Breaks: eight looks two weeks ago would go, while one glance yesterday stays |
| Keep {{cap}}, drop the earliest rank date | Our pick |

A dropped product ranked behind a hundred others. It can't reach the first ten without new views, and those would put it back in the list.

Whole lists need a limit too. Each one has a **time to live**, a timer after which the store deletes it. It's set to {{keep_days}}, and each view restarts it. That frees the memory of people who left, and keeps the shop's promise to forget.

Each list is small now. All of them together aren't.

## Step 9: Split the lists across servers {#by-customer}

If every list were full, they'd take {{lists_bytes}}. We fill at most {{shard_bytes}} on one server, to leave room for growth and for a restart.

{{figure: memory-size}}

> Think first: The lists don't fit on one server. What do we split them by?

By customer. A **shard** is one server's share of the split data, and we need {{shards}}. A hash, a function that turns any id into an evenly spread number, puts Priya in one of a few thousand slots. Each shard holds a share of the slots, and a server added later takes over some of them.

Her whole list is on one shard, so a page asks one server, and there's nothing to merge.

The log is split into slices the same way. All her views go to one slice, and one worker reads that slice in order.

{{figure: one-place}}

Splitting by product would scatter her list. Each page would have to ask every server, and a famous Tent would swamp one of them.

Here, the Tent has no counter of its own. A million people opening its page change a million different lists, spread over every shard.

One person opens pages too slowly to trouble a server. A script with an account doesn't, so the view service takes at most one report a second from each customer.

Each shard has a **replica**, a second copy on another server, ready to take over. That makes {{servers}}. Memory sets that number. For speed alone, one server would just do.

The servers check on each other all the time. When most of them agree that one has been silent for {{takeover_s}}, its replica takes over. Asking most of them stops one server with a bad connection from starting a takeover.

Until then, shoppers on that shard see no strip, and their views wait in the log. The replica runs a moment behind, so the last few changes can be lost, which is fine for views.

Everything now works when nothing goes wrong. In the last three steps, things go wrong.

## Step 10: Count one look once {#count-once}

Priya opened the Socks once today, at 7:55. A worker moved their date, then stopped before it could note how far it had read. The next worker starts from the last place noted, and reads the same view again. The Socks jump from day 28 to day 35, level with the Tent.

{{figure: read-again@twice}}

> Think first: A worker applied a view, then stopped before noting that it had. The next worker reads it again. What stops it counting twice?

Remember the last look we counted. Next to each list, on the same shard, keep a small table with one time for each product. A view counts only if it comes {{repeat_gap}} or more after that time. Otherwise the shard ignores it.

{{figure: read-again@once}}

The view read twice is ignored, because it isn't later than itself. Applying a view is now **idempotent**: safe to do twice, because the second time changes nothing.

The same rule also covers what the shop asked for. Suppose Priya had reloaded the Socks at 8:00, as in {{fig:counted-looks}}. That would be ignored. If she came back at 9:00, that would count.

{{figure: counted-looks}}

Checking the time, moving the date and saving the new time are one step on the shard. The list and its small table always change together. The cap drops a product from both, and one timer covers both. The {{entry_bytes}} of memory we allowed for each product already include this.

| Option | Verdict |
|---|---|
| Note our place in the log before moving the date | Works at a cost: a crash loses the view, a reload still counts, and we can't safely read the log again |
| Remember every view's id | Works at a cost: {{log_days}} of ids in memory, and a reload has a new id |
| Compare with the last look we counted | Our pick |

A view that arrives after a later look at the same product is dropped too, and that's fine. But there is one other thing a customer sends us, and it's harder to get right.

## Step 11: Keep a cleared list clear {#clear}

That evening, on a tablet she shares, Priya looks at a Ring, a surprise gift. That's at 19:59:58. At 20:00:00 she taps Clear, and we delete her list. At 20:00:01, a worker reaches the Ring's view in the log, and adds it, as {{fig:late-ring}} shows.

{{figure: late-ring@comes-back}}

> Think first: Priya clears her list, and one second later the Ring is back on it. How did it get there, and how do we stop it?

Deleting isn't enough, because the past is still on its way. So leave a note where the list was. A note that says something was deleted, and when, is a **tombstone**.

A clear service handles the tap. It takes Priya from the session and stamps the time. Then her shard empties the list and its small table, and writes the note, all in one step. The note says: ignore every view stamped up to 20:00:10.

That's the time of her tap plus {{clear_margin}}. The margin covers two things. A report can leave her browser before the tap and reach us just after it. And the server that stamps the clear may have a clock slightly behind the one that stamps views.

{{figure: late-ring@stays-gone}}

From now on, the shard checks each view against the note, in the same step that moves a date. The Ring's view is stamped 19:59:58, so it's ignored, however often the log is read again. A report held up by a slow connection arrives at 20:00:03, and that's ignored too.

At 20:05 she looks at a Lantern. That's after the note, so her new list starts with it.

The note stays as long as a list would, {{keep_days}}. The log keeps a view for only {{log_days}}, so the note outlives every view it has to stop.

| Option | Verdict |
|---|---|
| Delete the list | Breaks: a view still in the log puts it back a second later |
| Send the clear through the log, behind her views | Works at a cost: she waits as long as the workers are behind, and a report still on its way lands after it |
| Empty the list and leave a note | Our pick |

The cost is small: a look in the {{clear_margin}} after a clear isn't counted. And a report held up for longer than that still gets in, because we stamp it when it arrives. Her browser gives up on a report after a few seconds, which makes this rare. It can't rule it out, since a report already sent may be stuck on the way.

The note itself lives in memory, though, and memory can be lost.

## Step 12: Save a clear before promising it {#safe-clear}

Priya's shard writes the note, and her screen says "Cleared". A moment later its server dies, before the replica has copied the note. The replica takes over with the old list, and the Ring is back.

> Think first: Priya taps Clear, and her shard's server dies a moment later. What must be true before we tell her "Cleared"?

The clear must be somewhere a crash can't reach, and both copies of her list must have it. {{fig:two-writes}} sets that beside a view.

{{figure: two-writes}}

1. The clear service saves the clear in a small database on disk, marked "not done".
2. It tells her shard to empty the list and leave the note.
3. It waits until the shard and its replica both have the note.
4. It marks the clear done, and her screen says "Cleared".

If something is down, her screen says "Clearing" and hides the strip, and a job tries again until the clear is done. That hides it on this page only. The next page she opens may still get the old list from her shard, which is why we don't say "Cleared" yet. Trying twice is safe, because a shard that already has this note does nothing.

The saved clears also matter when both copies are lost and we rebuild a shard. The new server starts from a daily copy, which may be older than the clear and still hold her old list. So it applies every saved clear before it serves anyone.

The log is no place for a clear, since views may be dropped there. A clear waits for a disk and two copies, so it's slower than a view, but it's rare. If the clears database is down, we can't accept a clear, and we tell her to try again.

Her old views stay in the log and in the daily copies for up to {{log_days}}. No page reads either one.

## The final design {#final}

{{figure: map}}

{{fig:map}} is the whole system. Priya's browser makes four kinds of request: a page, a strip, a view, and now and then a clear.

A view takes the long way, through the log, because it's allowed to be late or lost.

{{figure: flow-view}}

A strip takes the short way, straight from her shard.

{{figure: flow-load}}

A clear goes around the log, and stops at a disk first.

{{figure: flow-clear}}

{{fig:stores}} lists what is kept, and for how long.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the ranking first, then on what happens to a view after the page. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: often or lately, how fresh, who sees it, what a clear means |
| 12 | Steps 1 to 4: a table, a weight that halves, one saved score, one date |
| 8 | Steps 5 and 6: the strip on its own request, views in the background |
| 10 | Steps 7 to 9: in memory, short lists, split by customer |
| 10 | Steps 10 to 12: counting once, and a clear that stays |

Do the ranking on three products and whole days. It's faster than a formula, and it shows why the order can't change by itself.

Expect a push on one of these. Each is answered under Go deeper.

- How did you choose the half-life, and how would you change it?
- Can a short list drop something the customer wanted?
- What if the workers fall behind?
- What if both copies of a shard are lost?
- What about shoppers who aren't signed in?

What each level should show:

{{levels}}

## Recap {#recap}

The whole design rests on one date for each product.

1. Counting views can't tell last month from today, so each view keeps its time.
2. A weight that halves mixes often with lately.
3. All views shrink by the same share, so one saved score stands in for them.
4. The order never changes by itself, so save a date and move it only on a view.
5. The page is shared and the strip is not, so the strip has its own request.
6. The page mustn't wait, so views go on a log.
7. Almost every page changes a list, so lists live in memory, kept in order.
8. Keep {{cap}}, and drop the earliest date.
9. Split by customer, so one server has the whole list.
10. Compare with the last look counted, so nothing counts twice.
11. Leave a note after a clear, so late views stay out.
12. Save a clear on disk before saying "Cleared".

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Choosing and changing the half-life {#change-half-life}

Try a few on Priya's day 28. With a half-life of 3 days, the Tent is only a little ahead of the Socks, and the strip is close to "latest look". With 30 days, the Kettle leads again. To pick one, give groups of customers different half-lives, and compare how often each group taps the strip.

Changing it later looks like a rewrite from nothing, since the single views are gone. But each date still holds its score. Turn the date back into today's score, then turn that score into a date under the new half-life.

{{figure: new-half-life}}

In {{fig:new-half-life}}, the half-life doubles on day 28. Each date's distance from today doubles too, and the order stays the same on that day.

Do it one customer at a time, in one step on her shard. Save the half-life next to her list, so a view that comes in during the change uses the right one.

### What a short list can miss {#short-list-loss}

A new product can be dropped the moment it's added. That happens only when a hundred others are each worth more than one fresh view. Each of them needs at least two looks, nearly all recent, so that's over two hundred looks in a week or two.

If it matters, spare the product just viewed, and drop the next one up. A dropped product also loses the time of its last counted look, so a reload a minute later counts again.

### What counts as a view {#what-is-a-view}

The report is sent once a page has been visible for a second. That leaves out pages opened in a hidden tab, and pages the browser loads ahead just in case.

A bot with an account only fills its own list, and the limit from step 9 keeps it slow.

On a shared tablet, everyone's looks go into one list. We can't tell people apart, so give them the clear, and a switch that stops recording.

The browser doesn't retry a failed report. A retry would have to carry its own time, and we don't trust that clock.

### When the workers fall behind {#workers-behind}

Say every worker stops for {{stop_min}} at the peak. Strips still show, but they miss the latest looks. {{waiting}} wait in the log.

The {{workers}} can handle {{worker_room}} together, about twice the peak. So once they're back, they work through what waited in about {{catch_up_min}}, while new views keep coming.

{{figure: catch-up}}

One dead worker is a smaller problem. Workers report to the log every few seconds. When one has been silent for {{worker_silence}}, its slices are handed to the others, which start from the last place noted. Looks in those slices show up late by about that long.

A worker that was only stuck may wake up and carry on with old views. That does no harm. Whichever worker brings a view second, the shard ignores it.

Watch how old the view being read is, and raise an alarm when it passes {{fresh_target}}.

### Rebuilding a lost shard {#lost-shard}

Suppose a shard and its replica are both lost. {{fig:rebuild}} shows how a new server takes their place.

{{figure: rebuild}}

It loads the last daily copy. Then it applies every saved clear, before anyone may read from it. Now it can serve, with lists that are up to a day old.

Next, workers read that shard's slices of the log again, from a little before the copy. A look already in the copy isn't later than the last one counted, so the overlap is ignored. A look from before a clear is stopped by the note.

One shard's slices are shared among all the workers. With the speed they have to spare at the peak, a day of its views takes about {{replay_min}}. Until then, new looks on that shard wait behind old ones.

### Shoppers who sign in later {#guests}

A guest has no account, so key the list by a random id that the browser keeps. Everything else works the same.

When a guest signs in, join the two lists. The guest list usually sits on another shard, so read it from there first. Then her own shard adds it in one step.

A product in only one list keeps its date. A product in both adds its two scores, with the same rule as for a new view. In {{fig:merge-guest}}, the Tent is filed under day 35 in both, so it doubles, and moves to day 42.

{{figure: merge-guest}}

The same step skips any product whose last look is from before the note of her last clear. Otherwise an old guest list could bring back what she cleared.

It also notes the guest list's id, so trying again adds nothing. Only then is the guest list deleted, and the browser gets a new id. On a shared device the guest may have been someone else, so ask first.

### Everything a clear must reach {#what-a-clear-reaches}

The tab where Priya tapped hides its strip at once, and drops any answer it asked for before the tap. Her other tabs show the old strip until they load another page.

The margin of {{clear_margin}} has to be longer than the browser's own limit for a report, plus the gap between two servers' clocks. Ours are kept within a small part of a second of each other. A report stuck on the way for longer counts as one new view, and she can remove it.

Removing one product works like a small clear, and needs the same care. Save the removal in the clears database first. Then the shard drops the product and keeps the time of removal for as long as a clear's note, so older looks are ignored.

Wait for the replica too before the screen says "Removed". A rebuilt shard applies the saved removals along with the clears. Without that, a takeover or a daily copy would bring the product back.

Other teams may read the same log, to study what people view. Every job that reads views must apply the saved clears as well.

### Other ways {#other-ways}

**A split table with an index.** It holds at this size, and rank dates work there unchanged. You pay in disk writes for safer storage, which this list barely needs.

**A count for each product and day.** The page weighs a few weeks of small counts itself, so the half-life can change at any moment. A list takes several times the memory.

**A score that grows.** Pick a fixed start day. Each view adds 2 ^ (days since the start / half-life) to its product's score, so later views add more. It's the same idea as the date, and in a sorted set it's one plain add.

But the numbers grow forever, since what a view adds doubles every {{fade_days}}. An ordinary number in a computer holds about a thousand doublings. That lasts for years here, but only weeks with a half-life of an hour.

So either move the start day now and then, and divide every score to match, or save the logarithm. The logarithm is our date on another scale.

**Scores, shrunk when read.** With a list capped at {{cap}}, the list service could read all of it, shrink each score and sort. That's easy to explain. But every view has to work through the whole list to find the last place.
