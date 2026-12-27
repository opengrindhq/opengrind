## The question {#question}

Critics and viewers rate films on hundreds of sites. Some sites have one critic, and some have thousands of viewers. Design a service that collects those ratings and shows one fair score on each film's page.

{{figure: question}}

Here's one problem to keep in mind. Glass Harbour, a new film, has been rated by four sources. Mara, Ivo and Pia are critics with one review each. PopVote is a big viewers' site, with 1,000 reviews that average 90.

{{figure: three-rules@four-sources}}

What should the page say? Steps 6 and 7 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What is a source? | A newspaper with one critic, or a site with thousands of viewers' reviews. We have {{sources}}. Each has agreed to be read, at up to {{polite_rate}}. |
| Where does a source show what's new? | Assume each has one list of its newest reviews, for all its films. |
| One score, or one for critics and one for viewers? | One score from 0 to 100, from both. No single site should decide it. |
| How soon must a new review count? | Within {{show_within}} on opening weekend. |
| And a rating that a critic changes later? | Within a day while the film is new. For an old film, within a month is fine. |
| How busy does it get? | On opening night, {{page_loads}} for one film. |
| Who says which films exist? | We're given a list: title, year and director. |

So the service must do three things.

- Collect reviews from every source, and link each one to the right film.
- Show one fair score for each film, with a short quote and a link for each review.
- Follow a rating when its critic changes it.

A film page must still open when a source is down. A busy one must open even when our own database is down.

We're not building a place to write reviews, search, or lists such as "best films of the year". A review with no rating is shown but doesn't count. We don't guess a number from its words.

## The numbers that matter {#numbers}

Three numbers shape the design. They're assumptions, so say them out loud and check them.

On opening night, one film's page gets {{page_loads}}. So the page can't work anything out while a reader waits, and most readers must get a copy.

That same film gets about {{film_reviews}} over its first weekend, or {{review_rate}}. New reviews are so rare that we can work a film's whole score out again for each one.

Every review ever saved, with its quote and link, comes to {{store_size}}. That fits on one database, so nothing here is split across machines.

So size isn't the hard part. Being right is: the right film, a fair score, and no old rating left on the page.

{{all-numbers}}

## Step 1: Show one score for a film {#one-table}

A film page shows one score, made from several reviews. Start with the simplest design that does that.

> Think first: Three critics have reviewed Glass Harbour. What's the least we need to show one score for it?

One web server and one database. A reviews table has a row for each review: the film, the critic, and a score out of 100. For now, an editor reads each review and types the row in.

Mara, a critic at a magazine called Northlight, gave Glass Harbour 4 of 5 stars. The editor types that as 80. Step 5 comes back to why.

{{figure: first-table}}

When someone opens Glass Harbour's page, the server averages the film's rows.

```sql
SELECT AVG(score) FROM reviews WHERE film = 'Glass Harbour';
```

Mara's 80, Ivo's 60 and Pia's 40 make 60.

Why keep every review, and not only the average? When a fourth review comes in, an average alone can't tell you how far to move. And nobody could check where it came from.

This works for a handful of critics. But we have hundreds of sources, and one editor.

## Step 2: Collect reviews from every source {#fetch}

Mara publishes her review on Friday at 18:00. Nobody tells us, and no editor can watch {{sources}}.

> Think first: Mara publishes at 18:00 on Northlight's site. How does her review get into our table without a person?

| Option | Verdict |
|---|---|
| Read the sources when someone opens the page | Breaks: the page waits for the slowest source, and a crowd on our page becomes a crowd on theirs |
| Wait for sources to send us each review | Works at a cost: the quickest way where a source offers it, but most won't build it for us |
| Ask each source on a schedule | Our pick |

Asking on a schedule is called **polling**. A sources table holds each source's address and the time of its next visit. Fetchers, a few small programs, pick a source that is due, ask for its list of newest reviews, and save them.

While films are opening, we visit each source every {{poll_every}}. In {{fig:poll-line}}, Mara's review waits two minutes for the next visit.

{{figure: poll-line}}

Two fetchers mustn't visit the same source at once. So a fetcher claims it first, by moving its next visit {{claim_life}} ahead. When it finishes, it sets the real next visit: {{poll_every}} after this one began.

