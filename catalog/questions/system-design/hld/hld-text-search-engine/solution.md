## The question {#question}

A company keeps its guides and manuals in one place. Omar works at the help desk, and types "reset password" to find the right guide. Vera looks after a guide about the office printer, and edits it often. Design the search behind both of them.

{{figure: question}}

Here's one problem to keep in mind. At 10:20:00 Vera adds the word "toner" to her guide, and saves it. She searches "toner" 0.8 seconds later. Is her guide there? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the collection? | About {{docs}}: guides, files and manuals. Each has about {{doc_bytes}} of text, once it is out of the file. |
| How many searches, and how fast? | {{peak_searches}} at peak. Most pages in under {{usual_page_ms}}, and 99 in 100 in under {{slow_page_ms}}. |
| How often do documents change? | {{peak_changes}} at peak, counting new ones and deletes. |
| How soon must a change show? | For everyone, within a couple of seconds. For the person who saved it, in their next search. |
| Is the index the only copy of a document? | No. A document store holds the truth. Each save of a document gets a version, one higher than the last. |
| What does a search match? | Documents that hold every word typed, best first, ten to a page. |
| Can everyone read every document? | Assume so for now, then say how you would add permissions. |

So we're building four things. People find the ten best documents for their words. Every new, edited and deleted document gets in while searches run. People see their own edits at once. And the whole index can be built again without stopping searches.

Losing a machine, or a whole group of them, must not make documents disappear from results.

We're not building a crawler that fetches web pages, suggestions while you type, spelling fixes, or matching by meaning.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{text_bytes}} of text.** No search can read that, so the work must be done ahead of time.

**{{index_bytes}} of index.** What we prepare is about half the size of the text. That is still far more than one machine keeps in memory.

**{{peak_searches}} at peak.** This sets how many machines we need.

**{{peak_changes}} at peak.** What we prepare has to change all day, while people search it.

{{all-numbers}}

## Step 1: Find the documents that hold a word {#word-lists}

Omar types "reset password", and wants the guides that hold both words. Reading all {{text_bytes}} of text to find them takes one machine {{scan_time}}.

> Think first: Omar types "reset password". How do we find the guides with both words without reading every guide?

Do the reading ahead of time. Cut each document into words, in lower case. For every word, keep a list of the documents that hold it, by number. This is an **inverted index**, much like the index at the back of a book.

{{figure: three-guides}}

{{fig:three-guides}} has three short guides. Guide 1 is Vera's Printer guide, and guides 2 and 3 are about passwords. The list for "reset" holds guides 1 and 3, and the list for "password" 2 and 3.

A search is cut into words the same way, and reads one list per word. Then it walks the lists together from the left: guide 1 is only on the first, guide 2 only on the second, and guide 3 is on both. That's the answer, and no guide's text was read. The lists are in number order, so one pass finds every match.

An ordinary database index on the text won't do this. It sorts whole texts by how they start, so it can't find a word in the middle.

The document store still holds the documents, and the index only points at them. The cost is one more thing to store and keep right.

The lists say which documents match. They don't say which are best, and with {{docs}} a search can match millions.

## Step 2: Put the best documents first {#best-first}

A page shows ten documents. Two of ours both say "reset" three times and "password" three times. Password help is one page about passwords, and the Office handbook is a book of 24,000 words.

> Think first: Two documents say both words equally often. One is a single page, the other a whole book. What should put one first?

Give each match a score, and show the ten highest. Three things raise it:

- The word appears often in the document. Repeats count for less and less, so saying a word a hundred times doesn't win.
- The document is short. Three mentions on one page say more than three in a book.
- The word is rare in the whole collection. A rare word tells documents apart better than a common one.

The usual formula with these three parts is **BM25**. To work it out, each list now also keeps how often the word appears in each document. A small table keeps each document's length.

{{figure: score-bars}}

{{fig:score-bars}} adds up the scores of four guides. Each says the two words six times in all. In this collection "password" is ten times rarer than "reset", so it counts for more.

Password help and the Office handbook say the same words equally often. Yet Password help scores 14.6, and the book only 2.6, because the book is so long.

Reset checklist says "reset" five times and "password" once. It comes third, since most of its mentions are of the commoner word.

