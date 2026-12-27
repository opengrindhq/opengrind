## The question {#question}

People use this app to collect pictures: a lamp they like, a shelf to build, a room to copy. They save each one to a board, follow other people's boards, and scroll a feed of ideas. They can search by words, or by a photo.

{{figure: question}}

We'll follow one green lamp through all of it. Mia finds it on a shop's page and saves it to a public board called Reading corner. Leo follows that board.

Then Omar saves the same lamp. His board is secret and is called Leo's birthday. His note says "don't tell". So one picture now has a public save and a secret one behind it. When Leo searches for lamps, what may he see? Steps 10 and 11 answer that.

At every step, ask one thing. Does this belong to the picture, or to one person's save of it?

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many people, and how much do they save? | {{dau}} a day, saving {{saves_per_day}}. By now that's {{images}} behind {{pins}}. |
| How fresh must the feed be? | It's ideas, not news. A pin can take a few minutes to show up. |
| Is the feed only the boards a person follows? | Mostly. It also brings ideas like the ones they've saved. |
| Must a picture search find the very same picture? | No. Things that look alike, best first, within about a second. It may miss one now and then. |
| Who may see a secret board? | Its owner and the people they invite. Once we tell the owner it's secret, it's hidden. |
| If a board turns secret, what about other people's saves of its pictures? | They stay. Those are other people's pins. |

So we're building four things. People save pictures to boards, with a link back. They scroll a home feed whose first pictures show within a second. They search by words and by photo. And a secret board stays secret in all of it.

We're not building the model that ranks the feed, ads, comments, messages, video or shopping. The model that compares pictures comes already trained.

## The numbers that matter {#numbers}

Four sums decide this design.

| The sum | What it decides |
|---|---|
| A file for every pin is {{copies_storage}}. A file for every different picture is {{images_storage}}. | Store each picture once |
| A feed page of pictures as they were uploaded is {{page_originals}}. | Send small copies |
| Building feeds at open takes {{board_reads}}. Copying each save to followers takes {{follower_writes}}. | Counting alone won't choose |
| Comparing one photo with every picture keeps a machine busy for {{scan_time}}. | A picture search must skip most pictures |

{{all-numbers}}

## Step 1: Save a picture to a board {#save-pin}

It's 9:00. Mia wants the lamp on her board, with a way back to the shop.

> Think first: Mia saves a lamp from a shop's page. What do we have to keep, so her pin still works next year?

A **pin** is one person's save of a picture. It's a small row in a database: which picture, which board, a note, and the link to the page it came from. A board is a row too, with its name, its owner, and whether it's secret.

The simplest pin would keep only the link to the shop's picture. But the lamp sells out, and the shop takes the picture down. So we keep our own copy.

| Where the picture lives | Verdict |
|---|---|
| Only on the shop's site | Breaks: the shop removes it, and the board has a hole |
| Inside the database row | Works at a cost: big files that never change crowd out the small rows a database is good at |
| A file in a store made for big files, with a row that names it | Our pick |

**Object storage**, such as S3, is cheap storage for big files. Each file is kept whole under a name. One server, the pin service, fetches the picture from the shop, stores the file, and writes the pin.

{{figure: pin-rows@save-pin}}

To open a board, the pin service first checks that this person may see it. Then it reads the board's pins, newest first. When someone taps a pin, an image server sends our copy, and the pin's link leads back to the shop.

The cost is that Mia waits while we fetch from the shop. After a few seconds we give up. She's told the picture couldn't be read, and nothing is saved.

Then Omar saves the lamp too, and so do thousands of others.

## Step 2: Store each picture once {#one-picture}

If every pin gets its own file, we store the same lamp thousands of times. Across the app that's {{copies_storage}}, against {{images_storage}} with one file for each different picture.

> Think first: Thousands of people save the lamp Mia saved. What's new for each save, and what's the same?

{{figure: storage-bars}}

The picture is the same. The board, the note and the person are new. So split them. A picture gets its own row and one file, and each pin only points at it.

When Omar saves Mia's pin, we write one small row: the same picture, the same link to the shop, his own board, and his own note. Here are three pins that share one picture.

