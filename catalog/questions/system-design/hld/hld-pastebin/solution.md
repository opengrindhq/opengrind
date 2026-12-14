## The question {#question}

Nadia, a developer, pastes a short script that fixes a build error. She sets it to end after a week, and sends the link to her teammate Owen, who works an ocean away. Later she posts the link in a busy forum thread. Design the site behind it: a pastebin, where anyone can paste text or code and get a link to share.

{{figure: question}}

Here's one problem to keep in mind. Nadia's paste ends on Friday at 18:00. Owen opens it at 17:55, and again at 18:01, from the same desk.

He shouldn't see it the second time. Step 8 makes sure he doesn't.

{{figure: owen-deadline@problem}}

## What we're building {#scope}

Ask before you design. The answers shape everything after.

| You ask | They say |
|---|---|
| What goes in a paste, and how big can it be? | Text or code only, up to {{max_paste}}. No files, no editing, no search. |
| Who may read a paste? | Anyone with its link. It should be hard to find by chance, but it isn't a password. A link someone has copied can't be taken back. |
| Which ends can a paste have? | A day, a week, or never. Once the end passes, nobody may open it, even if its text is removed later. |
| How fast? | An open served near the reader answers well under 100 ms. |
| How safe? | Reads work {{availability}} of the time. A paste we've accepted is never lost, even if we lose a whole region: a group of data centers in one area. |
| What if one paste is shared widely? | One paste of {{viral_paste}} can get {{viral_opens}}. That must not become the same load on our storage. |

So we're building three things: saving a paste and giving back its link, opening it fast from anywhere until its end, and clearing ended pastes away.

About {{pastes_per_day}} arrive, about {{average_paste}} each. Each is opened about {{opens_per_paste}} in its life.

We're not building accounts or private pastes, which come back in the Go deeper section, nor editing, search, attachments or spotting harmful content.

## The numbers that matter {#numbers}

Three numbers decide this design. Each comes back where it's used.

- **Opens against new pastes.** At peak, {{peak_reads}} arrive, against {{peak_writes}}: the busiest minutes run at {{peak_factor}} times the day's average. There are far more opens than new pastes, so most of the design is about reads, and the write path stays simple and careful.
- **Text that never ends.** Each year of pastes that never end adds {{yearly_growth}} of text, counting every copy. It needs a store of its own that grows without trouble.
- **One shared paste.** If every open of Nadia's paste came to us, it would pull {{viral_origin_bytes}} of text. Copies have to sit near the readers.

## Step 1: Save a paste and open it by its link {#first-paste}

Nadia pastes her script, picks one week, and wants a link for Owen. Start with the simplest thing that works.

> Think first: What's the least we need to save Nadia's paste and open it by its link?

One server and one table. Each row holds a paste: its number, its text, and when it ends. A paste that never ends has no end time.

```sql
CREATE TABLE pastes (
  id      BIGSERIAL PRIMARY KEY,
  body    TEXT NOT NULL,
  ends_at TIMESTAMPTZ          -- empty: never ends
);

-- Nadia saves her script for a week
INSERT INTO pastes (body, ends_at)
VALUES (:text, now() + interval '7 days')
RETURNING id;                  -- 1041
```

The server answers with a link that holds the row number, such as paste.example/1041. Opening it reads the row, but only while the paste may still be shown.

```sql
-- Owen opens /1041
SELECT body FROM pastes
WHERE id = 1041
  AND (ends_at IS NULL OR ends_at > now());
```

SQL is the language most databases speak. Here BIGSERIAL is a number that counts up, and TIMESTAMPTZ a date and time. now() is the database's own clock, and RETURNING gives back the new number.

No row back means "gone". The server sends the text as plain text, and tells the browser not to guess another type. So a pasted script can't run in Owen's browser.

{{figure: paste-table}}

Notice who decides the time: the database. It sets the end time when the row goes in, and compares it with its own clock on every read. Server clocks drift apart by seconds, but none of them enters into it.

The read checks the end itself, because nothing removes ended rows yet. Step 9 shows that this check is what ends a paste, whenever removal runs.

This is fine for a small site. But Nadia's link ends in her row number. Owen sees 1041, and wonders what 1042 holds.

## Step 2: Make links hard to guess {#random-link}

Owen changes 1041 to 1042 in Nadia's link. He gets a stranger's paste: a config file with a password in it.

{{figure: walk-links}}

> Think first: Owen reads a stranger's paste by changing one digit. What should a link be made of?