If the fetcher dies, the source falls due again by itself, and another fetcher takes it. A visit is cut off after {{visit_max}}, well before the claim runs out.

Each source lays its reviews out differently, so each has its own small reader: a piece of code that turns its page into our rows. For now, the reader finds our film by its exact title.

The cost: a review waits up to {{poll_every}} to be found, and most visits find nothing new. And when a site changes its layout, someone has to fix its reader.

## Step 3: Save each review once {#save-once}

At 18:02 a fetcher saves Mara's review. Then it dies, before it notes that the visit is done. Two minutes later another fetcher reads the same review and saves it again. Mara now counts twice.

> Think first: A fetcher saves Mara's review and dies. The next one reads it again. How does she still count once?

Looking for the review before saving it isn't enough. Two fetchers can both look, both find nothing, and both save.

So let the database refuse the second row. Give each review a key, a value that no other row may have. Ours is the source's name with the source's own id for the review: Northlight and 5512. Saving is then one statement.

```sql
INSERT INTO reviews (source, source_review_id, film, critic, score)
VALUES ('Northlight', '5512', 'Glass Harbour', 'Mara', 80)
ON CONFLICT (source, source_review_id)
DO UPDATE SET score = EXCLUDED.score;
```

If the key is new, the row goes in. If the key is there already, that's a conflict, and its row is updated instead.

{{figure: twice}}

Something you can do twice with the same result as once is **idempotent**. Saving a review now is. So a fetcher never needs to know exactly where the last one stopped. It asks again from a little before the last finished visit, in case a review appeared while that visit was running.

This leans on the source keeping its ids. Where a source has none, the key is the review's web address.

Each review now has one row, but the row still finds its film by the exact title. Two films are called Glass Harbour.

## Step 4: Link each review to the right film {#link}

Mara's review is for Glass Harbour. One film of that name opened this week, and another came out in 1998. PopVote spells it "Glass Harbor", which matches neither.

> Think first: Northlight has a review of "Glass Harbour", and we know two films by that name. How do we choose, and what exactly do we link?

Start with what to link. Northlight has its own page for the film, number 812, and all its reviews of the film hang from that page. PopVote has a page with a thousand reviews on it.

So link the source's page, not each review. A links table has one row for each source's page: Northlight's 812 is our film 7. We decide once, and every later review from that page follows.

Now for how to choose. Deciding whether two records mean the same real thing is called **entity resolution**.

We compare the title, the year and the director. If exactly one of our films agrees on all three, link it. Names may differ by a letter or two.

If not, the page waits for an editor. Its reviews are saved, but they don't count yet. We never guess.

{{figure: links}}

In {{fig:links}}, Northlight's page and PopVote's page both match the new film, though PopVote is one letter off. Tern, a small blog, gives a title and no year. Two films fit, so an editor reads the review and picks the 1998 film. Tern was writing about its return to cinemas.

| Option | Verdict |
|---|---|
| Match the title exactly | Breaks: it can't tell the two films apart, and misses "Glass Harbor" |
| Pick the newest film with that title | Breaks: Tern's review of the 1998 film lands on the new one, and nobody notices |
| Have an editor check every review | Works at a cost: right, but PopVote's thousand reviews need only one decision |
| Link the source's page once, and ask an editor when unsure | Our pick |

A review row now keeps the source's page, not our film. So fixing a wrong link means changing one row, and all its reviews move together.

The cost is the wait for a person. Editors see the pages with the most waiting reviews first. A film that isn't on our list waits there too, until it's added.

The right reviews are together now. But Mara gave stars, Ivo gave a number out of ten, and Pia gave a letter.

## Step 5: Put every rating on one scale {#one-scale}

Mara gave 4 of 5 stars, Ivo gave 6 out of 10, and Pia gave a D. No average of 4, 6 and D means anything.

> Think first: Mara gave 4 of 5 stars, Ivo 6 out of 10, and Pia a D. What do we store?

Turn each rating into a number from 0 to 100. Putting ratings from different scales on one scale is called **normalisation**.

{{figure: scales}}