{{figure: pin-rows@one-picture}}

The lock marks a secret pin. It's on Omar's pin and not on the picture, because it's his board that is secret.

Some people save the lamp straight from the shop. To spot that it's the same file, we work out a **content hash**: a short fingerprint of the file's bytes. The same bytes always give the same hash.

We make that hash the picture's id. So the same file always leads to the same row. When two people save a new file at the same moment, one insert wins, and the other uses its row.

This split has a price. A picture's file may be deleted only when no pin points at it, secret pins included. So beside each picture's row, we keep a list of all its pins. Only the cleanup job reads that list.

And {{pins}} are more rows than one database holds. We split them by board over many databases, called **shards**, so a board's page still reads one shard. Go deeper has the details, and what we do about a resized lamp, whose hash is different.

Leo now opens Mia's board on his phone, and the files are as large as the shop made them.

## Step 3: Shrink pictures for the phone {#small-copies}

A feed page shows {{page_size}}. Sent as they were uploaded, that's {{page_originals}} for one screen of small squares.

> Think first: Leo's phone shows a grid of small pictures. What should we send it, and who makes that?

Send small copies: one size for the grid, and one for the full screen. The page drops to {{page_small}}.

{{figure: page-weight}}

If we shrink a picture each time someone asks, we repeat the same work for every view. A picture never changes, so shrink it once, when it's first saved.

Mia shouldn't wait for that. So the pin service saves her pin, puts a "new pin" event on a **queue**, and answers her. A queue, such as Kafka, is a line of messages waiting for someone to read them. A burst of saves makes the line longer, and nobody's app slower.

Image workers read from the queue. A worker is a server that does jobs in the background. It makes the small copies and stores them beside the original. If they already exist, it does nothing, so an event that comes twice does no harm.

For a few seconds, a new picture has no small copy. Mia's app shows the picture it already has, and other people see a plain colored box. If the event were lost, the box would stay. Go deeper shows how we make sure it gets through.

Every view still comes to our own image server, wherever the viewer is.

## Step 4: Serve a picture that goes viral {#viral}

The lamp goes viral. It gets {{viral_views}}, from all over the world.

> Think first: {{viral_views}} hit one picture, from all over the world. Where should those requests go?

That's {{viral_traffic}} of one small file, and one image server sends {{server_traffic}}. A few more servers would carry the bytes. But they would all sit in one place. Someone on the other side of the world still waits {{trip_ms}} for every trip there and back. And we'd have to guess how big the next viral picture gets.

So keep copies near the viewers. A **CDN** is a network of servers in many cities that hold files close to people. A trip to one in your own city takes about {{near_ms}}.

{{figure: viral-copies}}

A phone asks the nearest CDN server. Only the first request there goes on to our storage. If a thousand phones ask at once for a picture that server doesn't hold yet, it fetches the file once, and they share the answer.

A picture's file never changes, so a copy can stay for months and never be out of date.

The cost is that we pay for each byte the CDN sends. And when we want a picture gone, such as a stolen photo, its copies must be cleared from every city.

The CDN now does all the work of our image server, so we remove it. The lamp now loads fast for anyone who opens Mia's board. But Leo doesn't open boards one by one. He opens his home feed.

## Step 5: Build Leo's feed when he opens it {#home-feed}

Leo follows three boards: Reading corner, Small flats and Green rooms. He wants one feed of their newest pins, not three boards to visit.

> Think first: Leo follows three boards, and many people follow {{boards_followed}}. Do we gather the pins when someone opens the app, or copy each pin to every follower when it's saved?

Asking the pin database won't do. Pins are split by board, so one open would ask many shards, and wait for the slowest.

Instead, keep one short list per board, with its newest pins and their picture ids. The lists live in a **cache**, a fast store that keeps answers ready in memory. When Mia saves the lamp, a pin worker reads the "new pin" event and loads her board's list again. If a list isn't in the cache, the first open that needs it loads it from the board's shard.

Two saves to one board may go to two workers, and the slower one could write an older list last. So each board has a **change number**, which goes up by one with every save or delete. A list is stored with its number, and the cache refuses one that's lower than the number it holds.