The cost is work. We have to score every match before we know the best ten, and some searches match a great many.

## Step 3: Score a few documents, not every match {#skip-blocks}

Say one document in five holds the word "setup". A search for it matches {{broad_matches}}. Scoring them all keeps one core, a single processor in a machine, busy for {{score_all_time}}. Most pages should take under {{usual_page_ms}}.

> Think first: A search matches {{broad_matches}} and shows ten. How could we know a document can't make the page without scoring it?

Cut each list into blocks of about a hundred documents. For each block, work out a ceiling: a score that no document in it can beat.

The ceiling comes from two small numbers stored with the block. One is the most times the word appears in any of its documents, and the other is the length of the shortest one. No document in the block can do better than both together.

Now the search keeps its best ten so far. When a block's ceiling can't beat the tenth, skip the whole block. Nothing in it is scored.

{{figure: blocks}}

{{fig:blocks}} has five blocks of two guides, and a page that shows only two.

1. The first block's guides score 3 and 8. The best two so far are 8 and 3.
2. The second block's ceiling is 7, which beats 3. Its 7 gets in, and the best two are 8 and 7.
3. The third block's ceiling is 5. It can't beat 7, so skip it.
4. The fourth block's ceiling is 9. The best two become 9 and 8.
5. The fifth block's ceiling is 6, so skip it.

We scored six guides instead of ten, and got the same page. The name for this is **Block-Max WAND**.

With two words, the two lists' blocks don't line up. So take a range of document numbers, and find the blocks of each list that reach into it. Add the highest ceiling from each list, and skip the range if the sum is too low.

Why not store the finished ceiling? How rare a word is changes as documents come and go, and a stored score would slowly go wrong. A count and a length stay true, so we work out the ceiling during the search.

The cost is two more numbers for every block. The saving also depends on the search. When every block has about the same ceiling, there's little to skip.

We plan on 3% of the work being left. For "setup" that's {{pruned_time}} of one core, still too long for a usual page.

## Step 4: Split the index over many machines {#split-documents}

The index is {{index_bytes}}, and one machine keeps {{machine_memory}} of it in memory. The rest would come from disk in the middle of a search. And one core still needs {{pruned_time}} for "setup".

> Think first: The index is {{index_bytes}} and one machine holds {{machine_memory}} in memory. Do we split it by word or by document?

{{figure: two-splits}}

{{fig:two-splits}} shows both. Split by word, one machine holds the whole list for "reset" and another the list for "password". To find the guides on both, one list has to cross the network.

| Option | Verdict |
|---|---|
| Split by word | Breaks: a common word's list is up to {{common_list_bytes}}, and moving it takes {{list_move_time}} |
| Split by document | Our pick |
| One very large machine | Works at a cost: a few hold this much memory, at a high price, and the index must still be cut up for the cores to share one search |

So split the documents into {{shards}}. A **shard** is a small, complete index of its own documents. A hash turns the document's id into a number, and that number picks the shard. Each shard is {{shard_bytes}}, so three fit in one machine's memory.

A new part, the query service, sends each search to every shard at the same time. Each shard sends back its best ten, with their scores. The query service keeps the best ten of those.

That's safe because each document is whole on one shard. If ten documents on its own shard beat it, it isn't in the overall best ten either. The scores must be comparable, so every shard uses the same figures for how rare a word is. Go deeper says where those come from.

The work is the same in all. It's done in a hundred parts at once, so "setup" takes each shard about {{shard_broad_ms}}.

The query service is several machines behind a load balancer, which spreads the searches over them. They keep nothing of their own, so losing one loses nothing but the searches it was working on. The apps send those again.

The cost is that every search asks every shard, and waits for all of them. Step 7 works out the machines for that, and step 10 the waiting.

So far the lists are written once. But documents change all day.

## Step 5: Take in an edit without changing the index {#small-segments}

At 10:05:00 Vera saves version 8 of the Printer guide, which now says "reset the printer password". Adding it to the index means changing a list for each of its words.

A usual document has {{doc_words}}, and each shard gets {{shard_changes}}. That's {{list_changes}} on one shard. The lists are packed tight, and searches are reading them at that moment.