A link that counts up tells you every other link. Walking through links one after the next, to find pastes nobody shared with you, is **enumeration**. A link must say nothing about any other.

| Option | Verdict |
|---|---|
| A counter | Breaks: every link tells you the next one |
| The time of the paste | Breaks: easy to guess, and two pastes in the same moment clash |
| A hash of the text, a short fingerprint worked out from it | Breaks: the same text always gets the same link, so anyone can test a guess at what someone pasted |
| Links made ahead of time and handed out | Works at a cost: another service and its store to keep running, and a crash loses the links it had handed out |
| Random bits from a secure source, inserted only if free | Our pick |

Each paste gets {{link_bits}} from a secure random source, the kind made for keys rather than the quick kind made for games. Written in letters, digits and two marks, that's {{link_chars}}. Nadia's link becomes paste.example/dAHfwCkIjcVxcixh.

Could two pastes draw the same link? Across a whole year of pastes, the odds that any two match are about one in {{clash_one_in}}. Rare, but not impossible, so the server inserts the row only if the link is free. ON CONFLICT DO NOTHING below means: if the link is taken, insert nothing.

```sql
INSERT INTO pastes (link, body, ends_at)
VALUES ('dAHfwCkIjcVxcixh', :text, now() + interval '7 days')
ON CONFLICT (link) DO NOTHING;   -- no row back: draw again
```

The link is the table's key, so a second insert of the same link is refused, and that server draws again. The check and the insert are one step on the database. As a read and then a write, two servers could both see the link free and both insert. As one step, only one wins, as {{fig:clash}} shows.

{{figure: clash}}

The cost is a longer link, which is fine: people click a paste link rather than type it. And a link is not a password. Anyone who holds it can open the paste and pass it on.

Every paste, text and all, still sits in one table, and many never end. How big does it get?

## Step 3: Keep the text apart from its record {#split-store}

Most pastes never end: {{never_share}} of them. Each year of them adds {{yearly_growth}} of text, counting {{copies}} of everything, one per region, as step 7 explains.

The small part that decides whether a paste may be shown, its link and its end, adds only {{yearly_records}} a year.

{{figure: growth}}

> Think first: Pastes that never end keep adding terabytes of text a year. Where should the text live?

Each part has its own needs. The small part is checked on every open, and looked up by link or by end time. The text is big, up to {{max_paste}}, and never changes once written.

So split each paste in two. A small record holds the link, the end time, the size and the private name of the text. It lives in the database. The text lives in **object storage**, such as S3: a store for files, each written and read whole by its name, that grows as far as you fill it.

{{figure: two-halves}}

An open checks the record first, then fetches the text by its private name. Readers never fetch from object storage themselves: it doesn't check the end time, so an ended paste would stay readable.

| Option | Verdict |
|---|---|
| Keep the text in the row, and split the table over more machines | Works at a cost: even at {{average_paste}} a paste, the text is most of each row. The table grows by terabytes a year, so we keep adding machines and moving rows |
| Object storage alone, the end time kept beside each text | Works at a cost: every check of the end time is a call to the big store, and nothing can ask which pastes end this hour |
| A small record in a database, the text in object storage | Our pick |

Object storage grows without our moving data between machines, so years of pastes that never end become a bill, not a redesign. The records grow slowly; the Go deeper section splits them once one machine is full.

The cost: saving a paste now writes to two stores. Nothing makes both writes happen together.

## Step 4: Write both halves before giving out the link {#create-order}

To answer fast, a server saves Nadia's record, answers her with the link, and only then starts saving her text. It stops before the text is saved: a crash, or a new version of our code being rolled out. Nadia sends the link anyway, and Owen finds a paste with nothing in it.

{{figure: crash-points@answer-first}}

> Think first: Two stores, two writes, and the server can stop between them. Which goes first, and when do we answer?

A server can stop between any two steps. So order the writes so that a stop leaves only something nobody can reach.

1. Draw the link.
2. Write the text under a private name that starts with the hour and holds the link, such as 2026-12-07T14/dAHfwCkIjcVxcixh-q3. A few random characters end the name, so a clash on the link never overwrites another paste's text.
3. Insert the record, if the link is free.
4. Answer Nadia, only once the record is in.

{{figure: crash-points@text-first}}

Now a stop before the record leaves text that no record names. Nadia got no link, so nobody can reach it. Such text is an **orphan**.