The boards Leo follows are a short list too, stored by person. When he opens the app, the feed service reads that list, then reads those boards' lists in one batch, and merges them.

{{figure: feed-merge@lists}}

The lamp is on two of his boards. The feed keeps each picture once, so six pins come in and five pictures go out.

{{figure: feed-merge@merged}}

Building the feed at open is called **fan-out on read**. The other way is to copy each new pin into a list for every follower, when it's saved. Here the two cost about the same: {{board_reads}} at peak against {{follower_writes}}.

{{figure: feed-work}}

So other things decide.

| | Copy at save | Build at open |
|---|---|---|
| A board with millions of followers gets a pin | Millions of writes | One list changes |
| Leo unfollows a board | Its pins must be taken out of his list | Its pins are gone at the next open |
| Lists to keep in memory | One per person | One per board |

We build it at open. If people opened the app far more often, the reads would grow and the writes wouldn't, so copying at save would win.

The cost is a wide read. For many people, an open reads the lists of {{boards_followed}}, spread over many cache machines. So we wait {{list_wait}} at most, then build the page from the lists that came. Nobody notices one missing board.

Does it all fit in a second? We set aside {{server_ms}} for the rest of our own work, {{trip_ms}} for the trip to a far-away phone, and {{first_pics_ms}} for the first pictures from the CDN. With the lists, that's {{feed_total}}, and each part is what a slow open takes, not an average one.

A week later, Leo remembers the green lamp. It's far down his feed by now.

## Step 6: Find the lamp by its words {#word-search}

Leo types "green lamp". Looking for those words in every note would mean reading {{pins}}.

> Think first: Thousands of people pinned the lamp, each with their own note. When Leo searches "green lamp", what should one result be?

Turn it around. For each word, keep a list of the pictures it describes. That's an **inverted index**. "Green" gives one list and "lamp" gives another. The pictures on both lists are the answer.

{{figure: word-lists}}

Each picture is listed once, not once per pin. Otherwise the first page would be the same lamp, over and over.

The words come from the picture's pins: their titles, notes and board names. The pin workers already read every "new pin" event. Now they also keep a search table, with each picture's pins and their words. From it they build the picture's entry in the word index.

A word that many people used counts for more. We keep only the most common words, so even a viral picture's entry stays small.

For each result, the search service shows one of the picture's pins, with its board and its link to the shop.

The cost is a second copy of the words, and a short delay: a new pin can be found some seconds after it's saved.

This works when people wrote good words. The next day, Leo sees the same lamp in a cafe. He doesn't know what it's called.

## Step 7: Turn a picture into numbers {#looks-alike}

Leo takes a photo of the lamp in the cafe. The light is different, and so is the angle. Not one byte matches our picture, so the hash from step 2 finds nothing.

> Think first: Leo's photo and our picture show the same lamp, and share no bytes. How can a computer tell they're alike?

> Know first: a trained model is a program that has learned from many examples. This one has seen many pictures, and learned which ones people find alike.

Give the model a picture, and it gives back an **embedding**: a list of numbers that acts as a position. Pictures that look alike get positions that are close together.

Start with a toy version, where an embedding is only two numbers. Two numbers are a place on a sheet of paper. Here are seven pictures on that sheet.

{{figure: looks-sheet@places}}

The lamp is at 5, 8. The boots are far away, at 9, 1. Now give Leo's photo to the same model. It lands at 4, 8.

{{figure: looks-sheet@photo}}

The lamp is 1 away. The vase and the bottle are a little over 2 away, and the boots nearly 9. So the lamp comes first.

A real embedding has {{dims}}. Distance is measured the same way. But no single number says "green" or "round".

So an embedding worker reads the "new pin" events too. It gives each new picture its numbers once, and stores them in a **visual index**, the store we search by looks. When Leo searches, his photo goes through the model, and we return the pictures closest to it. We don't keep the photo.

The cost is that the model decides what "alike" means, and it will sometimes be wrong. And a new model means working out every picture's numbers again.