> Think first: Vera adds one word to the Printer guide. The lists are packed tight, and searches are reading them. How does her edit get in?

Never change a list once it's written. Collect changed documents in memory instead. Every {{refresh_s}}, write them out as a **segment**: a small index of its own that never changes. Searches start reading it alongside the others.

So an edit has two parts. The new text goes into the next segment, under a new number. The old number goes on a short list of deleted ones, which every search leaves out. A delete is only the second part.

{{figure: one-edit@new-segment}}

{{fig:one-edit}} follows Vera's edit, with our three guides on one shard and three of its lists. The Printer guide was number 1. Its new text becomes number 4, in a new segment, and 1 is marked deleted.

Now "reset password" finds guide 3 in the first segment, and 4 in the new one. Both parts take effect at the same moment. So a search finds the old text or the new one, never both and never neither.

| Option | Verdict |
|---|---|
| Change the lists in place | Works at a cost: {{list_changes}} on a shard, each making searches wait or copying part of a list |
| Build the whole index again each night | Breaks: Vera's edit shows up to a day late |
| Write small new segments, and mark old numbers deleted | Our pick |

The cost is a short wait, up to {{refresh_s}}. Marked documents also still take up space. And changes held in memory are gone if the machine stops, which step 7 comes back to.

There's a slower problem too. Every segment we write is one more for each search to read.

## Step 6: Keep the number of segments small {#merge-segments}

One new segment every {{refresh_s}} makes {{segments_hour}} an hour on each shard. Every search opens every one of them.

> Think first: A shard writes a new segment every second, {{segments_hour}} an hour. What does that do to a search, and what would you do about it?

Merge them in the background. When a shard has ten segments of about the same size, it writes them out as one. Searches switch over to the new one, and the ten are dropped. This is a **segment merge**.

{{figure: merge-steps}}

Ten of those merge again into a bigger one, as {{fig:merge-steps}} shows. We stop at {{max_segment}}, so no merge ever rewrites a whole shard.

A merge is cheap to do. The numbers in one segment all come after the numbers in the one before, so each list is joined end to end. It also copies only live documents. That's when the old Printer guide finally leaves the disk.

{{figure: one-edit@merged}}

At our rate, a change is copied {{merge_times}} on its way to a largest segment. A shard then holds {{live_segments}} at most, instead of thousands.

Writing a segment only once an hour would also keep the number down. But then an edit takes up to an hour to show.

The cost is disk and processor time that searches also want, so merges run at low priority. Two cases need care:

- The largest segments aren't merged by size any more. When a fifth of one is marked deleted, write it again without them.
- A document may be deleted while its segment is being merged. Before searches switch over, mark it in the new segment too.

Edits are in hand on one machine. But that machine has all of its shard's searches to answer, and nobody to take over from it.

## Step 7: Carry the load, and survive a lost machine {#copies-log}

We plan on {{shard_ms}} of processor time for one search on one shard. Every search asks every shard, which makes {{shard_asks}}. Together they keep {{search_cores}} busy.

One copy of the index fills machines with only {{one_copy_cores}}. And when one of those machines stops, its documents vanish from every search.

> Think first: One copy of every shard can't carry the searches, so each needs several. How do the copies all end up with the same documents?

First, how many copies. We want the cores only half busy, so there's room for a bad day. That takes about a hundred machines of {{machine_cores}}, and we use {{machines}}.

Their memory holds {{copies}} of every shard, so the copies come with the machines we need anyway. Each copy is a **replica**, and a search asks any one of them.

Put the three in different zones, which are parts of a data centre with their own power and network. Lose a whole zone, and the other two run at {{zone_lost_util}}. That's busy, but it holds.

{{figure: search-load}}

Now, how to keep the copies the same.

| Option | Verdict |
|---|---|
| The document store sends each change to every copy | Breaks: a copy that is down misses the change, and nothing tells it later |
| One copy takes the changes and passes them on | Works at a cost: when it stops, someone must notice, pick a new one, and work out what the others missed |
| Every copy reads the same list of changes | Our pick |

That list is a **change log**, such as Kafka. It's a list on disk that is only added to, itself kept on several machines. It has one lane for each shard, picked by the same hash of the document's id.

{{figure: same-log}}