| Option | Verdict |
|---|---|
| Record, answer, then text | Breaks: a stop before the text leaves a live link with nothing behind it |
| Record, text, then answer | Works at a cost: a stop leaves a record naming missing text. Nobody holds its link, but records are the costly store to sweep |
| Text, record, then answer | Our pick |

Orphans cost a little storage, so a sweep job removes them. Once an hour, it lists the text written in the hour that ended {{orphan_grace}} ago. The hour at the front of each name keeps that list short.

For each name, the sweep looks up the link it holds. If that link has no record, or its record names other text, the sweep removes the text.

{{figure: sweep-hour}}

Why wait {{orphan_grace}}? A create in progress has written its text, but not yet its record. A create gives up long before the hour is out, so the sweep never removes text whose record is still coming. A missed run's hour is taken by the next run.

If the insert finds the link taken, which almost never happens, the server draws again and rewrites the text. The first text becomes an orphan for the sweep.

The cost is a sweep job, and text that lingers an hour or two after a crash. Every open still makes two lookups in our one region, and Owen is an ocean away.

## Step 5: Answer opens near the reader {#edge-cache}

An open served near the reader should answer well under 100 ms. Owen is an ocean away from our region. Each round trip, a message there and its answer back, takes about {{far_rtt}}.

A new connection needs {{open_round_trips}} before the first byte arrives: one to connect, one to agree on encryption, and one for the request. That's {{far_open}}.

> Think first: Owen is an ocean away, and opens served near him must answer well under 100 ms. Where should his answer come from?

So bring the answer to Owen. A **CDN**, a content delivery network, is a set of servers in many cities. Each one is a cache: it keeps copies of what's opened near it, ready to hand out.

A paste's text never changes, so a copy is correct until the paste ends. For now, each copy is kept for {{copy_life}}.

Owen connects to the server in his own city, {{near_open}} to the first byte. If it has a copy, it answers at once. If not, that's a miss: it asks our servers over a connection it keeps open, so a miss adds only one ocean round trip.

{{figure: far-open}}

So Owen's first open, a miss, takes {{first_open}}: over the target, but far from the {{far_open}} of before. Every later open in his city is served from the copy.

{{figure: edge-hit}}

| Option | Verdict |
|---|---|
| Read copies of the database, more machines that each hold every record | Works at a cost: more reads a second, but Owen's open still crosses the ocean |
| A cache in our region, such as Redis: a fast store that keeps answers ready in memory | Works at a cost: it saves the lookups, not the ocean |
| Copies in servers near the readers | Our pick |

The copies buy distance, but they don't take the load off us. Most pastes are opened a few times, in different cities, often more than {{copy_life}} apart, so most of their opens miss.

We size our side, then, as if every open at peak reached us: {{peak_reads}}, against {{node_reads}} for one database machine. Read copies didn't help with distance, but they do share this load.

A read copy, or replica, is a database machine that gets each new record from the main one a moment after it's written. Records never change, so any copy answers as well as the main one. We run {{record_machines}}, each at half its most, so there's always room to spare.

A read copy may not yet have a record made a moment ago. So when it has no row for a link, the read asks the main database before saying "not found". The sweep from step 4 asks the main database too.

One copy per paste per city works while a paste is opened a few times a minute. But Nadia is about to post her link to a crowd.

## Step 6: Survive one paste opened by a crowd {#viral-paste}

Nadia posts her link in a busy forum thread, and {{viral_opens}} soon reach the cities. With no copies, the crowd would pull {{viral_origin_bytes}} of text from us. Warm copies, ones a city already holds, take nearly all of it.

The trouble comes when the copies are cold: none yet at first, and none again each time a city's copy runs out. Each of {{edge_cities}} gets {{city_opens}}.

A fetch from our servers takes at least {{cold_fetch}}, more for far cities. Until it returns, every open in that city misses. That's {{city_misses}} in each city, and {{cold_burst}} in all.

All {{record_machines}}, each half busy, have room for {{node_tenth}} more in that time. In a far city, the fetch is slower and more opens pile up.

{{figure: cold-burst}}

> Think first: The copies of Nadia's paste go cold in every city at once, with thousands of opens a second in each. What reaches us?

More servers on our side won't help: each would fetch the same record and text. Instead, let the first miss for a paste fetch, and make the others wait for its answer. That's **request coalescing**: many requests for one thing become one fetch, and the rest share its answer.

{{figure: cold-crowd@many}}

{{figure: cold-crowd@one}}

