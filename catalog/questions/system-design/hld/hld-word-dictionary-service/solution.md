## The question {#question}

An education app and a writing tool share one dictionary. A reader taps a word, and its meaning, spelling and pronunciation appear almost at once. The dictionary changes only a few times a year. Design the service behind it.

{{figure: question}}

We'll follow one reader, Maya. She's in Mumbai, writing a story in the writing tool. She types "recieve", which is in no dictionary, and hopes to be told "receive".

Here's one problem to keep in mind. The dictionary knows {{spellings}}. {{fig:edits}} shows her typo above just three of them.

How do we find the right one without comparing "recieve" with every spelling there is? Step 7 answers it.

{{figure: edits@words}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a lookup return? | The word's spelling, its meanings, and its pronunciation, as text and as a link to a recording. |
| How big is the dictionary? | {{entries}}, about {{entry_bytes}} each. |
| Who calls us, and how often? | Two apps, with readers all over the world. At peak, {{peak_lookups}}. |
| How fast is "almost at once"? | A common word within {{instant}}, wherever the reader is. A rare word may take a little longer. |
| Are some words asked for far more than others? | Yes. A few thousand common words make up most of the lookups. |
| How many lookups find nothing? | About {{typo_share}}, nearly all of them typos. |
| How often does the dictionary change? | A few times a year, as a whole new edition: a full new copy of the dictionary. Editors prepare it in their own database. |
| May two readers see different editions for a while? | Yes, while an edition is going out. But one reply must never mix two. |

So we're building three things:

- return the entry for a word, in any of its forms;
- suggest a few likely words for a misspelling;
- load a new edition with no stop in service, and go back quickly if it's bad.

It must also carry the peak with one building down, and keep known words fast when typos pile up.

We're not building search inside the definitions, suggestions while someone types, or the editors' own tools. Other languages come back under Go deeper.

## The numbers that matter {#numbers}

Three numbers decide most of this design.

- **{{peak_lookups}}** at peak. It decides whether one database can answer, and how many servers we run.
- **{{entries_bytes}}** for every entry together. It decides whether each server can hold the whole dictionary in memory.
- **{{instant}}** for a common word. It decides whether a reader far away can wait for a trip to our servers.

{{all-numbers}}

## Step 1: Look up one word {#look-up}

Maya taps a word. The app needs its spelling, its meanings and its pronunciation. Start with the simplest design that returns them.

> Think first: What's the least we need to return a word's meaning, spelling and pronunciation?

One server, and one database with a table of entries. Each row is one word, with everything the app shows stored together.

{{figure: entry-card}}

The app asks the server for a word, and the server reads its row.

```sql
-- GET /words/child
SELECT word, meanings, pronunciation, recording
FROM entries
WHERE word = 'child';
```

The table has an **index** on the word: a sorted list that lets the database go straight to the row. Without one, it would read the whole table for each lookup.

Meanings and pronunciation could sit in tables of their own. But the app always shows them together, so each lookup would read several tables to build one card. One row is one read.

The recording is different. It's a sound file, kept in cheap storage for files, and the row holds only a link to it. The app fetches it when the reader presses play. So a slow sound never holds up a meaning.

If there's no such row, the server says "not found". And that's what Maya hears next. She taps "Children", and no row has that name. The entry is called "child".

## Step 2: Find the entry behind a form {#word-forms}

Maya tapped "Children", at the start of a sentence. The entry is "child", so she gets "not found" for a word we have.

> Think first: Maya taps "Children" and the entry is called "child". What do we store so that she finds it?

Two things are in the way: the capital letter, and the form of the word.

The capital is the easy one. Before anything else, put the word into one standard shape: small letters, one kind of apostrophe. That's **normalization**. The same rule runs when we store a spelling and when someone asks for one, so both sides always match.

For the form, keep a second table: a list of spellings. Each line is a spelling and an entry it leads to. "children" leads to child, as {{fig:spelling-list}} shows.

{{figure: spelling-list}}

Look at "left". It leads to two entries: left, the side, and leave, the verb. "polish" leads to two as well. So a reply is a list of entries, not one. The entry of that exact name comes first, and the reader picks.

Could we skip the list, and cut common endings off a word until it matches? No common ending turns "left" into leave, or "went" into go. And cutting the s from "news" gives new, which is a different word.

The cost is the list itself. Each entry has about three forms, so that's {{spellings}} to keep. The editors must supply the odd forms, since no rule finds them.

Now Maya gets the right entries. But every lookup still goes to one database.

## Step 3: Keep the whole dictionary in memory {#in-memory}

One database answers about {{db_reads}}. At peak we get {{peak_lookups}}, five times as many.

> Think first: One database can't answer {{peak_lookups}}. Before adding machines, what would you check about the dictionary?

Check its size. {{entries}} at {{entry_bytes}} each is {{entries_bytes}}. A server has {{server_memory}} of memory. {{fig:memory-use}} draws the two to scale.

{{figure: memory-use@in-memory}}

The whole dictionary fits in one server's memory, with room to spare. And it changes a few times a year, so a copy stays right for months. Those two facts open a third choice.

{{figure: read-choices}}

| Option | Verdict |
|---|---|
| Five or more copies of the database | Works at a cost: every lookup still waits for another machine, and there are more databases to run |
| A cache in front of the database: a fast store that keeps common words ready | Works at a cost: a rare word still waits for the database, and so does every word when the cache is empty |
| The whole dictionary in the server's memory | Our pick: a rare word is as quick as a common one |

A cache is the usual advice, and it would work. But there's no need to guess which words to keep when we can keep them all.

Here's how the words get there. When an edition is finished, a build job reads the editors' database once. It writes one file with every entry in alphabetical order, and the spelling list. Each spelling points at its entry's place in the file.

The file goes to object storage, such as S3: cheap storage for big files. A server reads the file into memory when it starts. The spelling list becomes a **hash map**, a table in memory that finds a value by its name in one jump.

So a lookup never leaves the server. The database goes back to being the editors' own, and no reader's lookup touches it.

The cost is that every server now holds its own copy, so a change must reach every server. A server also has to read the file before it can answer. And one server still can't take the peak. If it stops, there's no dictionary at all.

## Step 4: Run several identical servers {#copies}

One server answers {{server_lookups}} with room to spare. The peak, {{peak_lookups}}, is more than three times that. And servers stop, for faults and for updates.

> Think first: How many servers do we run, and which words does each one hold?

Every server holds every word, so any server can answer any lookup. Put a **load balancer** in front: a machine that hands each lookup to a server that's up. It checks each server every few seconds, and stops using one that doesn't answer. A server that's still reading its file says it isn't ready, so it gets nothing yet.

An app whose lookup fails tries once more, and lands on another server. Once, not again and again: a crowd of repeats could sink the servers that are left.

We could split the words instead, A to H here and I to P there. Each server would need less memory. But we have the memory, and losing the A to H server would lose those words.

Now, how many? Four would just carry the peak. We run {{servers}}, two in each of three zones. A zone is a building with its own power.

{{figure: zones@zone-lost}}

In {{fig:zones}}, Zone B has no power. The four servers left can answer {{zone_lost_lookups}}, still above the peak. The load balancer isn't one machine either. It's a service that runs in all three zones.

That {{server_lookups}} uses six of a server's eight cores, the parts of a processor that do the work. We leave two free for now. Step 8 finds a job for them.

The cost is six copies of the dictionary, and servers that are mostly idle on an ordinary day. All six are in one place, too: Virginia. Maya is in Mumbai.

## Step 5: Answer common words near the reader {#near-readers}

A trip from Mumbai to Virginia and back takes {{far_trip}}. Our servers add at most {{server_time}} of their own, 99 times in 100. So Maya waits {{far_wait}}, and we promised {{instant}}.

> Think first: Our servers answer in {{server_time}}, yet Maya in Mumbai waits {{far_wait}}. What's taking the time, and what do we do?

{{figure: far-trip@from-mumbai}}

{{fig:far-trip}} shows where the time goes. Nearly all of it is distance. Faster servers wouldn't help, and neither would a cache beside them, since both are just as far from Mumbai. The reply has to start closer to Maya.

Two facts help. A few thousand words make up most lookups. And a word's reply is the same for everyone.

So put a **CDN** in front: servers in many cities that keep copies of replies. The first reader in Mumbai to ask for "children" waits for Virginia. The CDN keeps the reply, and the next reader gets it from Mumbai, {{near_trip}} away.

The app puts a word in small letters, by English rules, before it asks. So "Children" and "children" share one copy. A common typo's "not found" is kept the same way.

A copy is kept for {{cdn_keep}}. That's long enough to be useful, and step 11 deals with copies that turn old.

| Option | Verdict |
|---|---|
| Faster servers in Virginia | Breaks: the wait is the distance, not the lookup |
| Our six servers again in every region | Works at a cost: rare words get faster too, but every region is a fleet to run, with each edition to load |
| A CDN in front of one region | Our pick: common words are near everyone, and there's no new fleet to run |

A rare word still crosses the ocean, and takes about {{far_wait}}. That was agreed. We also keep all {{servers}}. The CDN can lose its copies, and then the whole peak comes to us.

Known words are done. Now Maya types "recieve", and all we can say is "not found".

## Step 6: Say which words are close {#closest-words}

"recieve" is in no list, so Maya gets "not found" and no help. She needs the word she meant.

> Think first: Maya types "recieve". How would you decide which words she may have meant, and in what order?

First, say what close means. The **edit distance** between two words is the number of small changes that turn one into the other. A change adds a letter, drops one, changes one, or swaps two neighbours.

{{figure: edits@marked}}

In {{fig:edits}}, "receive" is one edit away: swap two letters. "relieve" is also one: change c to l. "reprieve" is two.

The simplest search compares the typo with every spelling, and keeps those within two edits. Nearer words come first. Receive and relieve are equally near, so the more common word goes first. The build job puts a count of past lookups beside each word in the file, and people look up receive far more often.

So of our three words, the list is receive, relieve, reprieve. We return the best five. Forms of one entry, such as "receives" and "received", show once.

The reply still says "not found", with the list marked as suggestions. We never swap in the closest word and return its entry. Receive and relieve tie here. Sometimes Maya would read the wrong entry and not know it.

The cost is the search. Every typo is compared with all {{spellings}}. Is that affordable at our size?

## Step 7: Find close words without comparing them all {#shared-pieces}

It isn't. Comparing one typo with every spelling keeps a core busy for {{scan_ms}}. At peak, typos arrive at {{typo_rate}}.

> Know first: A core does one thing at a time. A job that takes a tenth of a second, arriving 100 times a second, keeps ten cores busy.

> Think first: Comparing each typo with every spelling needs {{scan_cores}}, and we have {{all_cores}}. How could we compare it with only a few?

{{figure: typo-cores@gap}}

{{fig:typo-cores}} shows the gap: {{scan_cores}} needed, and {{all_cores}} in all our servers together. Comparing only words with the same first letter would be cheap enough. But then "nowledge", with its k missing, never meets knowledge.

Here's the idea that closes it. Take one letter out of "recieve", in every way there is. Each result is a **piece**. Do the same to "receive" and "relieve".

{{figure: pieces@shared}}

"recieve" and "receive" meet twice in {{fig:pieces}}, at receve and at recive. "recieve" and "relieve" meet at reieve. Words one edit apart always meet like this, once each has lost at most one letter.

Words two edits apart meet once each has lost at most two. Take p and r out of "reprieve", and you get reieve again.

So do half of the work ahead of time. The build job takes each spelling, removes up to two letters in every way, and stores each piece with the words it came from. Such a piece is a **deletion key**.

When a typo arrives, the server cuts it the same way and looks up each piece in a hash map. {{fig:candidates}} follows one typo through, with four of the words it finds.

{{figure: candidates}}

1. The server takes up to two letters out of "recieve", which gives a few dozen pieces.
2. It looks up each piece, and collects the words stored there.
3. It works out the edit distance for those words only. Grieve shares a piece, but it's three edits away, so it's out.
4. It sorts what's left: nearest first, then most common.

Nobody compared "recieve" with "zebra". We tried this on a list of 275,000 English words. "recieve" met just 90 of them, and a typical typo meets fewer.

| Option | Verdict |
|---|---|
| More servers | Works at a cost: another {{scan_servers}}, busy only with typos, and each typo is still slow |
| Spellings in a tree of letters, following only branches within two edits | Works at a cost: far less memory, and enough for an ordinary day. But a typical typo took over ten times as long when we tried both |
| Every spelling stored with letters missing | Our pick: a typo becomes a few dozen quick lookups, paid for with memory we have |

Even the slowest typo we tried on that list took under half a millisecond. Our list is longer, so plan for {{suggest_ms}} of a core each. Then all the typos at peak need {{suggest_cores}}, not {{scan_cores}}.

The cost is memory. A spelling has about {{keys_per_spelling}}. We store each as a short hash, a number made from its letters, with the number of the spelling it came from: {{key_bytes}}. An edition never changes, so they can be packed with almost no empty room. That adds {{typo_key_bytes}} to the file and to each server, so an edition is now {{edition_bytes}}.

{{figure: memory-use@shared-pieces}}

It also misses some words. Words more than two edits away aren't found. And words of four letters or fewer lose only one letter. With two gone, so little is left that nearly every short word would match. So some short words two edits away are missed too.

A typo still costs more than a known word, and both run on the same servers.

## Step 8: Keep typos from slowing known words {#known-first}

The writing tool ships a bug. It loses the spaces between words, and looks up "childrenran". Nearly every one of these is new, so the CDN has no copy. Now {{flood_typos}} reach our servers and match nothing.

> Think first: One app's bug sends us {{flood_typos}} that match nothing. What should a reader looking up "children" notice?

Nothing at all. But look at the work.

Suggestions for all of these take {{flood_cores}}. Just looking them up, along with the peak's known words, takes {{flood_lookup_cores}} more. We have {{all_cores}}.

If everything shares them, known words wait behind typos, and every app slows down for one app's bug.

The two kinds of work aren't equal. Suggestions are help. The entry is the job.

So suggestions run only on the two cores we left free, with a short waiting line. Every lookup first checks the spelling list, on the other six. If it finds nothing, it joins the line.

{{figure: two-lines@flood}}

In {{fig:two-lines}}, the line is full. The server doesn't make the next typo wait. It answers at once: "not found, no suggestions right now". The same happens to a typo that has waited {{suggest_wait}}.

That's **load shedding**: dropping the less important work on purpose, so that the rest stays fast. The reply is marked so that the CDN doesn't keep it. Otherwise the next reader with that typo would get no suggestions either.

A line that never refuses would be worse. Typos arrive faster than they're answered, so the line would only grow. Maya would have typed on long before her answer came.

| Option | Verdict |
|---|---|
| Let everything share the eight cores | Breaks: known words wait behind typos |
| Separate servers for suggestions | Works at a cost: well apart, but a second fleet that also has to load each edition |
| Two cores and a short line on each server | Our pick: known words are protected, on the servers we have |

Is that enough? The two cores on every server give suggestions to {{pool_rate}}, against {{typo_rate}} at an ordinary peak.

The other cores can look up {{all_server_lookups}}. The peak and the bug together are {{flood_lookups}}, even if the CDN has no copies at all. So with all six servers up, known words still get through at once.

The cost falls on typos. During the flood most of them get no suggestions, Maya's perhaps among them. She sees "not found", and can try again.

And this limits the extra work of a typo, not the lookups themselves. Suppose the bug comes while a zone is down and the CDN is empty. Four servers can look up {{zone_lost_lookups}}, fewer than arrive, so known words would wait too. A much bigger flood does the same. That needs a limit on each app, which comes back in Go deeper.

Both kinds of lookup now work. Then the editors finish Edition 8.

## Step 9: Switch editions between two lookups {#switch}

A server copies Edition 8 over Edition 7 while it answers. That sounds harmless, and it gives Maya the wrong word.

> Think first: Edition 8 is ready, and lookups arrive all the time. How does a server start using it?

"doomscroll" is new in Edition 8. The entries are in alphabetical order, so every later word moves down one place. "receive" goes from 360,020 to 360,021. For a moment, the server has the new entries but still the old spelling list.

{{figure: mixed-edition@mixed}}

The old list in {{fig:mixed-edition}} says "receive" is at 360,020. That place now holds "receivable". Maya asks for one word and reads another, with no error anywhere.

So never change an edition that's in use. The build job writes Edition 8 as a new file, with a checksum: a short code that shows whether any byte is wrong. Each server loads the file beside Edition 7 and checks it. Loading runs on the two suggestion cores, behind any typos, so known words don't notice.

Then the server changes one thing: a reference, a single value that says which edition is current.

{{figure: swap}}

A lookup reads that reference once, at its start, and uses that edition to the end. In {{fig:swap}}, the lookup that began before the switch finishes on Edition 7. One that begins after it uses Edition 8. Changing one reference is an **atomic swap**: a lookup sees the old value or the new one, never half of each.

| Option | Verdict |
|---|---|
| Copy the new file over the old one | Breaks: a lookup can use the old list with the new entries |
| Restart the servers with the new file, one at a time | Works at a cost: each server is out while it loads, and going back means doing it all again |
| Load the new one beside the old, then switch | Our pick: every server answers all the way through |

Do two editions fit? Together they take {{two_editions}} of the {{server_memory}}.

{{figure: memory-use@switch}}

One thing we accept: servers don't all switch at the same moment. For a while, two lookups may get different editions. Each reply is whole, and says which edition it came from.

The switch is clean. But if Edition 8 itself is wrong, six servers are now wrong together.

## Step 10: Try a new edition on one server first {#one-server-first}

Suppose the build job had a fault, and dropped the odd forms. "children" no longer leads to child. The file is exactly what the job wrote, so the checksum passes. After the switch, all six servers say "not found".

> Think first: The file is undamaged, but the words in it may be wrong. How do we find out before every reader does?

Let one server go first. An editor starts a release job, which loads Edition 8 on one server, beside Edition 7. Then it makes two checks, as {{fig:trial}} shows.

{{figure: trial}}

1. While no reader uses Edition 8 yet, the job asks both editions for the few thousand words people look up most. It lists every word whose answer got worse, and an editor reads that list.
2. Then that server switches, and gets {{canary_share}} of the lookups for {{trial_min}}. The job compares its errors, its speed and its share of "not found" with the other five.

The second check is a **canary release**: a new version meets a small share of real use before the rest. If all is well, the other five load Edition 8 and switch. If not, the one server switches back.

Why both? The CDN answers most readers who ask for "children", so the trial server hardly sees that word. The first check finds it.

But suppose Edition 8 writes pronunciations in a new way, and the education app can't read them. Only real lookups show that.

The CDN keeps none of the trial server's replies. So if the trial goes badly, its bad replies end with it, apart from any that an app still holds for a few minutes.

Is {{canary_share}} enough to judge by? Even in a quiet hour, the trial server answers {{trial_lookups}}. That's plenty to see errors go up. It's too few to notice one rare word.

The first check misses rare words too. A mistake there is fixed in a later edition, or sooner if it matters.

{{figure: release-time}}

The cost is time. A release takes {{release_min}}, as {{fig:release-time}} shows. Some readers do meet a bad edition during the trial.

Each server also keeps Edition 7 loaded until the next edition needs the room. So going back is one more switch.

Now all six servers are on Edition 8. Maya looks up "doomscroll" again, and still gets "not found".

## Step 11: Clear the old copies near readers {#old-copies}

Yesterday Maya looked up "doomscroll", and the CDN in Mumbai kept the "not found". It keeps a copy for {{cdn_keep}}. Our servers know the word now, but her lookup never reaches them.

> Think first: Every server has Edition 8, yet Maya still gets "not found" for "doomscroll". Why, and what do we do?

Tell the CDN to drop its old copies. That's a **cache purge**. Each reply is tagged with its edition, so we can ask for every Edition 7 copy to go, and nothing else.

The order matters. Suppose we purge first, and switch the servers after.

{{figure: stale-copy}}

In {{fig:stale-copy}}, one server is still on Edition 7. Maya asks, and that server's old reply fills the CDN again. An hour later, every server is on Edition 8 and Mumbai still says "not found".

So the servers go first, and the copies after, as {{fig:fresh-copy}} shows.

{{figure: fresh-copy}}

Once the last server has switched, a lookup may still be running on Edition 7. No lookup may run longer than {{lookup_limit}}: after that, the CDN stops waiting, and never keeps a late reply. So the release job waits that long, then purges. If we go back after every server has switched, the same call drops the copies tagged Edition 8.

| Option | Verdict |
|---|---|
| Purge first, then switch the servers | Breaks: servers still on Edition 7 fill the CDN with old replies again |
| Keep copies for only a minute | Works at a cost: nothing to purge, but readers wait for the ocean again and again, all year, for a few changes a year |
| Switch, then purge by edition | Our pick: copies can live long, and still go when their edition does |

After the purge the CDN has lost most of its copies, and up to {{peak_lookups}} can reach our servers at once. Step 4 sized them for that, even with a zone down.

The cost is a short time when common words are slow for far readers, until the copies are back. And if a purge fails, the job sends it again. If nobody does, each copy still ends by itself after {{cdn_keep}}.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Maya's tap on "Children".

{{figure: flow-word}}

1. The writing tool asks the CDN in Mumbai for "children". If it has a copy, that's the reply.
2. If not, the lookup crosses to the load balancer in Virginia.
3. The load balancer picks a server that's up.
4. The server notes which edition is current. Its spelling list leads to the entry for child, in memory.
5. The reply carries the entry and its edition.
6. The CDN keeps a copy for the next reader, and passes the reply on.

The second is her typo.

{{figure: flow-typo}}

1. The CDN has no copy of "recieve", so the lookup goes on to Virginia.
2. A server looks in its spelling list, and there's no such spelling.
3. The lookup joins the short line for suggestions.
4. On one of its two suggestion cores, the server takes letters out and looks up each piece.
5. It checks the edit distance of each word it finds, and puts common words first among equals.
6. The reply is "not found", with receive first in the list.
7. The CDN keeps a copy of this one too, and passes it on.

The third is a new edition.

{{figure: flow-edition}}

1. The build job turns the editors' finished edition into one new file, with a checksum.
2. One server loads it beside Edition 7, and checks it.
3. The release job asks both editions for the common words, and an editor reads what got worse.
4. That server takes {{canary_share}} of the lookups for {{trial_min}}.
5. The other five load it, check it and switch, and keep Edition 7 loaded.
6. The release job waits for the last old lookups, then purges the Edition 7 copies.

Here's what's kept where.

{{figure: stores}}

## In the interview {#interview}

The plain lookup is quick to design here. Spend the time you save on misspellings and on a new edition. Here's one way through a 45-minute round.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a reply holds, how big, how fast, how often it changes |
| 6 | Steps 1 and 2: one table, and the forms of a word |
| 10 | Steps 3 to 5: everything in memory, six servers, copies near readers |
| 12 | Steps 6 to 8: what close means, the stored pieces, and the bug |
| 12 | Steps 9 to 11: the switch, the trial, and the old copies |

Work out the dictionary's size before you name any storage. It's the sum that removes most of the usual parts.

Expect a push on one of these. Go deeper answers each.

- Someone types a word the way it sounds. Do you find it?
- A definition is offensive, and must be gone today.
- All of Virginia is down. What does a reader see?
- We add Turkish. What changes?
- The next edition is a third larger. Does your release still work?
- A server restarts halfway through a release. Which edition does it load?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table and one word, and met each need in turn.

1. One row for each word, and a list of spellings that leads to it.
2. Too many lookups for a database: the whole dictionary in each server's memory.
3. Servers that stop: six of them, each with every word.
4. Readers far away: a CDN with copies of common replies.
5. Misspellings: edit distance, on the few words that share a piece with the typo.
6. A flood of typos: two cores and a short line, so known words come first.
7. A new edition: loaded beside the old, tried on one server, switched, and then the old copies purged.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Why two missing letters are enough {#two-edits}

Step 7 said that close words always meet at a piece. {{fig:four-edits}} shows why, one kind of edit at a time.

{{figure: four-edits}}

- *A letter changed.* Take the changed letter out of both, and they match.
- *A letter missing.* Take the extra letter out of the longer word.
- *A letter added.* The same, the other way round.
- *Two swapped.* Take the same letter of the pair out of both.

So one edit never needs more than one letter out of each word. Two edits need at most two.

It doesn't work backwards. "recieve" and "grieve" share "rieve", and they're three edits apart. A shared piece only makes a word worth checking.

Some typos meet far more words than others. On our list of 275,000 words, a typical typo met 7, and the worst met 1,636. So the server stops collecting after a few thousand, and takes the pieces with the fewest letters missing first. What a full collection drops is mostly far words, but a good one may be lost.

A typed word can also be very long, and long words make many pieces. Anything over 40 letters gets "not found" and no suggestions.

### Words typed the way they sound {#sound-alikes}

"rinoserus" is three edits from rhinoceros, so no piece leads there. But read them aloud, and they're nearly the same.

A **phonetic key** is a short code for how a word sounds. It keeps the consonants, writes the same sound the same way, and drops vowels after the first letter. Both words get the code in {{fig:sound-key}}.

{{figure: sound-key}}

The build job stores each spelling under its phonetic key. A typo is looked up there as well as by its pieces. Words found only by sound are allowed three edits, and come after the close spellings.

It adds one more key for each spelling, next to about {{keys_per_spelling}}, so the file hardly grows. The rules for sounds belong to one language, and English breaks its own often. Treat this as a second source of words, never the only one.

### Adding another language {#languages}

The app sends the language with each lookup. We never guess it from the word: "gift" is a present in English and poison in German.

Each language has its own edition file, with its own spellings, pieces and release. That keeps a bad French edition away from English readers.

Each also has its own rule for normalization. Turkish has two letters, one with a dot and one without, where English has only i. English rules for small letters would turn one Turkish word into another. Accents can be typed as one character or as two, and must end up the same.

So the rule is part of the file, and the server uses the rule of the edition it's reading. The app can't put a word in small letters by itself any more, unless it has the same rule. If a language isn't ready, the reply says so. It never borrows the English rule.

Memory grows with each language. When they no longer fit together, give each large language its own servers.

### Fixing one entry today {#urgent-fix}

A definition is offensive, and must be gone today. It's tempting to change that one entry on every server. But then six servers run an edition that's in no file, and a restart brings the old text back.

Take the same road, only faster. The editor corrects the entry, and the build job writes a small new edition, 7.1. It gets a shorter version of step 10's two checks, then the switch and the purge.

{{figure: fix-time}}

{{fig:fix-time}} adds up the way: {{fix_min}} from the editor to the last reader. The last stretch isn't ours. An app keeps a reply for a while too, so we tell apps to hold one for {{app_keep}} at most.

### A second region {#regions}

Rare words cross the ocean, and typos often do too. If that starts to matter, run the same servers in a second region, near Mumbai. It's the same file and the same release job. Each lookup goes to the nearest region.

A second region also answers a harder question. What if all of Virginia is down?

With one region, the CDN still has its copies, so common words keep working for up to {{cdn_keep}}. Rare words and typos fail. The app must say "the dictionary can't be reached", not "not found".

With two, lookups go to the region that's left. So each must be sized to carry the whole peak alone, and that doubles the servers.

Release one region at a time. The two will be on different editions for a while, which we've accepted. The purge waits until both have switched.

### When the dictionary grows {#bigger-dictionary}

Next year's edition may be a third larger. Two of those take {{grown_two}}, which still fits in {{server_memory}}.

At about two and a half times today's size, two editions leave no room for anything else. Try these in order.

1. Drop the pieces for the rarest words. Pieces are about a third of an edition, and few typos mean those words.
2. Take one server at a time out of use, drop its old edition, and load the new one alone. The other five carry the lookups meanwhile. But going back now means loading again.
3. Use servers with more memory.

Split the words over servers only when a single edition no longer fits. Then every lookup must find the right server, and each part needs its own spares.

### When a release goes wrong halfway {#release-trouble}

The release job writes down which edition each server should run, in a small **release record** beside the edition files. Everything else follows from that.

- *A server restarts during a release.* It reads the record and loads the edition named for it, then says it's ready.
- *A server can't load Edition 8, or the checksum is wrong.* It stays on Edition 7 and reports it. The job stops and tells the editor.
- *The release job itself dies.* Nothing changes for readers, since every server keeps the edition it has. Run the job again, and it goes on from the record.
- *Someone finds a fault a week later.* Every server still holds Edition 7. The job switches one server back, then the rest, and purges the Edition 8 copies.

### What we watch {#watch}

- *Time for known words, at the slow end.* It should stay under {{server_time}} for 99 lookups in 100. If it rises, look at the cores first.
- *The share of "not found", by app and by edition.* A jump in one app is a bug there. A jump after a switch is a bad edition.
- *Suggestions dropped.* None on an ordinary day.
- *Which edition each server runs.* A server left behind keeps sending old replies.

Each app also gets a limit on the lookups a second that reach our servers, checked before the lookup. Each limit is above that app's usual peak, and together they stay within {{zone_lost_lookups}}, what we can answer with a zone down. When the writing tool's bug goes past its limit, the extra lookups are refused, and that app says the dictionary can't be reached. The education app never notices.

The counts that rank suggestions come from the CDN's records and ours. We keep how often each word was asked for, and never who asked. What a person looks up is their own business.