Stars and numbers go by their share: 4 of 5 is 80, and 6 out of 10 is 60. Letters need a small table for each source that uses them. Pia writes for Dockside, and an editor has said once that Dockside's D is worth 40.

The row keeps both: what the critic wrote, "4 of 5 stars", and our 80. Say we later decide that a D means 45. We can then work every score out again from what was written. With only the 40 saved, the D would be gone.

The cost is that a letter has no true number. The table is a judgement, so it's written down in one place, and it's the same for every film.

The numbers can be averaged now. Then PopVote's thousand reviews arrive.

## Step 6: Stop one big site deciding the score {#weigh}

PopVote's 1,000 reviews average 90. Average every review, and Glass Harbour's score rounds to 90, the same as PopVote's own. Mara, Ivo and Pia might as well not have written.

> Think first: Three critics average 60. A thousand PopVote reviews average 90. What should the page say, and why?

Average inside each source first. That gives four numbers: 80, 60, 40 and 90. Then combine the four, and decide how hard each one pulls. An average in which some values pull harder is a **weighted average**, and the pull is called a weight.

One way is to give every source the same weight. That gives 68. No site can take over, but Pia alone pulls as hard as a thousand viewers.

A thousand people do tell us more than one person does. But they don't tell us a thousand times more. They're one crowd on one site, with much the same tastes. So let a source's weight grow slowly with its reviews of this film.

{{figure: weight-line}}

One review weighs 1, ten weigh 2, and a hundred weigh 3. Each step up takes ten times as many reviews. The formula is 1 + log10 of the source's reviews of the film.

So PopVote weighs 4, and each critic 1. Multiply each source's number by its weight, add them up, and divide by all the weights together.

```text
80 + 60 + 40 + (4 x 90) = 540
1 + 1 + 1 + 4           = 7
540 / 7                 = 77
```

{{figure: three-rules}}

The same four sources give three scores under three rules.

How slowly the weight grows is a choice, not a fact. With only three critics, PopVote still holds 4 of the 7. For a big release it's the other way round: hundreds of critics outweigh a few big sites. We keep the rule in one place, publish it, and use it for every film.

Glass Harbour gets 77 from four sources. Another film, Quiet Orbit, has a single review, a 90. So it gets 90.

## Step 7: Be careful with very few reviews {#few-reviews}

Quiet Orbit's page says 90, well above Glass Harbour's 77. One person's opinion looks like a verdict.

> Think first: Quiet Orbit has a single review, a 90. Should its page say 90?

A score built on one review jumps about. One more review, of 30, would drop it from 90 to 60.

So start every film as a typical one. Before any review counts, each film holds the score of a typical film, which is 60 here, with a weight of 5. Real reviews are then added on top, weighed as in step 6. So Quiet Orbit's one review weighs 1.

An average that starts from a typical value and moves as evidence comes in is a **Bayesian average**.

```text
Quiet Orbit     (5 x 60) + 90  = 390    390 / 6  = 65
Glass Harbour   (5 x 60) + 540 = 840    840 / 12 = 70
```

{{figure: pull}}

Now the film with more behind it is ahead. And a second review of 30 would move Quiet Orbit only from 65 to 60.

The typical film's pull fades as reviews arrive. Its weight of 5 counts as much as five critics. Once a film's sources weigh 95 together, the typical film is one twentieth of the mix, and moves a 77 by less than one point.

We could hide the score until there are enough reviews. That's honest and simple, but many small films would never show one.

Starting from a typical film has a cost too. A small film that really is a 90 is shown lower until more people review it. So the page says how many reviews are behind each score. A film with no reviews shows no score at all.

The score is fair now. But we work it out on every page load, and Friday night is coming.

## Step 8: Work the score out once per change {#save-score}

On opening night, {{page_loads}} would each average up to {{film_reviews}}. That's {{rows_per_second}} read, to get the same answer every time.

> Think first: {{page_loads}} each average the same {{film_reviews}}. When does the answer actually change?

The score changes only when a review does. For the busiest film that's {{review_rate}}, on average over the weekend.

{{figure: one-minute}}

So **precompute** the score: work it out when a review changes, and save it. A page load then reads the saved score, and nothing is worked out while a reader waits.

