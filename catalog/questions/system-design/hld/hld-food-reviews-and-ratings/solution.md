## The question {#question}

A restaurant review site lets diners post one to five stars and a few lines about a place they ate at. Other people read those reviews, and see the place's average stars. Design how a review is saved and shown, and how the average stays up to date. Then keep a page fast for a place with thousands of reviews, and take down a review that breaks the rules.

{{figure: question}}

Our running example is Copper Pot, a small new restaurant. It has four reviews, from Ana, Ben, Kai and Lou: 5, 4, 4 and 3 stars. That's 16 stars from four reviews, an average of 4.0.

Here's one problem to keep in mind. Noor eats at Copper Pot and posts five stars. In the same second, Ravi posts two.

The six reviews now hold 23 stars, so the average should be 23 divided by 6, about 3.83. Yet a design that looks careful can show six reviews averaging 3.6. Step 4 shows how, and fixes it.

{{figure: two-posts@posts}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Can a diner review the same place twice? | No. One review per diner per place. Posting again edits it, and a diner can delete their own. |
| How fresh must the average be? | A new or removed review should show in the average within a minute of going live. A review held for checking waits for a person first. A diner sees their own review at once. |
| In what order do reviews show? | Newest first. Other orders, like most helpful, can come later. |
| What breaks the rules, and who decides? | Spam, ads, abuse and fake reviews. Readers can report a review, and moderators decide. Clear spam should never show at all. |
| Is anything else on a review? | Not for now. Stars from one to five and a short text. |
| Do we check that a diner really ate there? | Not for now. Anyone signed in can post. A booking could mark a review as verified later. |

So a diner posts, edits or deletes a review. A restaurant's page shows its reviews newest first, with the average and the count. Moderators take down reviews that break the rules, from both the page and the average.

Traffic peaks at dinner, at about {{peak_factor}} the day's average. At that peak, {{review_writes}} come in, and there are {{page_loads}}. The busiest place must load as fast as a new one.

We're not building photos, owners' replies, search, a "most helpful" order, or a hunt for rings of fake accounts.

## The numbers that matter {#numbers}

Three numbers shape this design.

| Number | What it decides |
|---|---|
| {{review_writes}} at peak | Writes, the changes saved to the database, are few. One database takes about {{db_writes}}, so it takes them all. A review and its totals can be saved together, with nothing in between. |
| {{page_loads}} at peak | Reads are what we design for. The database alone won't serve them. |
| {{popular_reviews}} at Harbor Grill | Harbor Grill is the most reviewed place on the site. A page can't send all its reviews, or read them all to work out its average. |

Each comes back in the step where it breaks something.

## Step 1: Save a review and show it {#one-table}

A diner posts one to five stars and a few lines. The restaurant's page shows its reviews, newest first. Start with the least that does that.

> Think first: Noor just ate at Copper Pot and gives it five stars. What's the least we need to save the review and show it?

One table of reviews, in one database. Each row holds an id, the restaurant, the diner, the stars, the text, and the time it was first posted. The database stamps that time with its own clock, so every server agrees on it. An edit never changes it.

```sql
CREATE TABLE reviews (
  id          bigint PRIMARY KEY,
  restaurant  bigint NOT NULL,
  diner       bigint NOT NULL,
  stars       smallint NOT NULL CHECK (stars BETWEEN 1 AND 5),
  body        text NOT NULL,
  posted_at   timestamptz NOT NULL DEFAULT now(),
  UNIQUE (diner, restaurant)
);
```

The id is the primary key, the column that names each row. NOT NULL means a value is required.

The last line is a unique key: a rule that no two rows share the same diner and restaurant. So when Noor posts again, the database refuses a second row, and the server updates her first one instead. One angry diner can't post fifty one-star reviews.

The page asks for one place's reviews. Here `:copper_pot` stands for Copper Pot's id, and DESC puts the newest first.

```sql
SELECT diner, stars, body, posted_at
FROM reviews
WHERE restaurant = :copper_pot
ORDER BY posted_at DESC, id DESC;
```

Without help, that query reads the whole table to find Copper Pot's rows. So we add an **index**: a sorted copy of some columns that lets the database jump to the rows it wants. This one is sorted by restaurant, then time, then id, so Copper Pot's rows sit side by side, in order.

```sql
CREATE INDEX reviews_by_place ON reviews (restaurant, posted_at DESC, id DESC);
```

{{figure: reviews-table}}

That saves and shows reviews. But each load reads every review the place has, and the page still needs its average.

## Step 2: Show the average rating {#the-average}

The page shows the average stars and the number of reviews, and both must be up to date.

> Think first: The page needs Copper Pot's average stars. What's the simplest way to get it, always right?

Ask the table. One query counts the place's reviews and averages their stars, through the same index.

```sql
SELECT count(*) AS reviews, avg(stars) AS average
FROM reviews
WHERE restaurant = :copper_pot;
```

For Copper Pot, the query reads four rows. Their stars add up to 16, so it returns a count of 4 and an average of 4.0. Then Noor posts five stars. The next load reads five rows: 21 stars over 5 reviews, which is 4.2.

{{figure: avg-scan}}

This average is always exact. A new review or an edit counts the moment it's saved, and nothing else has to remember to update it. A running sum kept on the restaurant would be a second copy to keep in step, and nothing is slow yet.

The catch is the work on each load. Every load reads every star the place has, for a number that only changes when a review changes. For Copper Pot that's five rows. Harbor Grill has {{popular_reviews}}.

## Step 3: Keep the average without reading every review {#keep-totals}

Harbor Grill is the most reviewed place on the site. At dinner, its page loads {{hot_page_loads}}. Each load's query reads all {{popular_reviews}}. That's {{avg_rows_read}}, for one restaurant's average.

{{figure: rows-read}}

One database reads about {{db_rows}} in scans like these, walking rows in index order. So one restaurant's average would take more than a whole database. Meanwhile the number only moves when a review changes, and Harbor Grill gets {{hot_review_writes}} new ones at most.

> Think first: Harbor Grill's page runs the average query {{hot_page_loads}}, over {{popular_reviews}} each time. How could a load avoid reading them all?

| Option | Verdict |
|---|---|
| Keep running the query on every load | Works at a cost: every star read on every load, and the work grows with every review |
| Save the query's answer for a minute | Works at a cost: the average lags a new review by up to a minute. And when the saved answer runs out, every load that arrives while the query reruns runs it too |
| Store the average itself | Breaks: adding Noor's five to 4.0 needs the four reviews it came from |
| Store the sum and the count on the restaurant | Our pick |

Keep two totals on the restaurant's row: the sum of its stars and the count of its reviews. A post adds its stars to the sum, and one to the count. The page reads one row and divides.

```sql
ALTER TABLE restaurants
  ADD COLUMN star_sum     bigint NOT NULL DEFAULT 0,
  ADD COLUMN review_count bigint NOT NULL DEFAULT 0;
```

Why not the average? An average of 4.0 could come from one review or from a thousand. Noor's five would move the first a lot and the second hardly at all. The sum and the count can tell which, as {{fig:totals-row}} shows.

An edit adds the difference. Say Noor later changes her five stars to four. The sum drops by one, to 20, and the count stays at 5. The average is 4.0.

{{figure: totals-row}}

Keeping a copy of a value worked out from other rows, so reads don't work it out again, is **denormalization**. A load of Harbor Grill now reads one row, not {{popular_reviews}}.

The price is two copies of the truth, the reviews and the totals, and every change must keep them in step. So what if two diners post at the same moment?

## Step 4: Count two reviews posted at once {#same-second}

Here's the problem from the start. Copper Pot's row reads sum 16 and count 4. Noor posts five stars and Ravi posts two, in the same second, so two servers handle them at once.

> Think first: Noor and Ravi post in the same second. Both servers read sum 16 and count 4. What does the row end up holding?

Say each server reads the totals, adds its review, and writes them back. Both read 16 and 4. Noor's server writes 21 and 5. Then Ravi's writes 18 and 5 over it.

{{figure: two-posts@interleaved}}

The page lists six reviews, but the totals say 18 over 5, an average of 3.6. Noor's five stars are gone from the average. Two changes read the same value, and the second write wiped out the first. That's a **lost update**.

Some fixes use a lock: a hold on a row, so another change to that row waits until the first is saved.

| Option | Verdict |
|---|---|
| Read the totals, add in the server, write them back | Breaks: two servers read the same 16 and 4, so one add is lost |
| Lock the row while reading, then write | Works at a cost: right, but the lock is held across a read and a write, two trips to the database |
| Send each add to a queue, for one worker to apply | Works at a cost: the average lags, and the queue must never lose or repeat an add |
| One transaction: save the review, then add in place, last | Our pick |

A transaction is a group of changes the database saves all together, or not at all. The moment it saves them is the commit. Noor's server saves her review, then adds to the totals in the same transaction.

```sql
BEGIN;
INSERT INTO reviews (restaurant, diner, stars, body)
VALUES (:copper_pot, :noor, 5, 'Best soup in town');
UPDATE restaurants
SET star_sum = star_sum + 5, review_count = review_count + 1
WHERE id = :copper_pot;
COMMIT;
```

The database does the read and the add itself, in one step, and holds the row's lock until the commit. So Ravi's add waits for Noor's, then starts from 21 and 5. The row ends at 23 and 6.

{{figure: add-in-place}}

The add comes last, so the restaurant's row is locked only from the update to the commit. And if the server dies between the two changes, the database saves neither. A review never shows without its stars in the average.

{{figure: one-change}}

An edit needs the old stars, to add the difference. So in the same transaction it reads them with `SELECT ... FOR UPDATE`, which locks the review's row until the commit. Then it writes the new stars and adds the difference: minus one when Noor's five becomes four.

Every change locks the review first and the restaurant second. Without that order, two changes could each hold one row and wait forever for the other. A post sent twice, because the app lost the reply, hits the unique key. It becomes an edit with the same stars, and adds nothing.

Each post waits for its restaurant's lock, but even Harbor Grill gets only {{hot_review_writes}}, and each add holds the lock for {{lock_hold_ms}}. So in practice nobody waits.

The average is now cheap and right. But the page still sends every one of Harbor Grill's reviews.

## Step 5: Show thousands of reviews a page at a time {#page-at-a-time}

Harbor Grill has {{popular_reviews}}. Sending them all is {{page_bytes}} on every load, and most readers look at the first few.

{{figure: page-size}}

> Think first: Harbor Grill has {{popular_reviews}}. What does the page send, and how does a reader get the older ones?

Send {{page_size}} at a time, newest first. An "older reviews" button asks for the next page. The question is how it says which page.

| Option | Verdict |
|---|---|
| Send every review, and let the phone scroll | Breaks: {{page_bytes}} on every load, nearly all of it never read |
| Skip rows: for page three, skip two pages' worth of reviews, then send the next page | Works at a cost: a review posted while you read shifts every review down one, so the next page repeats one. And a page far back reads every row it skips. |
| Start right after the last review shown | Our pick |

{{fig:next-page}} shows the trouble with skipping, three to a page for space. A reader sees Uma, Tia and Sol. Then Jin posts, and every review moves down one place. Page two skips three and starts at Sol, again.

{{figure: next-page}}

So the request carries a bookmark instead: the time and id of the last review shown. The query starts right after it, through the index. The `<` line keeps only rows older than the bookmark, by time, then id.

```sql
SELECT id, diner, stars, body, posted_at
FROM reviews
WHERE restaurant = :harbor_grill
  AND (posted_at, id) < (:last_posted_at, :last_id)
ORDER BY posted_at DESC, id DESC
LIMIT :page_size;
```

Asking for the next page by the last item shown, not by how many to skip, is **cursor pagination**. Jin's new review is newer than Sol, so it can't land in page two. The id tells apart two reviews saved at the same instant. And an edit never changes the time, so it never moves a review between pages.

The query reads only the rows it sends, however far back the page. In exchange, there's no jump straight to page fifty. Readers page through, and few go far.

A page load is now two small reads, the newest page and the totals. But there are {{page_loads}} at peak.

## Step 6: Serve the busiest pages from memory {#busy-pages}

At peak, {{page_loads}} make {{page_reads}}, two for each load. One database serves about {{db_reads}}.

{{figure: read-load}}

> Think first: The database can't serve every read, and most loads ask for the first page of a few popular places. What do we do?

| Option | Verdict |
|---|---|
| Copies of the database to share the reads | Works at a cost: it takes {{read_copies}}, all reading the same first pages, and each a little behind, since changes reach a copy late |
| Keep every page of every place in memory | Works at a cost: memory for pages almost nobody opens, and a post must delete them all |
| Keep each place's first page and totals in memory | Our pick |

A **cache** is a fast store in memory that keeps answers ready, so they aren't worked out again. Redis is a common one. We keep one entry per restaurant, found by its id, holding the first page and the totals.

A page load asks the cache first. When the entry is there, that's a hit, and the database isn't touched. When it isn't, that's a miss: the server reads the database, and fills the entry for the next load.

When a change commits, the server deletes the place's entry, so the next load reads fresh. It waits for the commit, because a delete before it lets a reader refill the entry with the old page.

{{figure: busy-page}}

Every entry also expires after {{cache_ttl_s}}, inside our minute, in case a delete is lost. Older pages, which few readers open, still go to the database.

Enough loads hit, because most loads are of places opened many times within {{cache_ttl_s}}. One load misses, and the rest hit. The database keeps up while misses stay under {{miss_share}} of loads.

Nor is Harbor Grill's entry a hot spot, one entry so busy it swamps its machine. Its {{hot_page_loads}} all land on one cache node, one machine of the cache, and a node serves about {{cache_reads}}. When its entry is deleted, a fill takes about {{fill_ms}}, and only about {{stampede}} misses meanwhile.

If a cache node dies, a standby copy kept in step takes over. If both are lost, a fresh node starts empty. Then each server lets one fill per place run at a time, while that place's other loads wait a moment for it. Servers also cap their reads to the database, so past the cap a reader gets a short "try again".

Noor's view of her own review doesn't rely on the shared entry, the one every reader gets. When she signs in, the server lists the places she has reviewed, through the unique key, which starts with the diner. On those pages, her load also reads her one row, and it replaces any copy in the shared page.

The trade is freshness. A page can be up to {{cache_ttl_s}} old, when a delete is lost, or when a slow reader fills the entry with a page read before a change. Step 8 deals with the slow reader.

Readers are served now. But nothing yet takes down a review that breaks the rules.

## Step 7: Take down a review that breaks the rules {#take-down}

Max runs a rival restaurant. He gives Copper Pot one star, with an ad for his own place. Readers report it.

> Think first: Readers report Max's review, and Lena, a moderator, agrees it breaks the rules. What has to change, and what must change together?

Each review has a report button. A report is a row in a reports table, with a unique key on review and reporter, so each reader reports a review once. Reported reviews wait in a queue for moderators, most reported first. While Max's review waits, it stays on the page.

{{figure: report}}

Lena reads it and decides to remove it. What does a removal change?

| Option | Verdict |
|---|---|
| Hide it on the page, and leave the totals | Breaks: Max's one star stays in the sum and the count |
| Delete the row and subtract its stars | Works at a cost: no record of what was removed or why, so a wrong removal can't be undone |
| Mark it removed and subtract it, in one transaction | Our pick |

Taking a review down keeps its row. Its status goes from visible to removed, with who removed it and why. An appeal, Max asking for the removal to be undone, can bring it back. Marking a row as gone instead of deleting it is a **soft delete**.

The status and the totals change in one transaction, like a post. The update runs only if the review is still visible, and RETURNING hands back the stars of the row it changed.

```sql
BEGIN;
UPDATE reviews
SET status = 'removed', removed_by = :lena, reason = 'advert'
WHERE id = :max_review AND status = 'visible'
RETURNING stars;                    -- 1, or no row at all
-- only if a row came back:
UPDATE restaurants
SET star_sum = star_sum - 1, review_count = review_count - 1
WHERE id = :copper_pot;
COMMIT;
```

Follow it through, from just after Noor's post, with Ravi's two stars set aside. Copper Pot is 21 over 5, which is 4.2. Max's one star makes it 22 over 6, about 3.67.

Lena removes it, and Copper Pot is back to 4.2. Then the server deletes Copper Pot's cache entry.

{{figure: remove-row}}

The status check matters when a second moderator clicks remove at the same moment. That update waits for Lena's lock, finds no visible review, and changes nothing. The star comes off once.

A diner deleting their own review takes the same path, with the status deleted. A deleted review can be posted again, in the same row, and then it counts again. A removed review is different. Max can't edit it, delete it or post over it, so he can't dodge the removal.

{{figure: review-states@take-down}}

From here on, the totals count visible reviews only. The page's query adds `status = 'visible'`, and the index starts with restaurant and status. An edit reads the status with the old stars, under the same lock, and moves the totals only if the review is visible.

Removed rows and reports stay in the table, which is cheap. The real gap is the cache: the entry is deleted after the commit, so a reader who read the page just before can put it back.

## Step 8: Keep a removed review off the cached page {#stale-page}

Here's the gap. A reader's load misses the cache, and reads Copper Pot's first page, with Max's review. Lena's removal commits, and deletes the entry. Then the reader's server, a few milliseconds slow, fills the entry with the page it read.

{{figure: late-fill@old-fill}}

Max's review is back on the page, until the entry expires.

> Think first: A reader's server read Copper Pot's page just before Lena's removal, and fills the cache just after. How do we stop that fill?

Deleting the entry again a second later narrows the gap, but a slower reader can still fill after it. A shorter expiry sends more loads to the database, and Max still shows until it runs out.

Instead, give each restaurant a version: a number on its row that every change adds one to, in the same transaction. On a miss, the server reads the version first, then the page. A change in between only makes the label older than the page, which is the safe side. Every cache entry holds the version it was filled at.

After a change commits, the server doesn't delete the entry. It marks it: it writes the new version in, with the page empty. A fill is kept only if no newer version is there.

Follow it through. Copper Pot is at version 7, with Max's review, and the reader reads the page at that version. Lena's removal makes it version 8, and her server writes "version 8, empty".

The reader's fill carries the older version, so it's refused. The next load misses, and reads the page without Max's review.

{{figure: late-fill@two-versions}}

The compare and the write must be one step, or another write could slip in between. So every write to an entry, a fill or a mark, goes through one small script. That's a few lines the cache runs start to finish, with no other write in between. A write that happens only if what's stored is still what you expect, in one step, is a **compare-and-set**.

The script follows three rules:

- An older version never replaces a newer one.
- A fill at the same version as an empty mark is kept. That's the next load filling the page.
- A mark never empties a page of its own version or newer.

The mark expires after {{cache_ttl_s}}, like any entry. A server drops a fill it read more than a second ago, so a late fill can't outlive the mark that refuses it.

This costs a version on each row and each entry, and a script on each write.

Three gaps stay open. The server can die after its commit, before it writes the mark. It can fail to reach the cache. Or the cache can drop the mark early to free memory. Each time, a reader may see Max's review for up to {{cache_ttl_s}}.

And Max's ad was on the page until readers reported it and Lena looked. Clear spam should never show at all.

## Step 9: Check a review before it shows {#check-first}

Clear spam, like Max's ad, should never reach the page. So far it shows until readers report it and a moderator looks.

> Think first: How do we keep Max's next ad off the page before anyone reports it?

| Option | Verdict |
|---|---|
| A person reads every review first | Works at a cost: {{review_writes}} at peak, and every honest diner waits hours |
| Show everything, and rely on reports | Works at a cost: spam stays live until someone reports it and a moderator looks |
| A quick check before it shows, and people for the doubtful ones | Our pick |

Checking what people post before it's shown, instead of after, is **pre-moderation**. Ours is quick, so an honest diner doesn't wait.

Fast rules look for links, phone numbers and banned words, and for one account posting many reviews in an hour. A trained model, a program that learned from past spam, adds a spam score. Then a review goes one of three ways.

{{figure: post-check}}

1. A clear pass goes in as visible, exactly like a post in step 4.
2. A doubtful review goes in as pending. It waits in the moderators' queue, and no reader sees it.
3. Clear spam is refused, with the reason, and never saved.

The totals count visible reviews only, so a pending review adds nothing. When a moderator approves it, it's added in one transaction, like a post. Deleting a pending review subtracts nothing.

{{figure: review-states@check-first}}

An edit is checked again, since an honest review could be edited into an ad. It reads the old stars and the status under the row's lock, then:

- A visible review that stays visible adds the difference.
- A doubtful edit turns it pending, and subtracts the old stars.
- An edit to a pending review adds nothing.
- A clearly spam edit is refused, and the old text stays.

Each review row also counts its edits. A moderator's approval carries the count she saw, so it fails if the diner edited the text after she read it.

The check gets {{check_timeout_ms}}. If it doesn't answer in time, the review goes in as pending, and a background job checks it again a minute later. Its author still sees it on the place's page, as their own review, with a note that it's waiting.

Some honest reviews wait for a person, then. And a little spam gets past the check, for readers' reports to catch, as in step 7. That's the whole design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Noor's post on a normal evening.

{{figure: flow-post}}

1. Noor's app sends five stars and a few lines about Copper Pot to a web server.
2. The server runs the quick check, within {{check_timeout_ms}}. It passes.
3. In one transaction, the database saves the review as visible, adds 5 to Copper Pot's sum and one to its count, and adds one to its version.
4. After the commit, the server writes the new version into Copper Pot's cache entry, marked empty.
5. It answers Noor's app, which shows the review at the top.

The second is the next reader opening Copper Pot.

{{figure: flow-read}}

1. The web server asks the cache for Copper Pot's entry.
2. The entry is empty since Noor's post. So the server reads the version first, then the sum, the count and the newest {{page_size}} that are visible.
3. A script on the cache stores them, unless the entry already holds a newer version.
4. The page shows 4.2 stars from five reviews, Noor's first.
5. The next reader's load is a hit, and never touches the database.

The third is a fake review that gets past the check, and comes down.

{{figure: flow-remove}}

1. Max posts one star, with no link and no ad this time, though he never ate there. The check passes it, and Copper Pot is 22 over 6.
2. Readers report it, and it joins the moderators' queue. Lena sees the account runs a rival restaurant.
3. Lena removes it. In one transaction, its status goes to removed, only if it was visible. Copper Pot loses one star and one review, and its version gains one.
4. After the commit, the server writes the new version into Copper Pot's cache entry, marked empty.
5. The next load reads the page again, without Max's review, and the average is back to 4.2.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

This question looks easy, and that's the trap. Spend your time where the interviewer will push: the totals under two writes at once, paging, and the cache after a removal. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: one review per diner, how fresh, the order, who removes |
| 10 | Steps 1 to 3: the table, the average, the totals |
| 10 | Steps 4 and 5: two posts at once, and paging |
| 10 | Steps 6 to 8: the cache, removal, and a late fill |
| 10 | Step 9 and the follow-up questions |

Give the two traffic sizes from the scope early: reviews and page loads a second at peak. Then do each sum where it decides something, like Harbor Grill's average against one database. Expect a follow-up from Go deeper: drifted totals, ranking places with few reviews, star bars, most helpful first, splitting the database, or a flood of fakes.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and met the asks one at a time. Each fix lives somewhere on the final map.

1. One table, with a unique key and an index, saved and showed reviews.
2. The average came from a query, then from a sum and a count on the restaurant.
3. Two posts at once: the review and its totals in one transaction, adding in place.
4. Thousands of reviews: a page at a time, starting after the last one shown.
5. Page loads: each place's first page and totals in a cache.
6. Rule breakers: a report queue, a removed status, and the totals changed together.
7. A late fill: a version on each restaurant and each entry.
8. Clear spam: a quick check before a review shows.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the totals drift {#drift}

The totals are a second copy, so check them against the first. Each night, a job recounts each place's visible reviews, and compares with its totals. Recounting from the source and fixing a copy that has drifted is **reconciliation**.

{{figure: drift-check}}

A mismatch means something wrote around the design: a bug, a hand edit, a partial restore of one table. Every fix is logged, since a drift means there's a bug to find.

The job locks the restaurant's row, as a post does. It recounts, writes the new totals and adds one to the version, all in one transaction. Then it marks the cache entry empty at that version, so the wrong totals leave the cache too.

### A place with two reviews {#few-reviews}

Fig Tree has two reviews, both five stars. Harbor Grill has {{popular_reviews}}, averaging 4.8. Each page shows its plain average, but a list of the best places shouldn't put Fig Tree first.

So the ranking counts each place as if it also had fifty reviews at the site's average, say 3.9. Fig Tree's score drops to 3.94, and Harbor Grill's barely moves. A score pulled toward the site's average when a place has few reviews is a **Bayesian average**.

{{figure: few-reviews}}

It comes straight from the sum and the count we already keep. The fifty and the 3.9 are settings, tuned once.

### Five counts instead of a sum {#star-counts}

Many pages show a bar for each number of stars. Keep five counts on the restaurant instead of the sum and the count, one for each number of stars. A post adds one to its count, in the same transaction.

{{figure: star-counts}}

The sum and the count come from the five counts. An edit from five stars to four takes one from the fives and adds one to the fours.

### Most helpful first {#helpful}

Readers vote a review helpful. Keep a helpful count on each review, changed in place like the totals, with one vote per reader per review by a unique key.

The page then needs a second index, on restaurant, helpful count and id, and the bookmark carries the last review's count and id. A count can change while someone reads, so a review can move between pages. For this order, that's usually fine.

### When one database is not enough {#shards}

If the site grew far past one database's writes, we'd split the data by restaurant. Splitting the data across databases by a key is **sharding**.

{{figure: shards}}

With the restaurant as the key, a review and its totals live on the same database, and one transaction still covers both. A diner's own reviews span many restaurants, so a second, small table by diner, written in the background, serves "my reviews".

Each database has a copy kept in step, to take over if it fails. If the copy is updated asynchronously, a moment after each commit, it takes over without the last few writes. A post that was saved and answered can vanish.

The nightly recount can't see this, since the review and its add are lost together. Worse, a lost removal puts Max's review back on the page for good. So copy synchronously, before the commit returns, at least for removals. The commit gets slower, and writes here are few.

### Fake reviews and sudden floods {#fake-reviews}

Limits per account slow down one person with many fakes: a few reviews a day, fewer for a new account. A new account's first reviews can go in as pending.

A news story can bring a flood of one-star reviews from people who never ate there. When a place suddenly gets far more reviews an hour than usual, new ones go in as pending. Readers see the page as it was, with a note that new reviews are being checked.

### Updating the totals later {#totals-later}

Our totals change in the review's own transaction. Another way is to change them later, in a worker: a program that reads a queue and applies what it finds.

The server saves the review and a change row in one transaction. The change row has its own id and the difference to add. A sender then puts change rows on the queue, so no change is lost if the server dies after the commit.

The queue may hand the worker the same change twice. So the worker records each change id, in the same transaction as its add, and a repeat adds nothing. An edit or a removal of the same review is a new change, with its own id, so it still applies.

Safe to apply twice, because the second time changes nothing, is **idempotent**. Changes are split by restaurant, so one worker applies a place's changes in order.

It's worth it when writes are many and a lag is fine. Here, writes are few and the average should move within a minute, so we add in place.