A city has many servers, so they agree on who fetches. Each link's misses go to one server in that city, picked by a hash of the link: a number worked out from it. So a city acts as one cache, with one fetch per paste.

That still leaves one fetch from every city at once. So we add a shield: a regional cache between a group of cities and our servers. A city's miss asks its shield, and the shield, too, lets only the first miss for a paste fetch. Our servers see one fetch per shield, {{shields}} however big the crowd.

{{figure: shield}}

Cities served by one shield got their copies at the same moment, so they would also run out together. So each city shortens each copy's life by its own small random amount. The spread only ever shortens a life, and step 8 shows why that matters.

| Option | Verdict |
|---|---|
| More servers behind the cache | Breaks: they all fetch the same record and the same text |
| Make copies live longer | Works at a cost: fewer cold moments, but the first spread is still cold, and a copy lives on longer after its paste ends |
| One fetch per paste per city, and per shield | Our pick |

The cost: those who wait add the fetch's time to their open. If the one fetch fails, they all get "try again", rather than thousands of repeat requests at once. A fetch gives up after {{fetch_timeout}}, so nobody waits long.

Everything behind the copies still sits in one region. Midweek, that region goes down.

## Step 7: Keep pastes through a lost region {#region-loss}

Reads must work {{availability}} of the time. That allows {{downtime_month}} of failed reads a month. And an accepted paste must survive the loss of a whole region. Midweek, our main region goes down.

> Think first: Our main region goes down midweek. Which pastes must survive, and when do we tell Nadia her paste is saved?

Every paste whose link we gave out must survive, so a second region must hold both halves before Nadia gets her link.

| Option | Verdict |
|---|---|
| A backup each night | Breaks: a lost region loses up to a day of pastes whose links are already shared |
| Copy to other regions in the background | Works at a cost: the last seconds of pastes before the loss never arrive, though their links went out |
| Answer only once a second region has both halves | Our pick |

We keep three regions. Our server writes the text to object storage twice, in its own region and one other. The third region gets it later, from object storage's own background copying.

The main database sends every record to the other two regions as one ordered log: a list of changes, in the order they happened. It waits until one region has the record, then confirms. Only then does Nadia get her link.

{{figure: second-region}}

Why three regions, not two? With three, a create still finds a second region while one is down.

And picking a new main region takes a vote. The two left after a loss are a majority, more than half, so they can decide alone. If a broken network link splits the regions instead, only the side with two can decide, so we never get two main regions.

Three regions also help reads. Each shield sends its misses to the nearest region, so most cross no ocean. A read copy there that lacks a brand-new record asks the main region, and text that hasn't arrived yet comes from another region.

When the main region goes down, reads carry on. Records never change, so another region's copy answers as well as the main one, and Nadia's crowd notices nothing.

New pastes wait for the switch, a **failover**: moving the main role to another region. Records arrive in log order, so the region furthest along the log has every confirmed record. It becomes the main one, and fetches any text it lacks from the third region. The switch takes minutes, and until it's done, a create gets "try again".

{{figure: region-timeline}}

The cost is a round trip to another region on every create, and a few minutes without new pastes when a region is lost. Those minutes count against the month for creates. The sweep now removes orphans in all three regions.

Nadia's paste is safe through the week. On Friday at 18:00, the week is up. Remember Owen.

## Step 8: Stop the copies at the deadline {#deadline}

Back to the problem from the start. Owen opens Nadia's paste at 17:55. His city has no copy, so our servers answer, and his city keeps the copy for {{copy_life}}, until 18:05.

At 18:01 Owen opens it again, and his city serves the copy. Our check of the end never runs.

{{figure: owen-deadline@ten-minutes}}

> Think first: Owen's 17:55 copy is kept until 18:05, and the paste ends at 18:00. What should the copy have known?

The copy should have known the paste's end, because a copy may never outlive its paste.

So when our server answers a miss, it sends an end for the copy as a clock time: {{copy_life}} from now, or the paste's end, whichever is sooner. That end sets the copy's **TTL**, its time to live: how long a cache may keep it. Owen's 17:55 copy ends at 18:00. His 18:01 open misses and reaches our servers, and our check answers "gone".

{{figure: owen-deadline@capped}}

Why a clock time, and not "keep it {{copy_life}}"? A shield that passes a copy on to a city could start that length again, and the copy would live twice as long. A length is safe only if every layer subtracts the copy's age as it passes it on. A clock time stays the same on the way, even if one layer forgets.