A scores table has a row for each film. The fetcher that saves a review also reads all the film's reviews again, works out the score, and writes it there. All of it is one transaction: a group of changes the database makes together or not at all.

```sql
-- Glass Harbour is our film 7
WITH per_source AS (
  SELECT r.source,
         AVG(r.score) AS average,
         1 + LOG(10, COUNT(*)) AS weight
  FROM reviews r
  JOIN links l ON l.source = r.source AND l.source_film = r.source_film
  WHERE l.film_id = 7 AND r.score IS NOT NULL
  GROUP BY r.source
)
SELECT (60 * 5 + SUM(weight * average)) / (5 + SUM(weight)) AS score
FROM per_source;
```

We could keep running totals instead, and add each new review to them. That reads less. But a changed review, a removed one and a corrected link would each need their own way to undo the old value. One mistake would stay in the total for good.

Starting from the reviews each time, all of those need the same code. Each change costs a read of a few thousand rows, which takes milliseconds. For the busiest film, that's about once a minute. At many millions of reviews for one film, running totals would earn their trouble.

The saved score is a second copy of what the reviews say. So now it can be wrong while the reviews are right.

## Step 9: Never leave a score behind its reviews {#never-behind}

Ivo's and Pia's reviews are saved at the same moment by two fetchers. Neither fetcher has committed, which means finished its transaction. So neither can see the other's review, and each works out a score without it.

> Think first: Ivo's and Pia's reviews are saved in the same second. How do we make sure the score ends up with both?

{{figure: two-savers}}

Pia's fetcher writes 71. Then Ivo's writes 73 over it. With both reviews, the score is 70. Nothing will fix it until another review comes, and nothing even says that it's wrong.

So make it possible to tell. Give each film a change number. Anything that changes what a score is made from adds one to it: a review saved, changed or removed, or a link made or moved. The change and the new number are saved in the same transaction.

```sql
BEGIN;
-- save the review, as in step 3; if the row really changed:
UPDATE scores SET changes = changes + 1 WHERE film_id = 7;
COMMIT;
```

A save that changes nothing adds nothing. Fetchers save the same rows again all the time, and that shouldn't cost a new score.

The fetchers no longer do the sums. A separate program, the score worker, does. It reads the change number and the reviews as they stood at one moment, and saves the score with that number beside it. A number like this, which goes up with each change so that two copies can be compared, is a **version number**.

If the score's number is lower than the film's, the score is behind, and a worker works it out again. A score is saved only over one with a lower number, so a slow worker can't put an old score back.

```sql
UPDATE scores SET score = 73, as_of = 1042
WHERE film_id = 7 AND as_of < 1042;
```

Here is the same clash again. Before it, only Mara's and PopVote's reviews are in, and the film is at change 1,041. "As of" is the change its score was worked out at.

{{figure: change-numbers}}

The worker looks after Ivo's review and before Pia's. It saves 73, as of 1,042. But the film is at 1,043 by then, so the score is visibly behind. The worker looks again, and saves 70.

| Option | Verdict |
|---|---|
| Lock the film, so that others must wait, while a fetcher works out its score | Works at a cost: it's right, but reviews of a busy film wait in line, each pays for its own sum, and every part that touches a review must know how to score a film |
| Put a "work this out" message on a queue after saving | Works at a cost: a crash between the save and the message loses the message, so something still has to look for missed films |
| Mark the film "needs work", and clear the mark after the sum | Breaks: a review saved during the sum sets a mark that the worker then clears |
| A change number on the film and on its score | Our pick |

The cost is a short wait. A worker looks for films that are behind every {{score_check}}. An index, a list the database keeps so it can find rows quickly, holds only those films. So the look is cheap.

The wait helps, too: fifty reviews in one visit need one sum, not fifty.

We run two score workers, so one can die. If both pick the same film, the rule about higher numbers makes that harmless. If one crashes halfway, the film is still behind, and the next look finds it.

The score is fair, and it's right within seconds. But one database still answers every page load.

## Step 10: Keep the page fast on opening night {#opening-night}

A page needs {{reads_per_load}} from the database: the film, its score, and its latest reviews. On Friday night that adds up to {{page_queries}}. One database answers about {{db_reads}}.