For now, the visual index is just a long list, and we compared Leo's photo with every picture in it.

## Step 8: Compare with only the closest groups {#neighborhoods}

The numbers of {{images}} fill {{embedding_bytes}}. One machine needs {{scan_time}} just to read them all, for one search.

> Think first: Comparing one photo with every picture takes {{scan_time}}. Which pictures could we skip without looking at them?

Many machines could share the work, and then each search would be quick. But at peak there are {{photo_searches}}, and together they'd keep {{scan_machines}} busy. Most of that is waste: the boots were never going to match a lamp.

So sort the pictures ahead of time into neighborhoods. Each one has a center, and a picture joins the one whose center is closest. To search, compare the photo with the centers first. Then compare it only with the pictures in the closest ones.

On our sheet there are three. Leo's photo is closest to the center of the vase and the bottle. Say we check only that one.

{{figure: looks-sheet@closest-one}}

We'd return the vase or the bottle. The lamp was closer than both, but it sits just across the border, in the next neighborhood. We never looked at it.

So check the closest few, not just the closest one. With two, we compare five pictures out of seven, and find the lamp.

{{figure: looks-sheet@closest-two}}

The real index has {{neighborhoods}}. The search service compares the photo with all their centers, once, and picks the closest {{checked}}. Even at peak, that part is only {{center_machines}} of work.

Then we compare the photo with the pictures in those neighborhoods: {{compared}}, out of {{images}}. That keeps {{index_machines}} busy at peak, before any spare ones.

{{figure: scan-bars}}

This is **approximate nearest neighbor search**: almost always the closest pictures, for far less work.

Is {{checked}} enough? Measure it. Run a sample of real searches both ways, the full scan and the short one. Count how many of the truly closest pictures the short one finds. If it's too few, check more neighborhoods, and pay for more machines.

The index is split over machines, and each machine holds a share of every neighborhood. The search service tells them all which neighborhoods to look in. They search at once, and the search service keeps the best of their answers. So a viral lamp, or a popular neighborhood, never lands on one machine.

Now we can find what looks like any picture. That's useful for more than search.

## Step 9: Add ideas from boards Leo doesn't follow {#more-ideas}

Leo has already seen everything new on his three boards. The feed should also bring ideas like the ones he's saved.

> Think first: Leo saved a lamp and some hiking boots. How do we find him new pictures he'd like?

His saves show his taste. So a pin worker adds each save to a short list of that person's recent saves. The visual index can find what looks like them.

One way is to average his saves into one point, and search there. {{fig:taste}} shows why that fails. The middle of a lamp and hiking boots returns a chair first, and Leo saved no chair.

{{figure: taste@average}}

So take a few of his recent saves, and look near each one. Near the lamp are the vase and the bottle. Near the boots is the rucksack.

{{figure: taste@each}}

When should we look? Searching at every feed open would add {{idea_lookups}}, on top of people's own {{photo_searches}}. That's {{idea_machines}} busy at peak.

But what looks like the lamp is the same for everyone who saved it. So work it out once for each picture, in the background, and store the closest pictures as its **related list**. A feed open then reads a few stored lists, and searches for nothing.

Finding pictures he may like is called **candidate generation**. Putting them in order is a separate job. Ours is a simple rule: his boards' pins by time, and one idea after every four of them, so his own boards still lead. When his boards run out, the rest of the page is ideas. A ranking model would replace that rule.

Someone new has no saves, so they pick a few topics, and start from the popular pictures in those.

The cost is age: pictures newer than a list are missing from it. When a list is used and is more than a month old, we make it again.

The lamp now reaches people in four ways. And Omar's secret pin sits behind the same picture.

## Step 10: Keep secret pins out of the indexes {#public-only}

Omar's note says "Leo's birthday, don't tell". Right now, those words go into the lamp's search entry. Leo could search "birthday", find a lamp, and even be shown Omar's pin.

> Think first: The lamp has public pins and Omar's secret one. What should the lamp's search entry be made from?

Only from what anyone may see. Before a worker uses a new pin, it reads the board's row. If the board is secret, the pin adds no words, doesn't count as a save, and never goes in the search table.