In {{fig:same-log}}, each copy reads its shard's lane from the front, at its own pace, and builds its own segments. No copy leads, and none waits for another.

Every so often, a copy saves to disk. It saves its segments, its deleted marks and its place in the lane together. After a crash it reads on from that place, so the changes it held in memory come back.

Something has to fill the log. In the same write as each save, the document store adds the change to a list of its own. Ingest workers read that list, take the text out of each changed file, and add it to the right lane.

A worker handles many files at once. Its saved place in the store's list stays behind the oldest one it hasn't finished. If a worker stops reporting in for ten seconds, another carries on from that place.

So no change is lost, though one may be sent twice. Step 8 makes that harmless.

There are two costs. Every document is cut into words three times, once on each copy. And copies write their segments at different moments, so two searches in a row could disagree. The query service sends one person's searches to the same copies while they're up.

The log keeps changes in the order they reached it. That isn't always the order people made them.

## Step 8: Keep a late edit from winning {#newest-wins}

At 10:10:00 Vera saves version 9 of her guide, with a long scan attached. Ten seconds later she takes the scan out, which makes version 10. Reading a scan takes 40 seconds. So version 10 reaches the log first, and version 9 half a minute after it.

> Think first: Version 10 of the Printer guide reaches the shard, and version 9 half a minute later. What should the shard do?

If the last to arrive wins, version 9 goes in on top of version 10. The scan Vera took out is back.

{{figure: late-edit}}

So let the version decide, not the order of arrival. For each document, a shard keeps a row with the newest version it has taken in. A change goes in only if its version is higher.

In {{fig:late-edit}}, version 10 beats 8 and goes in. Version 9 doesn't beat 10, so it's dropped. A change sent twice is dropped the same way.

One worker in each copy takes the lane's changes one at a time, so the check and the write are one step. The rows are saved with the segments and the place in the lane. All copies follow the same rule, so they agree.

| Option | Verdict |
|---|---|
| The last to arrive wins | Breaks: the scan is back |
| Handle one document's changes strictly in order | Works at a cost: version 10 waits half a minute behind the scan, and a repeat can still arrive late |
| Compare the times they were saved | Works at a cost: two servers' clocks can disagree, and two quick saves come out in the wrong order |
| The higher version wins | Our pick |

A delete is a change with a version too. Suppose version 10 had been a delete, and the shard forgot the guide. Then version 9 arrives, looks new, and brings the deleted guide back.

So the row stays, marked deleted. That row is a **tombstone**.

The cost is one small row for every document. A tombstone can't stay forever, so it goes after {{tombstone_days}}. That's safe only if no change comes later than that.

So a worker never sends a change it has held for more than {{retry_limit}}. It asks the document store for the document as it is now, and sends that instead, or its delete.

A file nobody can read goes to a side queue that people watch. Its document goes in with only its title, so it can still be found.

A usual change now shows for everyone within {{visible_s}}. Vera doesn't wait that long.

## Step 9: Show Vera her own edit at once {#own-edit}

At 10:20:00 Vera saves version 11, which adds "toner". She searches for it at 10:20:00.8. Her change reached the log at 10:20:00.5, and no segment has it yet. So her own guide isn't there.

> Think first: Vera searches 0.8 seconds after saving, and no segment has her edit yet. How do we show it to her without slowing everyone else?

Make only her search wait, and only where it must.

1. Saving gives her app the guide's id and its new version, 11.
2. For the next minute, her app sends both along with each search.
3. The query service passes them to the one shard that holds the Printer guide.
4. That copy answers once it has made version 11, or a higher one, searchable.

{{figure: own-search}}

In {{fig:own-search}}, the guide's shard has version 11 in memory, and its next segment is due at 10:20:01.2. It waits those 0.4 seconds, then answers with the guide. The other shards answered long before.

So yes, her guide is there. Finding what you just wrote is called **read your writes**.

| Option | Verdict |
|---|---|
| Write segments a hundred times a second, everywhere | Works at a cost: a hundred times the segments to write and merge, for the few people who just saved |
| Have that one copy write a segment as soon as she searches | Works at a cost: it saves her under a second, and anyone saving and searching in a loop makes a pile of tiny segments |
| Don't say "saved" until everyone can find it | Works at a cost: every save takes up to {{visible_s}}, and far longer with a scan, whoever searches next |
| Send the version with her search, and let one shard wait | Our pick |

