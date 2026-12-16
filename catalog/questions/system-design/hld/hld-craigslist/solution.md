## The question {#question}

A classifieds board lets people sell things in their own city. Rosa lives in Austin. She posts her blue road bike under "for sale, bikes", in the Eastside area.

Ben, also in Austin, opens the bikes page and sees the newest listings first. Later he searches "road bike".

Each listing ends after a set time, or sooner if it sells. Most visitors only read. And spammers try to bury one city under copies of the same ad. Design the board behind all of that.

{{figure: question}}

Here's one problem to keep in mind. Nobody buys Rosa's bike, so her listing ends on Tuesday at 9:00. On Thursday, Ben searches "road bike" in Austin, and her bike is still in the results, as {{fig:rosa-week}} shows.

Where was it still living, and why did nothing remove it? Step 7 answers it.

{{figure: rosa-week@week}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is it? | About {{cities}}, {{new_per_day}}, and {{views_per_day}}. Most visitors only read. |
| How long does a listing last? | {{listing_days}}. The poster can end it sooner, say when it sells, and we can remove it for spam. |
| How soon must an ended listing disappear? | Within a minute, from every page and every search. A new listing should show within a minute too. |
| What does search cover? | Words in the title and text, within one city, with category and area as filters. Newest first. |
| Can someone search several cities at once? | Not now. One city at a time. |
| Who can post? | Anyone with an account and a checked phone number. Spam floods usually hit one city at a time. |

So we're building four things:

- Posting a listing in one city, category and area.
- Pages of a city's listings by category and area, newest first.
- Search within a city, newest first.
- Ending: a listing leaves every page and search within a minute of its end.

On top of all four, spam must not flood a city.

At those sizes, {{live_listings}} are live at once. A search should answer in a fraction of a second, even for a word thousands of listings share.

Searching many cities at once is out, and so are payments. Go deeper covers replies that hide an email, and moving a listing back to the top.

## Step 1: Post a listing and show it by city and category {#first-listing}

Rosa posts her bike in Austin, under bikes, in Eastside. Ben opens Austin's bikes and wants the newest first. Start with the least that does it.

> Think first: What's the least we need to post Rosa's bike and show Austin's bikes, newest first?

One web server and one database. The web server takes every request from the app. The database holds one table, with a row per listing.

```sql
CREATE TABLE listings (
  id        BIGSERIAL PRIMARY KEY,  -- a number handed out in order: newer is higher
  city      TEXT NOT NULL,
  category  TEXT NOT NULL,
  area      TEXT NOT NULL,
  title     TEXT NOT NULL,
  body      TEXT NOT NULL,          -- the listing's text
  price     INTEGER,
  posted_at TIMESTAMP NOT NULL DEFAULT now()
);
```

The database hands out ids in order, so a newer listing always has a higher id. Rosa's bike gets id 41. "Newest first" is then "highest id first".

Ben's page is one query, a request to the database for rows: Austin's bikes, highest id first, the first 100.

```sql
-- Ben opens Austin's bikes
SELECT id, title, price, area
FROM listings
WHERE city = 'Austin' AND category = 'bikes'
ORDER BY id DESC   -- highest id first
LIMIT 100;         -- only the first 100
```

On its own, the database would read every Austin row to answer that. So we add an index: a sorted copy of some columns, each entry pointing at its row.

This one is on city, category and id, in that order. It's a **composite index**, an index on several columns in order. Rows with the same city and category sit together in it, sorted by id.

```sql
CREATE INDEX by_category ON listings (city, category, id);
CREATE INDEX by_area     ON listings (city, category, area, id);
```

{{figure: listing-table}}

Austin's bikes now sit side by side in the index, already in id order. The query jumps to the end of that run, reads 100 entries back, and stops. The second index puts the area before the id, for a filter like Eastside. {{fig:city-page}} is the page Ben sees.

{{figure: city-page}}

Each page load is one query on one database, which is fine for now. But nothing ever ends, so Rosa's bike would sit on Austin's page for years.

## Step 2: End each listing on time {#listing-ends}

So listings need an end. One lasts {{listing_days}}, and Rosa may end hers sooner, the moment the bike sells.

> Think first: Rosa's listing must vanish the moment its time is up. Do we need anything to run at that moment?

No. Each row holds the time it ends, and every query checks it. How long something lasts before it ends on its own is its **time to live**. Here it's {{listing_days}}, kept as an end time on the row.

```sql
-- the end time is set by the database's own clock
ALTER TABLE listings
  ADD COLUMN ends_at TIMESTAMP NOT NULL DEFAULT now() + interval '30 days';
CREATE INDEX by_end ON listings (ends_at);   -- lets the sweeper find ended rows

-- Rosa sells early
UPDATE listings SET ends_at = now() WHERE id = 41;

-- every read keeps only listings still running
SELECT id, title, price, area
FROM listings
WHERE city = 'Austin' AND category = 'bikes' AND ends_at > now()
ORDER BY id DESC
LIMIT 100;
```

One clock sets and checks every end time: the database's. The web servers never pass in their own time. So two servers whose clocks have drifted apart can't disagree about Rosa's listing.

Here are three ways to end a listing.

| Option | Verdict |
|---|---|
| A nightly job deletes ended rows | Breaks: a listing shows for up to a day after it ends |
| A timer per listing, which fires at its end | Works at a cost: millions of timers to keep alive through restarts, for what one filter does |
| Store the end time, and filter on every read | Our pick |

With the filter, a listing leaves every page the moment it ends, and nothing runs at that moment.

The ended row still sits in the table, though. So a sweeper, a small job, runs every hour and deletes rows that ended over a day ago. The index on the end time lets it find them without reading the whole table. It keeps the table small, and never decides what shows.

{{figure: listing-life}}

{{fig:listing-life}} follows two listings: one runs its full time, and one sells early. Both stop showing the moment they end, and the sweeper deletes each a day later.

The cost is space, as an ended row waits up to a day. The bigger gap is load. Every page load is still a query on one database, and there are far more readers than posters.

## Step 3: Serve a city's pages to many readers {#many-readers}

That load comes next. The board gets {{views_per_day}}, and the busiest hour, the peak, runs at {{peak_factor}} the average.

So the peak brings {{peak_reads}}. A quarter of those are searches, which step 4 adds.

The rest are pages built from the table, {{page_reads}} at peak.

> Think first: Thousands of people load Austin's bikes each minute, and they all see the same page. Must each load reach the database?

One database answers about {{db_reads}} of the simple kind: a row by its id, or a page read from an index. We plan to run any machine at half that, {{db_budget}}, so a burst has room. {{fig:read-load}} draws the two to scale.

{{figure: read-load@gap}}

Size isn't the problem: at {{listing_bytes}} each, every live listing comes to {{live_bytes}}, which fits on one database. The load is reads, mostly of the same few pages.

| Option | Verdict |
|---|---|
| Split the table over many databases | Works at a cost: all {{live_bytes}} fit on one, and the load is reads, not size |
| Add read copies, extra databases kept up to date that answer reads | Works at a cost: a few would carry it, each running the same query for every reader of the same page |
| Keep each built page in a cache for a short time | Our pick |

So we build each page once and keep it. A **cache** is a fast store in memory that keeps answers ready, so they aren't worked out again. We use one such as Redis.

Each built page goes in the cache under a key, the name it's stored by. The key holds the city, category, area and where the page starts. A lookup that finds its key is a hit. One that doesn't is a miss, which builds the page from the database and stores it.

An entry stays fresh for {{page_ttl}}. Then one reader rebuilds it, and the others get the old copy meanwhile, as {{fig:page-load}} shows. So a busy page costs the database one query every {{page_ttl}}, however many people read it.

To pick that reader, each one that finds the page old tries to set a lock key beside it. The cache sets it only if absent, in one step, with a few seconds' expiry. The winner rebuilds; the rest serve the old copy.

{{figure: page-load}}

If a rebuild fails, readers keep the old copy for at most another {{page_ttl}}. After that the entry is gone, and the next reader builds it fresh. So a page is never more than {{page_worst}} old.

A listing's own page, the one Ben taps, is cached the same way, by its id. Most listings are seen only now and then, so only {{item_hit}} of those loads hit. A miss is one read of one row by its id, the cheapest read there is.

List pages nearly always hit. Add it all up, and the database sees about {{db_after}} at peak, just inside its {{db_budget}}.

{{figure: read-load@cache}}

That's close, and it rests on a guess about listing pages. If fewer hit, read copies can take those reads by id.

The cost is freshness. A page can be up to {{page_worst}} old, so a new listing shows that late, and an ended one stays that long. That's what was agreed. Pages are handled; searching for "road bike" is not.

## Step 4: Search a city's listings by words {#word-search}

Ben types "road bike" in Austin. Our indexes find rows by city and category, not by the words inside them.

> Think first: How do we find every Austin listing with "road" and "bike" in it, without reading them all?

A text match in SQL, such as `body LIKE '%road%'`, finds rows whose text holds "road". But it can't use an index, so it reads every Austin listing for each search: {{big_city_listings}} in the biggest city.

Instead, keep a list for each word. An **inverted index** holds, for each word, the list of listings that contain it. To search for two words, take the listings on both lists.

{{figure: word-lists}}

In {{fig:word-lists}}, "road" lists 41 and 42, and "bike" lists 41 and 43. Only 41 is on both, so "road bike" finds Rosa's listing.

Beside the words, the index keeps what a result shows and filters on, from the city to the price. So a result is built from the index alone, with no trip to the table. We run it on a search engine, a server built to keep these lists and answer searches, such as Elasticsearch.

The index must follow the table, and there are two ways to keep it there.

| Option | Verdict |
|---|---|
| The web server writes the table, then the index | Works at a cost: if the second write fails, the two disagree, and nothing notices |
| An indexer copies changed rows from the table, every second | What we build |

So the table stays the one place a listing is written. Each row gets one more column, the time it last changed, set by the database's clock on every write. An index on it finds changed rows without reading the table.

```sql
ALTER TABLE listings
  ADD COLUMN changed_at TIMESTAMP NOT NULL DEFAULT now();  -- set again on every write
CREATE INDEX by_change ON listings (changed_at);
```

An indexer, a small job beside the database, copies changed rows every {{poll_s}}. It keeps a mark: the latest change time it has copied. Each time, it reads the rows changed since the mark, writes them to the index, and moves the mark on.

That alone would lose rows. A write counts only once it commits, the moment the database makes it final and visible. But its change time is stamped when it began. So a slow write can become visible after the mark has moved past its stamp.

So the indexer reads back {{overlap_s}} before its mark each time. And the database ends any transaction, a group of writes that commit together, that runs past {{txn_timeout_s}}. No write commits later than that after its stamp, so the read-back always catches it.

{{figure: changed-rows}}

Reading a row twice does no harm. The indexer writes each row into the index by its id, so the second copy lands on the first. It keeps its mark in a small row of the database, so a restart carries on from there.

In exchange, a new listing reaches search about {{poll_s}} after it's posted, and the index is a second copy we must keep right. A common word is the next test. On its own, "bike" matches {{common_matches}} in the biggest city.

## Step 5: Show the newest matches first, a page at a time {#common-words}

Ben sees only {{page_size}} of those {{common_matches}}, the newest ones.

> Think first: "bike" matches thousands of Austin listings. How much of that must a search read to show the newest page?

Gathering every match and sorting by time works, but it sorts thousands for every search, to show a hundred.

Ids already grow with time. A search engine numbers its entries in its own order, though, and rewriting a listing can move it. So we tell the index to keep its entries sorted by listing id, a setting engines such as Elasticsearch offer.

Each word's list then runs in id order. A search walks its lists from the newest end, highest id first. It keeps listings on both lists that pass the filters, and stops once it has a page.

Page two needs care. The obvious way skips the first 100 matches. Say Ben reads page one of "bike", ids 900 down to 801.

Then three new bikes are posted, 901 to 903.

{{figure: bike-pages@skip}}

Skipping the first 100 now starts at 803. So page two opens with 803, 802 and 801, which Ben has already seen. New posts at the top pushed his page down.

Instead, page two asks for matches older than the last id Ben saw, below 801. It starts at 800, whatever was posted since. The last id shown is a **cursor**: the place a page ended, sent back to ask for the next page from there.

{{figure: bike-pages@older}}

Browse pages work the same way. Page two of Austin's bikes is the query from step 2, with one more condition.

```sql
-- page two: older than the last id Ben saw
SELECT id, title, price, area
FROM listings
WHERE city = 'Austin' AND category = 'bikes'
  AND ends_at > now() AND id < 801
ORDER BY id DESC
LIMIT 100;
```

So a cached page's key holds the cursor too. Page one has none, and it's the page nearly everyone reads.

What we give up: Ben can go to the next page, but can't jump to page 40. Nobody asked for that. The bigger problem is load: at peak, the index gets {{peak_searches}}.

## Step 6: Spread the searches over many machines {#many-searches}

One index machine answers about {{index_node_searches}}. At peak we get {{peak_searches}}, a quarter of all page loads. {{fig:search-load}} draws them to scale.

> Think first: One index machine answers {{index_node_searches}}. How do we spread {{peak_searches}} so each search stays cheap?

{{figure: search-load@load}}

The whole index is about the size of the table, {{live_bytes}}, so it fits on one machine. Copies of it, each run at half load, would carry the peak on {{index_machines}}. That works.

But each copy holds the whole country. A search for "bike" in a small town has the engine intersect two lists: "bike", and the town's own list of ids. It skips ahead rather than stepping through every entry, but both lists are country-long.

And every city's searches land on the same machines, so one city's rush slows them all.

So we split the index by city instead. All of Austin's listings sit on one shard: a piece of the index, on its own machines. A search in Austin asks Austin's shard and no other, and a word's list there holds only Austin's listings.

{{figure: austin-search@by-city}}

The city is the **partition key**: the field that decides which piece of the index, and so which machines, a listing lives on. The indexer reads each row's city and writes the row to that city's shard.

| Option | Verdict |
|---|---|
| Copies of the whole index | Works at a cost: the same machines, but every word's list spans the whole country |
| Split by listing id | Works at a cost: every search asks every shard, and waits for the slowest |
| Split by city | Our pick, as a trade |

The split runs on the same {{index_machines}}, as {{index_shards}} of two machines each. Both machines of a shard hold all of it and share its searches. If one fails, its partner carries the whole shard, close to its limit, until it's replaced.

Does any city outgrow one shard? The biggest city holds {{big_city_listings}}, which fits. Its searches, about {{big_city_searches}}, fit one machine run at half, so even one of its two machines can carry them.

{{figure: search-load@city}}

Small cities share a shard, since hundreds of nearly idle machines would waste money. A city never spans two shards. One that someday outgrows its shard would split again by category, since most of its searches name one.

Now back to the problem from the start. Rosa's listing ended on Tuesday, and Ben found it on Thursday.

## Step 7: Remove an ended listing everywhere {#ended-copies}

Every piece is now in place: a table, a page cache and a search index. Yet Rosa's listing ended on Tuesday at 9:00, and on Thursday Ben's search for "road bike" still finds it.

> Think first: Rosa's listing ended on Tuesday, and Ben found it on Thursday. Where was it still living, and why did nothing remove it?

Follow the listing through the week. On Tuesday at 9:00, it ended by the clock. Nothing in its row changed, so the indexer copied nothing.

On Wednesday, the sweeper deleted the row. A deleted row is not a changed row, so again the indexer saw nothing. The table and the cache had let it go long before, but the index kept it.

{{figure: rosa-week@copies}}

Deleting the row the moment it ends would be no better: the index would never hear of that either. A nightly sweep of the index would be up to a day late. Telling the index works for an early end, which is a write. But an ending by the clock has no write to send it from.

So every copy holds the end time and checks it, or lives too briefly to matter.

1. Since step 2, the table's queries filter on the end time.
2. A cached page checks nothing. It simply expires, at most {{page_worst}} after it was built.
3. The index now holds each listing's end time too, and every search filters on it. An ending by the clock needs no message at all.
4. An early end is a write to the row. Its change time moves, so the indexer copies the change within {{poll_s}}.
5. The sweeper removes ended listings from the index first, and only then from the table. A row never leaves the table while a copy might still hold it.

{{figure: listing-copies@checks}}

The index compares its copy of the end time with the search engine's clock. That's a second clock, but the database's clock still set the end time. The two clocks stay within a fraction of a second, far inside the minute.

To fill in the end time, we rebuild the index once from the table's live rows. Anything no longer in the table, like Rosa's bike, is gone after it.

Now every copy meets the minute. A search drops a listing ended by the clock at once, and one ended early within {{poll_s}}.

A cached page may show it for up to {{page_worst}}: {{page_ttl}} fresh, and as long again while a rebuild fails.

Ending is settled. But anyone with an account can post anything, as often as they like.

## Step 8: Limit what one poster can post {#one-spammer}

One account posts the same fake phone deal in Austin, 300 times in an hour. Ben's first page of "for sale" is all copies of it. When copies are refused, the spammer changes one word each time and keeps going.

> Think first: One account posts the same ad 300 times in an hour, and changes a word whenever a copy is refused. What stops it, and where does that check run?

Reviewing every post by hand can't keep up: {{new_per_day}} is far more than people can read. So the check is code, run before a post is saved. It limits what one poster can repeat, in two ways.

First, the text. A fingerprint is a hash of the cleaned-up text: a short number worked out from the title and text, after case, spaces and punctuation are stripped. The same text always gives the same fingerprint. If that fingerprint is already live in the same city, the post is refused.

That also refuses an honest seller who wrote the very same words as another. It's rare, and they can reword. Change one word, though, and the fingerprint is new.

So the second check is a count of this account's posts in this city today. Past {{post_limit}}, the post is refused. That cap is a **rate limit**: a cap on how many times someone may do something in a stretch of time.

Both live in a shared store, such as Redis, that every web server reaches. The count is a key per account, city and day, which expires a day later. A fingerprint is a key per city and text, which lasts until its listing ends.

The two checks must be one atomic step, one that runs whole with nothing else in between. If a server reads the count and then writes it back, two posts at the same moment both read four, and both pass. So the web server runs one script on the store: a short program the store runs start to finish.

```text
check_post(account, city, day, fingerprint, request_id):
  holder = GET fp:{city}:{fingerprint}          -- GET reads a key
  if holder == request_id: allow                 -- a retry of this same post
  if holder exists: refuse "already live in this city"
  count = INCR count:{account}:{city}:{day}      -- INCR adds one; expires a day later
  if count > limit: refuse "too many today"
  SET fp:{city}:{fingerprint} = request_id       -- SET writes a key; one minute for now
  allow
```

A request id is a random id the app makes once per post, and sends again on a retry. The row keeps it too, in a column where the database allows no repeats.

```sql
ALTER TABLE listings ADD COLUMN request_id UUID UNIQUE;

INSERT INTO listings (city, category, area, title, body, price, request_id)
VALUES ('Austin', 'bikes', 'Eastside', 'Blue road bike', '...', 350, '7f3a...')
ON CONFLICT (request_id) DO NOTHING;   -- already saved: return that row
```

Say Rosa's save worked but the reply was lost, so her app sends the post again. The script lets its own request through without counting it twice. The insert finds her request id already saved, and the web server returns that row.

If the save failed and she gives up, the fingerprint lapses a minute later. Once the row is saved, the web server makes it last until the listing ends.

{{figure: post-checks}}

{{fig:post-checks}} follows the spammer's account: a first post, a refused copy, a retry, and a post past the limit.

When Rosa ends her listing early, the web server deletes its fingerprint, so posting the bike again later isn't refused. A listing removed for spam keeps its fingerprint until its first end time, so the same ad can't come straight back.

| Option | Verdict |
|---|---|
| Review every post by hand | Breaks: far more posts a day than people can read |
| Refuse a repeated fingerprint, and nothing else | Breaks: one changed word makes a new fingerprint |
| Read the count, then write the new count | Breaks: two posts at once both read four, and both pass |
| One atomic script: a fingerprint, and a count per account | Our pick |

The cost falls on heavy honest posters. A shop with many real items hits the limit, so it gets a business account with a higher one.

If the shared store is down, the script can't run. A new account, younger than {{new_account_days}}, then gets "try again later". Older accounts, which rarely spam, post without the checks until the store is back.

One account is now capped. So the spammer opens many accounts and shuffles the words each time.

## Step 9: Keep a flood from burying one city {#city-flood}

400 new accounts each post 3 ads in Austin's "for sale" within an hour, with the words shuffled each time. No account passes its limit, and no two texts match.

> Think first: Four hundred new accounts each post three ads in Austin, and every per-account check passes. What protects Austin?

Lowering every account's limit doesn't help. Holding every new account's posts everywhere works, but makes honest newcomers wait in every city. The flood has a shape, though: many new accounts, in one city, at once. So we watch each city on its own.

An account is new for its first {{new_account_days}}. The shared store counts new accounts' posts per city and category, in windows of {{watch_minutes}}. A window is a fixed stretch of time, one after another. A nightly job works out each city's usual count per window from recent weeks, and keeps it in the store.

Austin's "for sale" usually sees about {{austin_usual}} from new accounts in a window. The flood is 1,200 posts in the hour, about 200 a window, as {{fig:flood-chart}} shows.

{{figure: flood-chart@hold}}

The watch trips when a window's count passes {{flood_factor}} the usual. A quiet category, with a usual near zero, would trip on a single post. So the count must also reach {{flood_min}}. Austin's "for sale" trips early in the first flooded window.

Once it trips, new accounts' posts in Austin's "for sale" are held. Other categories, and older accounts, carry on. A held post is saved with a status, a column that says whether it's live or held. Every query and search filters on status, as on the end time, so a held post shows nowhere.

Held posts still count, so a hold can't lift itself while the flood goes on. It stops after one whole window back under the line.

Each held post goes on a **moderation queue**: a line of held posts that people check before they show. Moderators, people on our side, work through it. Rejecting a post ends it. Releasing one sets it live with a fresh {{listing_days}} from that moment, and extends its fingerprint to match.

A released post keeps its id, so it sits below posts made while it waited. We accept that for a rare case.

{{figure: flood-post}}

The flood's first posts went live before the trip, and they stay live. But the trip also puts the posts new accounts made earlier in that window on the queue. Ben sees them until a moderator reaches them, and spam among them then ends like any early end.

A spammer could stay just under the line, at {{flood_factor}} the usual. That's a nuisance, not a flood, and near-copy matching and readers' flags in Go deeper catch much of it.

| Option | Verdict |
|---|---|
| Lower every account's limit | Breaks: four hundred accounts at three posts each still pass |
| Hold every new account's posts, everywhere | Works at a cost: honest newcomers wait in every city |
| Watch each city, and hold new accounts only where a flood is | What we build |

Honest new users in a flooded city pay for this, and see "your listing is being checked". Denver, with no flood, sees nothing change.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Rosa posting her bike, on a normal day.

{{figure: flow-post}}

1. Rosa's phone sends her listing to a web server, with a request id.
2. The web server checks the text's fingerprint and adds one to her count for Austin today, in one atomic script on the shared store.
3. It checks Austin's flood watch. There's no flood, and her account is years old, so the listing goes live.
4. The database saves the row, with its end time {{listing_days}} away by its own clock.
5. Within {{poll_s}}, the indexer copies the row to Austin's shard.
6. Within {{page_worst}}, Austin's cached bike pages expire, and the next rebuild includes her bike. Her own "my listings" page reads the table, so she sees it at once.

The second is Ben's search.

{{figure: flow-search}}

1. Ben's phone sends his search to a web server.
2. The web server sends it to Austin's shard, and to no other.
3. The shard walks both word lists from the newest end, keeps listings that are live and not yet ended, and stops at a page.
4. The web server returns the page, built from the index alone, with the last id shown for page two.

The third is Rosa selling her bike.

{{figure: flow-end}}

1. Rosa ends her listing. The web server sets its end time to now in the database.
2. It deletes the listing's fingerprint, so an honest repost isn't refused.
3. Within {{poll_s}}, the indexer copies the change, and searches stop finding it.
4. Within {{page_worst}}, every cached page that showed it has expired, and rebuilds leave it out.
5. A day later, the sweeper removes it from Austin's shard.
6. Then it deletes the row from the table.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: ending on time in every copy, the newest page of a common word, and spam. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the sizes, how long a listing lasts, how fast it must vanish, what search covers |
| 5 | Steps 1 and 2: one table, an index, and an end time on each row |
| 12 | Steps 3 to 5: the page cache, the word index, and the newest page |
| 10 | Steps 6 and 7: the index split by city, and ending in every copy |
| 10 | Steps 8 and 9: one poster's limits, and the flood watch |

Don't open with arithmetic. Give the sizes, then do each sum where it decides something: page loads against one database, searches against one index machine.

Expect a push on the machine count, photos, a part failing, spam that changes its words, or renewing a listing. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and let each need or number change it. Each fix lives somewhere on the final map.

1. One table and a composite index show a city's listings, newest first.
2. An end time on each row, checked on every read, ends a listing on time.
3. Page loads: built pages in a cache, rebuilt by one reader at a time.
4. Words: an index of words, filled from the table's changed rows.
5. Common words: walk from the newest end, and page with a cursor.
6. Search load: the index split by city.
7. Ended listings: every copy holds the end time, and the sweeper clears the index first.
8. One spammer: a fingerprint and a count, in one atomic script.
9. A flood: a watch per city, and a moderation queue for new accounts' posts.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Sizing it {#sizing}

{{figure: sizes}}

Posting is never the load. {{new_per_day}} averages {{posts_per_second}}, and even a busy hour is a few times that. The work is reading.

At peak, the cache answers about {{cache_answers}}. One machine running the cache serves far more from memory, so a main machine and a standby carry it.

The database sees {{db_after}}, against {{db_budget}} on one machine at half load, with a standby copy for failures. If reads grow, read copies can take the misses of listing pages, which are reads by id.

The index needs {{index_machines}} at half load: {{index_shards}} by city, two machines each. Web servers keep nothing between requests, so we add more as the load grows.

### Photos {#photos}

Photos are most of the bytes, and they never pass through the database. Rosa's app gets a signed address from a web server: a link that lets her phone write one file, for a few minutes. It points at object storage, such as S3, which keeps big files cheaply.

{{figure: photo-path}}

A resizer, a small job, makes small copies for list pages. The listing's row keeps the photos' names.

Ben's phone loads photos from a **CDN**: servers near readers that keep copies of files, such as photos. A miss goes to object storage once, and then the CDN keeps its copy.

When the sweeper deletes a row, it deletes the photos too, and tells the CDN to drop its copies.

### When a part fails {#failover}

The database keeps a standby copy. Before it tells Rosa "saved", it waits for the standby to confirm it has the write too. When the database dies, the standby takes over. That's **failover**: a standby copy taking over when the main machine dies.

{{figure: failover}}

Why wait? A standby a moment behind loses the last writes in a switch. A lost "sold" or spam removal brings a listing back. And the index might hold a post the standby never got, which the sweeper, working from the table, would never clear.

The wait costs a few milliseconds a write, and there are only {{posts_per_second}}. If the standby itself is down, writes pause until a new one is in place.

During the switch, readers still get cached pages, for up to {{page_worst}}. Misses and posts fail with "try again". A resent post finds its request id already saved.

The shared store's standby does run a moment behind. A switch there can lose a few seconds of counts and fingerprints, and let a few repeats through.

If the cache fails, every page load is a miss: {{page_reads}}, far past the database's {{db_budget}}. So each web server caps the pages it builds a second, and past the cap a reader gets "busy, try again".

If the indexer stalls, search goes stale. New listings don't appear, and early ends never reach search. Endings by the clock still work, since the index filters on its own copy of each end time.

We alert when the indexer's mark falls a few seconds behind, long before the minute is spent. Restarted, it reads on from its saved mark, so nothing is lost.

If a shard loses both its machines, we rebuild it from the table's live rows, the same way as in step 7. Searches in its cities fail until then. Pages still work, since they come from the table.

### Spam that changes its words {#changed-words}

A fingerprint matches only the exact same text. A spammer who changes a few words in each copy gets past it. **Near-duplicate detection** spots texts that are almost the same, not only the same.

One way: cut the text into runs of a few words, called shingles. Hash each one, and keep the smallest few hashes. Two texts that share most of those kept hashes are near copies.

The script can't compare a post with every live listing. So the store keeps, per city, a set for each kept hash: the live listings that hold it. The script looks up the new post's kept hashes there, and refuses it if most point at one live listing.

Accounts matter too. One checked phone number opens only a few accounts, and new accounts start with a low limit.

Readers can flag a listing. After a few flags from different, older accounts, the listing is held and goes on the moderation queue. A flag never ends a listing by itself, so a rival can't take down an honest one. An account whose flags moderators keep rejecting stops counting.

### Renewing a listing {#renew}

Rosa wants her bike back at the top. Its place in every word list is its id, and changing its order means a new id. So a renewal posts a new listing with the same text, and ends the old one.

The script must allow it: the same account may replace its own fingerprint. And renewals need a limit of their own, say once a week, or renewing is spam by another name.

### Index pieces by day {#day-pieces}

Instead of one index per city shard, keep each day's new listings in a piece of their own. A search starts with today's piece, and moves to older ones only if the page isn't full yet. A common word fills a page in the newest piece.

{{figure: day-pieces}}

When every listing in a day's piece has ended, the whole piece is dropped at once. There are no deletes one by one. Early ends still need the end-time filter.

### Replying without showing an email {#replies}

Ben wants to ask Rosa about the bike. He sends his message to a relay address made for her listing: a random address of ours. The relay forwards it to Rosa's real email, so Ben never sees it. Her reply goes back through Ben's own relay address.

The relay stops a few days after the listing ends, and its messages pass the same kind of script.

### Other ways {#other-ways}

The database's own text search works for a small board. It keeps one copy, so nothing can drift. But it puts every search on the database we worked to protect.

Searching nearby cities at once asks each city's shard for a page, newest first. The web server merges them by id and keeps the newest page. Ids are shared by every shard, so one cursor works: page two asks every shard for ids below the last one shown.

Ranking by how well a listing matches finds better results. But the walk from the newest end can no longer stop early, as any match might score best. Readers here expect newest first.