> Think first: {{page_loads}} want one page, and the score on it changes about once a minute. Where should the page come from?

Everyone sees the same page. So build it once, and keep copies close to readers. That's a **CDN**: machines in many cities that hold copies of pages.

Each copy is fresh for {{copy_life}}. When that time is up, the location sends us one request for a new one, and shows the old copy until it arrives. {{fig:copy-minute}} shows two minutes at one location.

{{figure: copy-minute}}

With {{locations}}, that's {{origin_loads}} for Glass Harbour's page. It stays the same however many people open it.

A copy also covers for us. If our servers or our database are down, each location keeps showing the last copy it has, for up to {{outage_copy}}. That's our choice: long enough to repair almost anything. The page carries the time of its score, so a reader can see how old it is.

| Option | Verdict |
|---|---|
| Add read copies of the database | Works at a cost: it takes {{db_copies}} with a spare, all answering the same question |
| Keep each page copy until the score changes, then delete it everywhere | Works at a cost: fresher, but one lost delete leaves an old score up, so copies need an end time anyway |
| Keep each page copy for a minute | Our pick |

The cost is age. While our side is up, a page can be up to {{page_age}} old: its fresh time, and as long again while a new copy comes.

And a film that few people open is seldom in the CDN. Those pages still come from our web servers, a few of them now, and from the database. Together they need about {{other_reads}}, well inside what it can answer.

The weekend is over. On Tuesday, Mara changes her mind.

## Step 11: Notice when a critic changes a rating {#changed-mind}

On Tuesday at 9:00, Mara watches the film again and drops her rating from 4 stars to 2. She tells nobody. Northlight's list of newest reviews doesn't move, because her review isn't new. We'd show her old rating for good.

> Think first: On Tuesday Mara quietly drops her rating from 4 stars to 2. How do we find out, and what happens then?

Read old reviews again. A second group of workers, the re-readers, goes back to each source's film pages. The question is how often.

Take the biggest source. Reading all of it takes {{big_requests}}. Doing that every day means {{reread_daily}}, and it allows {{polite_rate}}.

But most changes come early, while people still talk about the film. So look often at first, and seldom later: every day for a film's first {{new_for}}, then once a month. That's **adaptive polling**. {{fig:reread-load}} puts the two plans next to the limit.

{{figure: reread-load}}

Our plan needs {{reread_plan}}, which leaves most of the limit for finding new reviews.

Fetchers and re-readers share that limit. The source's row in our database holds the next free second. Before each request, a worker takes that second and moves it on by one. A re-reader pauses while a fetcher is visiting the same source.

A re-reader opens Northlight's page 812 on Tuesday at 14:00 and finds 2 stars. From here, nothing is new. The save finds the same key and updates Mara's row from 80 to 40. The film's change number goes up, and a score worker sees that the score is behind.

{{figure: mind-changed}}

As {{fig:mind-changed}} works out, the page goes from 70 to 67, within minutes. With hundreds of sources, one critic would move it far less.

Where a source can tell us what changed since yesterday, asking for that is better. Many can't.

The cost of reading again is that a change to an old film's rating can take a month to show. That's what we agreed.

So a late review, a changed rating and a corrected link all end the same way: a row changes, and the score is worked out again. That's why this step needed only one new part.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a new review, on a night when nothing goes wrong.

{{figure: flow-new}}

The fetcher and the score worker never talk to each other. Only the change number joins them, so either can stop for a while.

The second is a rating that changed.

{{figure: flow-change}}

From the save on, it's the first flow again. Here are the main tables. Go deeper adds two small ones: the sources on hold, and the critics who write for more than one source.

{{figure: stores}}

The scores table can be built again from the rest. The reviews can be fetched again, slowly. The links that editors chose by hand can't, so those matter most in a backup.

## In the interview {#interview}

Spend your time on the score and on changes. They're what makes this question different. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a source is, one score, how soon, how busy |
| 8 | Steps 1 to 3: one table, visits on a schedule, each review saved once |
| 14 | Steps 4 to 7: the right film, one scale, a fair score |
| 10 | Steps 8 and 9: a saved score that's never left behind |
| 8 | Steps 10 and 11: opening night, and a rating that changes |