The wait has a limit of {{own_wait_s}}. That's longer than a usual change takes to show, so she'll rarely reach it. A file with a long scan can. Then the page comes without her guide, and says it's still being added.

The cost is that her one search can take a second or so longer.

This wait is on purpose, and one search pays for it. With {{shards}} to ask, most searches also wait for a slow machine that nobody chose.

## Step 10: Answer fast when one machine is slow {#slow-shard}

Say one answer in a hundred is slow, from a pause or a busy disk. That sounds rare. But a search asks {{shards}} and waits for them all, so {{slow_share}} of searches wait for at least one slow answer.

> Think first: Each shard is slow one time in a hundred, and a search waits for {{shards}}. How many searches are slow, and what can we do?

Here's that sum. One shard is quick 99 times in 100. For a quick search, all hundred have to be quick, so multiply 0.99 by itself a hundred times. That leaves about a third of searches quick.

We could answer without the late shards. But then more than half of all pages would miss some documents, and the best one may be among them.

Every shard has other copies, so ask one of those. The query service knows how long a shard usually takes. When an answer is later than 95 in 100 of them are, it sends the same request to another copy. It takes the first answer, and cancels the other. This is a **hedged request**.

{{figure: late-shard}}

Now a shard is slow only when two copies are. If their pauses have nothing to do with each other, that's one time in ten thousand. Over {{shards}}, {{hedged_slow_share}} of searches still wait for a slow one.

{{figure: slow-odds}}

We promised 99 pages in 100, so that's only just enough. Behind it sits a deadline of {{deadline_ms}}. Past that, the page shows what came back, and says some results may be missing.

{{figure: page-time}}

{{fig:page-time}} adds up a whole page: cutting the words, waiting for the shards, merging, then fetching titles. A usual page takes {{usual_total}}. One that waits until the deadline takes {{slow_total}}, still inside {{slow_page_ms}}.

Vera's search is an exception. The shard that waits for her edit isn't late, it's doing what she asked. So that one request gets no second copy and no deadline, only its own limit from step 9. The other shards keep theirs, and the page waits for hers.

The cost is about {{hedge_pct}} more requests. Two things can still go wrong:

- When every machine is slow, asking twice makes it worse. So cap second requests at a small share of all requests.
- A copy that is always slow gets hidden, since the other answers for it. So watch each copy's own speed, and stop asking one that stays slow.

Edits, crashes and slow machines are handled. One change still can't go in as an edit.

## Step 11: Rebuild the index while people search {#second-index}

Omar types "resetting", and Password help isn't there, because it says "reset". We'd like to cut each word back to its stem, so both become "reset". But every list we have holds words cut the old way.

> Think first: We want "resetting" to find "reset", but every list holds words cut the old way. How do we change that while people search?

Cutting only the searches the new way makes it worse. A guide that says only "resetting" is listed under that word, so a search for "reset" now misses it.

Writing the documents again in the same index, a few at a time, mixes the two. For hours, any search would miss the documents cut the other way.

So build a second index beside the first, on its own machines.

{{figure: switch-over}}

1. Note the current end of every lane in the log.
2. Rebuild workers read every document from the document store into the second index, which cuts it the new way.
3. The second index then reads the log from the noted places, until it has caught up.
4. Copy each finished shard twice, so it has three copies too.
5. Point searches at it.

Searches don't name an index directly. They use an **alias**, a name that points at one index and says how that index cuts words. Moving the name is one step, so a search is cut the same way as the lists it reads.

What about a document edited during the rebuild? It comes in twice, from the store and from the log. The version rule from step 8 keeps the newer one, whichever comes first.

We read {{rebuild_rate}}, slow enough not to trouble the document store. That takes {{rebuild_time}}. The log keeps every change for {{log_days}}, far longer, so nothing saved meanwhile is missed.

This read opens no scans, because the ingest workers saved each file's text beside it. Changing how we read the files themselves would take much longer. Check that it still fits well inside the log's {{log_days}}.