Owen's browser keeps a copy too. The shield and the city keep the clock time they got, and each city shortens it by its own random spread from step 6. A browser's clock can be minutes off, so the city tells it the seconds left instead. No layer may show a copy past its end, even while our servers are down.

| Option | Verdict |
|---|---|
| Ask every city to drop the copy at 18:00 | Works at a cost: a job must fire on time for every ending paste, and a late or lost request leaves the copy up |
| Don't copy pastes that end | Works at a cost: Nadia's week-long paste would lose its copies just when the crowd came |
| Send each copy a clock time it must not pass | Our pick |

One clock decides the end: the database's. It set Nadia's end time when the paste was made, and it compares on every read. Its machines, the main one and the read copies, keep their clocks in step to within milliseconds. Our server works out the copy's end from the record's end time and the database's own time, which comes back with the record.

The cost: in a paste's last {{copy_life}}, its copies live shorter, so more opens miss. And a city's clock can be a little off, so the end holds to within about a second.

Nobody can open the paste now, but its record and text still take space.

## Step 9: Clear away ended pastes {#cleanup}

Pastes that end make up the rest: {{ending_per_day}} reach their end, and nothing removes them. After a year with nothing removed, the table holds {{record_count}}, and finding the ended ones means looking through all of them.

> Think first: Hundreds of thousands of pastes end every day. How does a job find them without reading every record?

The table's main index finds a record by its link. A **secondary index** is a second sorted list of the same rows, by another column: here, the end time. The job can then ask for ended records without reading the rest.

```sql
CREATE INDEX pastes_by_end ON pastes (ends_at);

-- each round of the cleanup job, until nothing comes back
SELECT link, text_name FROM pastes
WHERE ends_at <= now()
ORDER BY ends_at
LIMIT 1000;
```

A cleanup job runs every few minutes. It takes ended records oldest first, in batches: a thousand at a time. For each paste, it deletes the text in every region, then the record. Then it takes the next batch, until none are left.

{{figure: ended-batches}}

The order matters again. If the job stops between the two deletes, the record is still there, and the next round finishes the job. Deleting the record first could leave text that the sweep, which only looks at new text, never finds.

A run that comes late finds more to do, and works through it oldest first. No hour is skipped.

| Option | Verdict |
|---|---|
| Scan every record each night | Works at a cost: it reads every record to find the few that ended |
| Object storage's own rule to delete by age | Works at a cost: it can remove text by age, but the records still need a job of ours, and "never" and "a day" need different rules |
| An index by end time, and a job that takes the oldest first | Our pick |

Nothing anyone sees depends on this job, since the read already refuses an ended paste. If the job stops for a day, storage grows a little, and readers still get "gone". Once a record is removed, they get "not found" instead.

The cost is one more index to keep up, and text that waits a little past its end. Pastes that never end still add {{yearly_growth}} a year. A rule to remove old ones would be a product choice, not a gap in the design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Nadia saving her paste.

{{figure: flow-create}}

1. Nadia's browser sends her text and her choice of one week.
2. Our server draws a random link, and writes the text under a private name to object storage, in its own region and one other.
3. It inserts the record if the link is free. The database sets the end time by its own clock.
4. A second region confirms the record.
5. Our server answers with the link.

The second is Owen opening it.

{{figure: flow-open}}

1. Owen's open reaches the server in his city.
2. A copy there answers at once, if it has one that hasn't reached its end.
3. On a miss, the first open for that paste asks the shield, and the others wait.
4. On a shield miss, our server in the nearest region checks the record against the database's clock, then fetches the text.
5. The answer goes back with an end for the copy: its longest life or the paste's end, whichever is sooner. No layer keeps the copy past that end.

Behind them, the sweep clears text no record names, and the cleanup job clears ended pastes. Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the write order, the copies near readers, the crowd, and the end. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: size, who reads, the ends, how fast and how safe |
| 8 | Steps 1 to 3: one table, random links, the record apart from the text |
| 7 | Step 4: the order of the writes, and the sweep |
| 15 | Steps 5 and 6: copies near readers, read copies, and the crowd |
| 10 | Steps 7 to 9: a lost region, the end, and the cleanup |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something. Here, that's the opens at peak, the yearly growth of text, and the crowd's misses in a tenth of a second.

Expect a push on one of these. Each is answered under Go deeper.

- Nadia's browser loses the answer and sends the create again. What happens?
- Nadia finds a password in her script. Can she take it down now?
- How do you stop a paste from running code in a reader's browser?
- Someone sends a thousand near-limit pastes a second. What stops them?
- What breaks first as the site grows?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one paste through its life, and each moment added one part to the final map.