{{figure: one-lamp@public-only}}

We could index everything, and only mark the secret pins. But Omar's words would still help the lamp match. A search for "birthday" gives him away, even if his pin is never shown.

So a picture enters word search, picture search and the related lists with its first public pin. It leaves with its last one. A photo that Omar uploads only to his secret board is stored, but it's in no index at all.

{{figure: first-public-pin}}

The same rule covers Omar's recent saves. A secret save stays off that list, so his own feed doesn't fill with gift ideas while Leo looks over his shoulder.

One thing still gets secret pins: the board's own list in the cache. The people Omar invited follow that board, and they should see it in their feeds.

The cost is that Omar can't find his secret pins with the main search. So we search those apart, reading just the few secret boards he's part of.

This checks the board when a pin is saved. A board can change later.

## Step 11: Check every pin just before showing it {#last-check}

At 18:00, Mia makes Reading corner secret. Copies of its pins sit in cached lists, in the search table, in word entries and in related lists. Cleaning them all takes minutes. Leo opens his feed at 18:01.

> Think first: Mia makes her board secret at 18:00. Copies of its pins sit in lists and indexes everywhere. What makes them safe at 18:01?

{{figure: turn-secret@indexes-only}}

| Option | Verdict |
|---|---|
| Clean every index, then tell Mia it's secret | Works at a cost: she waits minutes, and one lost event leaves a pin on show |
| Let Leo's app hide it | Breaks: the pin has already reached his phone |
| Check each pin as the page leaves | Our pick |

Treat every list and index as a hint, never as permission. Before any page leaves, one last step asks about each pin on it. Is it still there? May this person see its board now? This is a **read-time filter**, and every page goes through it: feeds, both searches and boards.

{{figure: turn-secret@checked}}

For the lamp, the check finds that Mia's board is secret. So it tries another public pin of the same picture, and the one on Small flats will do. If none were left, a spare result would take the lamp's place: we always fetch a few more than a page needs.

{{figure: one-lamp@last-check}}

The check has to know about Mia's change at once. It reads pin and board rows from the cache, and never from a server's own memory. Mia's change goes to the database, then to the cache. Until both have it, her app says it's still working. Once she's told it's secret, it is.

Two servers can still race. One loads the old board row just before the change, and writes it to the cache just after. So each row carries a version number, and an older version can't replace a newer one. A row that's missing from the cache is always loaded from the main copy of the database, never from one that may be behind.

Cleanup runs behind all this, at its own pace. Mia's change sends an event too. A pin worker takes her pins out of the search table and the word entries, and leaves the board's new version there. A picture with no public pin left is taken out of both indexes. A slower worker that read "public" earlier may still try to write, but its version is older, so it's refused.

For those few minutes, Mia's words can still help the lamp match a search. We accept that. Her words were public until 18:00, and the pin shown is someone else's. Omar's words were never public, which is why they must never go in.

The cost is one batch of lookups on every page, out of the {{server_ms}} we set aside for our own work. If the cache can't answer, we ask the database. If that fails too, the pin isn't shown. And a page Leo already has open keeps the lamp until he reloads it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, a save of a picture we don't have yet.

{{figure: flow-save}}

Mia waits for the first four lines only.

Second, a feed.

{{figure: flow-feed}}

Nothing here searches. Every list was ready before Leo opened the app.

Third, a search with a photo. A search by words uses the word index in place of the model and the visual index.

{{figure: flow-photo}}

Here's what is kept, and how it's split. The rows are the truth, and the word index can be built again from them. Working out every picture's numbers again would take {{backfill_days}}, so those are kept as files too.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the feed, picture search and secret boards. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how fresh, what "similar" means, who sees a secret board |
| 9 | Steps 1 to 4: the pin and the picture, one file, small copies, the CDN |
| 8 | Step 5: the feed, both ways, and why you picked one |
| 14 | Steps 6 to 9: words, looks, neighborhoods, related lists |
| 9 | Steps 10 and 11: what enters an index, and the check at the end |