Work the fair score out loud on four sources. An interviewer can follow 80, 60, 40 and 90, and can see each rule fail.

Expect a push on one of these. Each is answered under Go deeper.

- Where do the typical film's 60 and 5 come from?
- Thousands of people post one star in an evening. What does the page say?
- An editor linked the wrong film. How do you fix it?
- A source changes its layout, and your reader finds no reviews. What happens to the score?
- A site has no list of its newest reviews, only a page for each film. Do your visits still fit its limit?
- The database dies on opening night. What do readers see?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one review, and added a part each time it got stuck.

1. Nobody tells us it exists: visit each source on a schedule.
2. It's read twice: give it a key from the source.
3. Two films share a name: link the source's page once, and ask an editor when unsure.
4. Every source rates in its own way: one scale, with the original kept.
5. A crowd drowns the critics, or one review decides: slow weights, and a typical film to start from.
6. The page is too busy to do sums: save the score, with a change number that shows when it's behind.
7. A crowd opens one page: copies near the readers, each fresh for a minute.
8. The rating changes later: read it again, often at first and then seldom.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Tuning the score {#tuning}

**Where 60 and 5 come from.** The 60 is the average score of all films, worked out again now and then.

The 5 can be tested. Take films with many reviews, hide all but the first few, and work out the score with a pull of 2, 5 or 10. Keep the pull that lands closest to each film's later score.

**A source that's always generous.** Compare it with other sources on films they've both rated. If it's 8 points kinder over a hundred shared films, take 8 off its ratings. The cost is a score that's harder to explain, so leave this out at first.

**Hundreds of critics against a few sites.** On a big release, 300 critics weigh 300, and PopVote's viewers weigh 4. If viewers should count for more, work out a score for each group, and give each half. Or show both. Ask which.

**Changing the rule.** A new rule changes every film's score. So add one to every film's change number, a few thousand films at a time. The score workers then go through them in the background. For a while, some films are on the old rule and some on the new.

### A flood of one-star reviews {#vote-flood}

One evening, 3,000 people post PopVote's lowest mark, worth 10, on Glass Harbour. Many people posting low ratings together to drag a score down is called **review bombing**.

{{figure: flood}}

PopVote's average falls from 90 to 30. Its weight caps how hard it pulls, but not how far its own average can fall. So the score drops from 70 to 49.

The fix is to notice the jump. Once a source has a hundred reviews of a film, its average moves slowly. If it moves by more than 10 points in an hour, hold it.

While it's held, the score keeps using the source's last good average and count, and the page says that PopVote's rating is being checked. The hold is saved as a row, and it adds one to the change number like any other change.

An editor then looks. They can let the new average in, or leave out the reviews from that evening. If the flood comes in a film's first hours, there's no good average to keep, so the source waits outside the score.

A slow flood, spread over weeks, would pass this test. Comparing PopVote with the other sources, as in the last section, is what catches that.

### A wrong link, and one review on two sites {#link-mistakes}

An editor sees that Tern's page was linked to the wrong Glass Harbour. The fix changes one row in the links table. In the same transaction, both films' change numbers go up by one. Both scores are then worked out again: one without Tern, and one with it.

There's a race to close. A save looks up the link, to know whose change number to raise. If an editor moves the link at that moment, the wrong film's number could go up. So both lock the link's row while they work, and one waits for the other.

One review can also appear on two sites, when a critic's piece is reprinted. It should count once. We keep a list of critics, with the sources each one writes for. When one critic has two reviews of one film, only the first one we saw counts, and the page still links to both.

Some newspapers have no page for a film, only the review itself. Then the review is the page. It gets its own link row and its own decision. These sources are small, so the work stays small.

### A slow fetch that saves last {#slow-fetch}

A fetcher reads Mara's 4 stars, then hangs. Later, another fetch reads 2 stars and saves them. Then the first one wakes up and saves 4. The old rating is back, and the change number says all is well.

The claim from step 2 doesn't stop this. It has run out by then, but the sleeping fetcher doesn't know.

So each fetch takes a number from the database when it starts, and each number is higher than the last. The row keeps the number of the fetch that wrote it. A save goes through only if its number is higher than the row's, and that's checked in the same statement as the save.

{{figure: slow-fetch}}

Fetch 8 tries to write over fetch 9, and is refused.

A small gap is left. If two fetches overlap, the one with the higher number may have read the page first. Claims make that rare, and the next time we re-read the film puts it right: within a day for a new film, or a month for an old one.

### A site breaks, or a review disappears {#site-breaks}

**A source is down.** Its visits fail. One failure is often a blip, so the first retry comes at the usual time. From the second failure on, we wait longer each time, up to an hour, so we don't slow its recovery. That's **backoff**.

Its saved reviews still count, and readers notice nothing. After a day, the page says when that source was last read.

**A source changes its layout.** Our reader opens PopVote's page and finds no reviews. If we believed it, a thousand reviews would vanish from the score.

So an empty or half-empty result changes nothing. If more than a tenth of a film's reviews are missing at once, and more than a few, we stop reading that source and call someone to fix its reader. Where a source has one review for each film, we look across its films instead.

**A review is taken down.** One review missing from an otherwise normal source is different. If it's missing again a day later, we mark it removed. It stops counting, and the change number goes up by one.

### Is it really on the page in time? {#fifteen-minutes}

We promised that a new review counts within {{show_within}} on opening weekend. Add up the slowest path.

{{figure: slowest-path}}

Visits start {{poll_every}} apart, however long each one takes. Mara publishes just after one starts, so her review waits {{poll_every}} for the next. That visit fails, and the first retry comes at the usual time. By then it's been {{slow_found}}.

The retry works, but it may take {{visit_max}}, and a score worker looks within {{score_check}}. Last, a copy of the page may be {{page_age}} old.

That's {{slow_shown}}, inside the promise. If the retry fails too, the promise is broken for that review.

The promise leaves out a source that's down. It also leaves out a page that waits for an editor, so on opening weekend an editor is on duty.

**What to watch.** Timing the reviews that arrive isn't enough, because one that's never fetched has no time to measure. So raise an alarm on what has gone quiet:

- a source with no good visit for {{show_within}};
- a film whose score has been behind for over a minute;
- a busy source with nothing new for far longer than usual. Its reader may be broken, because a visit that finds nothing looks normal.

### The database dies on opening night {#database-dies}

One database holds everything, so plan for losing it. Keep a **standby**: a second database, on another machine, that gets every write before we call that write saved.

If the only standby dies, writes would stop. So run two, and wait for either. But then one of them may lack the last few writes.

One program, the failover manager, decides. First it cuts the old database off, so that it can't come back and take writes. Then it picks the standby that's further ahead. It's usually done within a minute.

Until then, Glass Harbour's page keeps coming from the CDN, with the time of its score on it. A film that nobody has opened lately has no copy, so its page says to try again in a minute. New reviews wait at their sources, and the next visits find them.

Losing all three is the case for backups. Reviews can be fetched again, but the links that editors chose can't. So a backup leaves the building every hour, and at most an hour of their work has to be done again.

In a backup, the reviews, the change numbers and the scores are all from the same moment, so no score is wrongly up to date. Every source is then read again from before that moment, and the changes flow through as usual.

### Other ways {#other-ways}

**The share of good reviews.** Count a review as positive if it's 60 or more, and show the percentage. It's easy to explain. But a film that everyone finds just good enough scores 100, and so does a masterpiece.

**Sources that send us reviews.** The call goes through the same save, with the same key. Keep a daily visit as well, because a lost call would lose a review.

**A source that gives only its average and its count.** Save them as one row, and use them where we'd have averaged its reviews. When the row changes, the change number goes up by one.

**A source with no list of its newest reviews.** It has only a page for each film. Visiting all {{new_films}} that are new, every {{poll_every}}, takes {{per_film_visits}}, and it allows {{polite_rate}}.

So visit films that are opening or getting reviews every {{poll_every}}, and quiet ones every hour or so. The cost: a quiet film's next review can be an hour late.

**A log between the fetchers and the database,** such as Kafka: a list of new reviews that many programs can read. It earns its place when several other services want every review too. If search comes in, its store can follow the change numbers, as the score workers do.