1. A table and a read that checks the end, by the database's clock.
2. Random links, inserted only if free.
3. A small record in a database, the text in object storage.
4. Text, then record, then answer, and a sweep for orphans.
5. Copies near readers, and read copies sized for every peak open.
6. One fetch per paste per city and per shield, so a crowd's misses become a handful.
7. Both halves in a second region before the answer, and a failover that keeps reads going.
8. Copies that end at a clock time, never past the paste's end.
9. A job that clears ended pastes, oldest first, by an index on end time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A create sent twice {#create-twice}

Nadia's paste is saved, but the answer is lost on the way back. Her browser sends the create again, and makes a second paste with a second link.

So the browser makes up a random key when Nadia opens the form, and sends it with every try of that create. That's an **idempotency key**: a key that marks a resent request as the same one.

{{figure: create-twice}}

"Have we seen this key?" followed by an insert would be a check then an act, and two tries could both pass.

So the server first claims the key: it inserts it into a table of its own, unique on the key, in one step. The row keeps the key, a hash of the text and the link, for a week. Once records are split across machines by link, this table still finds a key in one lookup.

If the claim finds the key taken, the server answers with the link stored beside it. If the key comes with different text, the server refuses it. A key can only ever name one paste.

### Taking a paste down early {#delete-early}

Nadia spots a password in her script, and wants it gone now. There are no accounts, so how do we know it's her?

When she saved the paste, she got an owner token as well as the link. The token is a keyed hash of the link: a fingerprint worked out with a secret only our servers hold. So we can check it without storing it, and nobody can make one up.

{{figure: delete-early}}

With a good token, the record's end moves to now. An end only ever moves earlier, and two regions confirm the change, so a lost region can't bring the paste back. The read's check now refuses it, and the cleanup job removes its text in every region, even for a paste that was set never to end.

Then we **purge**: ask every city and shield to drop their copies now, rather than wait for each copy's end. We purge only once every read copy has the change, or a lagging one could refill a city. A purge that fails is sent again until every city confirms. A browser may still show its own copy for up to {{copy_life}}, and what someone has already read stays with them.

### Showing strangers' text safely {#safe-text}

A paste is a stranger's text, shown to other strangers, so it must never act as part of a page. The raw view is sent as plain text, with an instruction not to guess another type, so a browser shows it and never runs it.

The page that shows a paste with colours escapes every character that could start a tag: it writes each one as a harmless code that only looks the same. A tag is the markup, such as script, that tells a browser what to do.

Pastes are served from an address of their own, apart from the rest of the site, so even a mistake in escaping can't reach anything else of ours. A big paste shows only its first part on the page, with a link to the whole text.

### Limits on size and rate {#limits}

The cap of {{max_paste}} is counted as the text arrives, so a server stops reading at the limit. Each source, such as an address or a network, gets a rate of creates and a daily budget of bytes. Short bursts are fine; a long run of big pastes gets "slow down".

Opens of links that were never made are not cheap. Each guess is a new link, so it misses every cache, then a read copy, then the main database.

A "not found" kept near readers only helps when the same link is tried again. So we also limit the misses each source may cause. With {{link_bits}} per link, guessing finds nothing anyway.

### Storing the same text once {#same-text}

Many people paste the same error message or config. We could store such text once, under a hash of the text, and let two records name it.

That saves space, but deleting gets harder: when one paste ends, another may still name its text. So the text needs a count of the records naming it, kept right through crashes. Most pastes are unique, so this rarely pays.

### Custom names and private pastes {#private-pastes}

A name the author picks in place of the random link works the same way: insert it if free, refuse it if taken. It's easy to guess, and the author chose that.

A private paste is different. A link is no longer enough, so every open must check who's asking before showing the text. The shared copies near readers can't do that, so private pastes skip those copies or keep one per viewer, and far fewer opens are served nearby.

### What breaks first, and what to watch {#what-breaks}

{{figure: breaks-first}}

The record database fills first, slowly. Once one machine's disk is nearly full, split the records across machines by a hash of the link. Every lookup is by link, so each open still goes to one machine, and the cleanup job runs on each machine for its own records.

Watch the share of opens served near readers, and the bytes a second that reach us. If that share drops, copies end too soon, or a crowd is somewhere new. The sweep's and the cleanup's backlogs should stay near zero. And the wait on the second region sets how long Nadia waits for her link.