Keep the old index for a day after the switch, and keep it reading the log. Then we can point the name back without losing an edit or bringing back a deleted guide.

The cost is a second set of machines until the old index is dropped. Both take in every change until then.

## The final design {#final}

Here's the whole system, with the new index in the old one's place.

{{figure: map}}

Two flows run through it. The first is Vera's edit at 10:05, from save to searchable.

{{figure: flow-edit}}

The second is Omar's search a minute later.

{{figure: flow-search}}

If the document store is slow with a title, the page doesn't wait. It shows that result without its matching line. Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: getting edits in, late changes, and the slowest shard. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how big, how fast, how soon a change shows |
| 4 | The four numbers |
| 11 | Steps 1, 2 and 4: lists, scores, shards by document |
| 13 | Steps 5 to 9: segments, merging, the log, versions, your own edit |
| 12 | Steps 3, 10 and 11: skipping blocks, the slow shard, the rebuild |

Do each sum when it decides something. Here that's the index against one machine's memory, the cores for the searches, and the share of searches that wait.

Expect a push on one of these. Each is answered in a step or under Go deeper.

- A deleted guide's text sits in a large segment for days. Can anyone find it?
- An edit arrives after the delete. What does a search find?
- One copy is slow on every request. How would you notice?
- The collection doubles. What do people notice?
- Not everyone may read every document. Where does that check go?

What each level should show:

{{levels}}

## Recap {#recap}

We started with three guides and a list for each word. Each part after that is there because something simpler broke.