Say early that a pin and a picture are two different things: most later answers follow from it. And work out both ways to build the feed before you pick one.

Expect a push on one of these. Each is answered under Go deeper.

- A server crashes after saving a pin. Does search ever find it?
- The same lamp shows twice in the feed, once cropped. What do you do?
- You train a better picture model. How do you switch?
- Can Omar's secret leak without his pin ever being shown?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one lamp, and asked at each step what belongs to the picture and what belongs to the pin.

- **The picture:** one file under its hash, its small copies near people, its numbers, its one search entry, its related list.
- **The pin:** its board, its note, its link, and who may see it.
- **What a person sees** is put together from both at the last moment, and checked before it leaves.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Splitting the pins over many databases {#splitting-pins}

Pins are split by board, because the busiest read is one board's newest pins. Pictures are split by their hash, so a fetched file leads straight to the shard that may already hold it.

A pin's id carries its shard's number. So any server can find the right shard from the id alone.

{{figure: pin-id}}

Each database holds many small shards. To add a database, copy some of them to it, let the copies catch up, then switch over. No id changes.

**Two shards per save.** A save touches the picture's shard and the board's, and a crash can land in between. So a save adds the pin to the picture's list first, then writes the pin. A delete goes the other way round. The list may then name a pin that isn't there, which only keeps a file too long. It never misses one that is.

**Cleanup against a new save.** Someone may save a picture again just as its list is found empty. The row and its list share a shard, so "if the list is empty, mark the row deleted" is one step there. A save that finds the row marked stores the file again.

**A lost machine.** Each shard has a copy that follows it a moment behind. If the main one dies, the copy takes over, and may lack the last few saves. A change to secret can't be risked like that, so we wait for the copy to have it before we tell Mia.

A lost cache machine takes its board lists with it, and the pin and board rows the access check reads. Loading them all again at once would swamp the shards, so we limit the rate. Until they're back, feeds skip those boards, and the check hides any pin it can't look up. Pages come up a little short, but nothing secret shows.

**One very hot row.** At its most viral, the lamp means {{viral_views}} of one pin's row and one board's row. One cache machine takes about {{cache_rate}}, so each row fits. A hotter one goes on several cache machines, and all of them must change before we tell an owner the board is secret.

### An event lost, repeated or late {#events}

Say the pin service saves a pin, then crashes before the event reaches the queue. The pin would exist, and no search would ever find it.

So the pin service writes the event into the pin's own shard, in the same transaction as the pin. That table is called an **outbox**. A small relay reads it, puts each event on the queue, and marks it sent.

{{figure: outbox}}

The relay may crash after sending and before marking, and send an event twice. That's harmless. A pin worker doesn't add to an entry. It rebuilds the entry from the search table, so doing it twice gives the same answer. Save counts come from that table too. All events for one picture go to the same worker, which rebuilds a viral picture's entry at most once every few seconds.

Every change takes this road: a new pin, a deleted pin, and a board turned secret or public, which becomes one event for each of its pins. When a picture's last public pin goes, the picture leaves both indexes, and its related list is deleted.

**Late events.** A worker reads the board's row now, not what the event said. If the board turned secret while the event waited, the pin stays out. If the board turns secret between that read and the worker's write, the write carries the version it read. The cleanup has already left a newer one, so the write is refused.

**A stuck worker.** After a minute with no answer, the queue gives a worker's events to another. The first one may still wake up and write.

So each picture has a change number in the search table, which goes up with every change to its pins. A worker reads that number first. Its change goes in only if the number hasn't moved, and the word index refuses an entry with a lower number than it holds.

A board's change number works the same way. It goes up in the same transaction as the pin, and a worker reads it together with the list, from the main copy of the database.

An event that fails several times is put aside, and someone is told.

### The same picture, resized or cropped {#near-copies}

Someone crops the lamp and uploads it. The bytes differ, so the hash differs, and we store a new picture. Leo's feed may now show both.

{{figure: near-copies}}

Their embeddings are almost the same, though. When a new picture gets its numbers, we look at its closest match. If it's nearer than a strict limit, we give both the same group. A page shows one picture from each group.

We never merge their rows. Two different white mugs can look the same to the model. Hiding one on a page costs a missing mug. Merging them would put the wrong picture on someone's pin, with no way back.

### Scrolling without repeats {#scrolling}

Leo scrolls for ten minutes, and his boards change while he does. If page two were worked out afresh, new pins at the top would push old ones down, and he'd see them twice.

So the first open picks a few hundred pins, puts them in order, and keeps that list in the cache for half an hour. Each page is the next slice of it, and it still goes through the access check.

We also keep a list of the pictures he saw lately, a thousand at most, by person. A new session leaves those out, and that's how we know when he's seen everything new on his boards.

### Sizing the two search indexes {#index-size}

**The visual index.** At peak it needs {{index_machines}} of work. A machine that's always busy makes searches wait in line. So we keep each one at most {{busy_share}} busy, which takes {{index_fleet}}.

Pictures go to machines at random, not by neighborhood. If one machine held all the lamps, a fashion for lamps would swamp it.

If a machine is late or down, we answer without it, and miss under one picture in a hundred. The embedding workers keep a copy of every picture's numbers as files in the picture store. Another machine loads the lost share from there.

A photo search on a slow connection comes to {{search_total}}, if the index answers in {{s_index}}.

{{figure: search-budget}}

Full numbers take {{embedding_bytes}} of memory. **Product quantization** squeezes each picture's numbers into a short code of {{code_bytes}}, which still gives a rough distance. All the codes take {{code_total}}. We compare codes first, then read the full numbers of the best few hundred from fast disks, and put those in order exactly.

**The picture model.** We run spare machines for it, so losing one changes nothing. If they're all down or full, a photo search can't work. After half a second Leo's app says so, and offers a search by words. New pictures wait in the queue.

**The word index.** It's split by picture too. Each machine holds a share of the pictures, with all of their words. A search asks every machine for its best matches, and merges them. Split by word, everyone's "lamp" would land on one machine.

Each share is kept on two machines, so when one dies, its searches go to the other. A new second copy is built from the search table.

Results are ordered by a score: how well the words match, how many people used them, how often the picture is saved, and how new it is.

### Changing the picture model {#new-model}

A better model's numbers mean something different. The distance between an old embedding and a new one means nothing, so we can't change pictures over one at a time.

{{figure: two-indexes}}

So we build a second index beside the first. New pictures go to both. In the background, the new model works through every old picture, from the small copies. At {{backfill_rate}}, that takes {{backfill_days}}.

Then a few in a hundred real searches go to the new index, and we compare what people save from each. If it's better, the rest follow, and the old index stays for a week in case we need it. Related lists are made again as they're used.

Some neighborhoods also grow far bigger than others, so we pick new centers every few months in the same way.

### Other ways a secret gets out {#leaks}

A secret can still leak in smaller ways.

- **The picture's own web address.** Anyone who has it can open the file. So the address is a long random name, never the hash. A picture with no public pin gets a link that stops working after an hour.
- **A count that moves.** If "saved by 41 people" becomes 42 when Omar saves, Leo learns something. Secret saves aren't counted.
- **A message.** "Omar saved your pin" must never go to Mia for a secret save.
- **An upload that's too quick.** If we skip an upload because we already have the file, Omar learns that someone else has it. So the app always sends the file, and we drop our second copy quietly.

And in case an update to the cache is ever missed, each board row lives there for a minute at most.

### Fetching safely, and taking a picture down {#safe-pictures}

Mia gives us a web address, and our server fetches it. The address could point inside our own network, at a machine only our servers can reach. So fetches run on machines kept apart, and they refuse private addresses, after each redirect too. A fetch stops after a few seconds, or past a size limit.

A check for banned pictures runs before a picture's first public pin enters any index.

Now say the lamp's photo was stolen, and its owner complains. The picture is stored once, so one block on its row hides every pin of it. The access check reads that block too. Then we clear the CDN's copies in every city, and delete the file.

We keep the hash, so the same file is refused next time. A cropped copy has a different hash. So we also compare new pictures with the numbers of the blocked ones, and a person looks at the close matches.