1. Too much text to read: a list for each word, made ahead of time.
2. Too many matches: a score, and a ceiling for each block that lets us skip most of them.
3. Too much index for one machine: shards split by document.
4. Documents that change all day: small segments, deleted marks, and merges.
5. Too much load for one copy: three copies, all reading one log.
6. Edits out of order: the higher version wins, and a deleted document's row stays.
7. Vera's own search: it carries her version, and one shard waits.
8. A slow machine: ask a second copy, with a deadline behind it.
9. A new way to cut words: a second index, and a name to move.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Searching for an exact phrase {#phrases}

Someone types "your password" in quotes. Now both words must be there, side by side and in that order. Our lists say which guides hold a word, not where.

So keep the places too. For each document on a list, store the positions where the word stands: first word, second word, and so on. A phrase search first finds the documents with every word, as before. Then it checks that the places follow one another.

{{figure: phrase}}

In {{fig:phrase}}, "your" is at place 2 and "password" at place 3, so the phrase matches. In "reset password" the places are 1 and 3. Both words are there, but the phrase isn't.

Places are a large part of the index, often more than the lists themselves. Store them apart from the lists, so a search without quotes never reads them.

They're also why we keep little words such as "the". Dropping them would save space, but then "reset the printer" couldn't be found as a phrase.

### From a file to a list of words {#file-to-words}

Most files give up their text in a few milliseconds. A long scan takes a minute, and a broken file can hang the program that reads it.

So read each file in a separate process, with a limit on time and memory. A file that passes the limit is tried once more, then goes to the side queue from step 8. The rest carry on.

Then the text is cut:

1. Split it at spaces and punctuation.
2. Turn each piece into lower case, and accents into plain letters.
3. Cut each word back to its stem, so "resetting" and "reset" share a list. This is **stemming**.

Stemming makes mistakes. Many stemmers turn both "universe" and "university" into "univers". So keep the original word in the index as well, and give a match on it a higher score.

Some languages, such as Japanese, put no spaces between words. They need a dictionary to find where words end, or lists for every pair of characters.

Whatever the rules, searches and documents are cut the same way. That's why the alias in step 11 carries the way of cutting.

### The same score on every shard {#same-score}

A score depends on how rare a word is. If each shard counts only its own documents, two shards can score equally good documents differently.

For common words it hardly matters. Documents are spread by a hash, so each shard has about the same share of them. For a rare word it does. A part number in fifty documents may be in one document on this shard and three on the next.

So count over the whole collection. Once a minute, each shard reports how many of its documents hold each word, and its average document length. A small job adds them up, and gives the sums to the query service. The query service then sends the figures for the words searched along with each search.

The sums can be a minute old. How rare a word is moves slowly, and what matters is that every shard uses the same figures for one search.

### Beyond matching words {#better-order}

A match in the title means more than one in the text. A guide people open often is probably better, and an old one may be out of date.

Give the title its own lists, and count a match there for more. For how recent and how often opened, keep a small table beside the segments, from document number to value. Segments never change, but this table can. So a guide that gets popular doesn't have to be written again.

The best signals cost too much for every match, such as a trained model that reads the search and the title together. So score in two rounds, as {{fig:two-rounds}} shows. Doing the second round over the best few is called **re-ranking**.

{{figure: two-rounds}}

In the first round, each shard uses the quick score and sends its best hundred. The query service keeps the best hundred of them all, and scores those again. It needs its own share of the time for a page, so take it from the shards' deadline.

The tables in the first round change what a block can reach. Add the largest boost any document can get to every ceiling, or blocks may be skipped wrongly.

Page fifty is a different problem. To show results 491 to 500, every shard must send its best five hundred. So cap how far people can page.

### Replacing a lost copy {#new-copy}

A machine dies and takes three shard copies with it. The other two copies of each keep answering, but another loss would hurt. So replace them soon.

A new copy doesn't read the documents again. It copies the files of a live copy, along with that copy's place in the log. Segments never change, so files can be copied while the live copy works.

{{figure: lost-copy}}

Then it reads the log from the saved place. It takes searches only once it has caught up, or people would miss recent edits.

At full network speed, one shard takes {{copy_time}}. Copy more slowly than that, so searches on the live copy don't suffer.

A copy that has been away for longer than {{log_days}} can't catch up, since the log no longer reaches back that far. Its deleted marks may also be wrong, because the tombstones have gone. So it starts again from a live copy's files.

If all three copies are lost, rebuild that shard from the document store, as in step 11. To make that faster, save each shard's files to cheap storage once a day.

### When the collection doubles {#more-shards}

The shard count is part of the hash, so it can't just be raised. With {{shards}} of twice the size, a machine no longer holds three in memory, and searches slow down.

| Option | Verdict |
|---|---|
| Start with a thousand shards | Works at a cost: every search asks a thousand machines from the first day, and waits for the slowest |
| Split each shard in two | Works at a cost: quick, but only ever doubles |
| Build a second index with more shards | Our pick when something else changes too, such as how words are cut |

Splitting works because of the hash. With twice as many shards, the documents of one old shard go to exactly two new ones. Copy the old shard's files to both, and let each mark the other's documents deleted. Merges clear them out later.

{{figure: double}}

The log still has the old lanes. So each new shard reads the old lane, and keeps only its own documents, as {{fig:double}} shows. Later the log can get more lanes. While both sets are in use, the version rule sorts out any change that comes in the wrong order.

People notice nothing. Searches move with the alias, as in step 11, once the new shards have caught up.

### Popular searches, and too many searches {#popular-searches}

Some searches come again and again, such as "holiday calendar". Keep a finished page in a cache, a fast store of ready answers, for about a second.

It's tempting to keep it longer, and clear it when a document changes. But thousands of documents change every second, and any of them may belong on any page. A short life is simpler, and a page is only a second older.

A search that carries a version, such as Vera's, skips the cache. Otherwise she could get a page made before her edit.

Sometimes more searches come than the machines can take. If we accept them all, every search waits in line, and all of them pass the deadline. So the query service counts the searches it has open. Past a limit it turns new ones away at once, with a message to try again. This is **load shedding**.

Turn away a script that searches in a loop before a person at the help desk. The apps wait a little longer before each retry, or the retries keep the machines busy.

### Who may see what {#permissions}

Not everyone may read every document. A search must not show a title that the person can't open, or even count it.

It's tempting to remove those from the finished page. But if Omar may not read eight of the ten, his page has two results, though better ones exist further down.

So check inside every shard, before the best ten are picked. Store who may read a document as words of its own, such as "group:helpdesk". The query service looks up Omar's groups, and adds them to his search. A match must now also be on the list of at least one of his groups.

A permission change is an edit. It gets a version, goes through the log, and shows in the same {{visible_s}}. For taking access away, that may be too long. So the query service also checks the ten it's about to show against the document store, which has the truth.

When someone joins a group, only the lookup changes, and no document does.
