## The question {#question}

A social network wants a search box for people, groups and pages. People search by name, or by connections: "friends of friends who work at Acme". Results must respect who may see whom. Design the search.

{{figure: question}}

We'll follow one search the whole way. Asha wants a job at Acme, so she looks for friends of friends who work there. Her friends are Ben and Chen.

Here's one problem to keep in mind.

Fay works at Acme and is a friend of Ben's, so she fits the search exactly. But Fay lets only her own friends see where she works. Should Asha's results show Fay? Step 11 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What can people search for? | People, groups and pages. By name, by a fact such as a company, by who they're connected to, or any mix. |
| How many connections away? | Two hops, friends of friends, must be quick. Further than that is rare. |
| How many connections does one person have? | About {{avg_links}}. A few stars have {{nova_links}}. A connection goes both ways. |
| Must a search find every match? | No. People read the first page, so the best matches must be on it. For a star's own search, a good sample will do. |
| How soon must a change show? | A new job or friend, within {{fresh_s}}. A block, on the very next search. |
| If someone hides their job, can a search by company find them? | No. A search must never reveal what that person's own page would hide from you. |

So a search takes any mix of names, facts and connections. It shows only what the searcher may see, with the results that matter to them first. A first page comes back in under half a second, even on a slow day.

We're not searching the text of posts, completing names as you type, or suggesting friends unasked.

## The numbers that matter {#numbers}

Four numbers drive this design. Each comes back in the step it decides.

- There are {{people}}. No search can read every profile, so the reading must be done ahead of time.
- At the busiest hour, {{peak_searches}} arrive. That sets how many copies of everything we run.
- A singer called Nova has {{nova_links}}. A search that names her mustn't read them all.
- Asha's friends of friends number about {{two_hop_people}}. That's too many to store for everyone, and few enough to work out when she asks.

{{all-numbers}}

## Step 1: Find a person by name {#name-table}

Asha types "rao" and wants Dev Rao. Start with the simplest design that finds him.

> Think first: What's the simplest way to find everyone with "rao" in their name?

Keep one table, with a row for each person, group and page. A row has a number, a kind, a name, and facts such as a company. A search server takes the search from Asha's phone and asks the database.

```sql
-- everyone, and everything, with "rao" anywhere in the name
SELECT number, kind, name
FROM profiles
WHERE name ILIKE '%rao%'
LIMIT 10;
```

{{figure: people-table}}

The database reads the rows one by one and keeps those that fit. {{fig:people-table}} has two: Dev Rao, and a bakery's page. Reading every row to find a few is a **full table scan**.

For a school or a club, this is the right design. A search engine beside the database would be a second system to run, with a copy of the data to keep up to date. We shouldn't pay for that until something forces it. But every search reads the whole table, so each new member makes every search a little slower.

## Step 2: Find a name without reading every row {#word-lists}

There are {{people}}, and one search for "rao" reads them all. That takes minutes, not half a second.

> Think first: "rao" can be any word of a name. What could we prepare at night so that a search doesn't read every row?

Do the reading once, ahead of time. For every word in a name, write down the numbers of everyone who has it. This is an **inverted index**: a list, for each word, of everyone who has it. It works like the index at the back of a book.

Keep every list in number order. Then a search for "dev rao" can read two lists side by side and keep whoever is on both. {{fig:word-lists}} walks through it. Its table is a fuller one, so a few numbers belong to people we haven't met.

{{figure: word-lists}}

Put a finger on the front of each list. The same number under both is a match. Otherwise, move the finger on the smaller number, because the other list has already passed it. Each finger only ever moves forward, so one pass is enough.

| Option | Verdict |
|---|---|
| An ordinary database index on the name | Breaks: it's sorted from the first letter, like a phone book, so it finds names that start with "rao", not "Dev Rao" |
| The database's own index of words, or of pieces of words | Works at a cost: a full-text index is this same idea, kept for us, and a fine start for names. But searches then share a machine with the writes. And we can't choose what else gets a list, or its order |
| Our own list of people for every word | Our pick |

Those last two choices matter soon. We're about to give lists to things that aren't words.

A build job makes the lists from the database each night, and a list server holds them in memory. The database stays the record of what's true. The lists are a second copy, made for searching, and only as new as last night's build.

This finds names. Asha wants people by where they work, and by who they know.

## Step 3: Search by connection and by job {#connection-lists}

Asha asks for people who work at Acme and are connected to Ben. Neither of those is a word in a name.

> Think first: We have a list for each word. How could the same lists answer "connected to Ben, and works at Acme"?

Look at what a word's list really is. It's the numbers of everyone for whom something is true. "Has rao in their name" is one such thing. "Works at Acme" is another, and so is "is connected to Ben".

So give each of those a list too, in the same order, on the same server. The list of everyone one person is connected to is an **adjacency list**. Here it's just one more list to search.

{{figure: one-search}}

In {{fig:one-search}}, Dev and Fay are on both Ben's list and Acme's. Add the list for "dev", and only Dev is left. Any mix of name, job and connection is the same move as before: keep whoever is on all the lists.

Groups and pages have numbers as well. So "groups Ben is in" is a list of groups, and it mixes with words in the same way.

The usual other answer is a graph database, which stores who is connected to whom, beside the word lists. It works at a cost. Each system knows half of the answer, so a mixed search carries thousands of maybes from one to the other.

Connections are now most of the index. Each is stored twice: Ben on Dev's list, and Dev on Ben's. All the lists together no longer fit in one server's memory.

## Step 4: Fit the lists on many machines {#split-people}

The lists take {{index_bytes}}. An ordinary server has {{server_memory}} of memory.

> Think first: The lists need many machines. What should one machine hold, whole lists or some of the people?

Disks are big enough. But a search would then read long lists from disk, and one server's disk can't take {{peak_searches}}. So the lists stay in memory, split over many machines. There are two ways to split them.

Start with whole lists on each machine. Ben's list lands on one and Acme's on another, and they can't be compared until one crosses the network. A list that everyone searches also heats up the one machine that holds it.

{{figure: split-ways@by-list}}

Now deal out the people instead. Each machine is a shard: it takes a share of the people, and holds a slice of every list with only its own people in it. With two shards, one takes the odd numbers and the other the even.

{{figure: split-ways@by-person}}

Everything about Dev is now on one shard: his words, his job and his connections. So that shard can decide about Dev alone. Nova's long list gets cut into even slices on the way.

The search server sends the search to every shard. Each finds its own matches, and the server puts the answers together. That's **scatter-gather**. The database is split by person too, in the same way.

We use {{shards}}, so a slice is {{slice_bytes}}. Fewer would do for size alone, but each would fill its server to the top. At this size an old slice and its replacement fit side by side, with half the memory to spare.

The cost is that every search goes to every shard. So each shard must keep up with {{peak_searches}}, which takes several copies of each. And the page waits for the slowest one. "One slow shard", under Go deeper, counts the servers and deals with the wait.

## Step 5: Search inside millions of connections {#long-list}

Nova's list is cut in slices, and each slice is still long. Someone asks which of Nova's connections work at Acme. One shard holds {{nova_shard}} of hers, and {{acme_shard}} of Acme's.

> Think first: On one shard, Nova's list has {{nova_shard}} and Acme's has {{acme_shard}}. How do we find who is on both with the least reading?

Two fingers would work. But they read nearly all of Nova's slice to find a handful of people.

Let the short list lead. Take each person at Acme, and ask the long list one thing: are you there?

The long list is sorted and cut into blocks. At the front of each block is a **skip pointer**, a signpost that says which number the block starts at. So we jump straight to the right block and look inside.

{{figure: jump}}

In {{fig:jump}}, looking for Dev, Fay and Hana opens one block. Dev is there. The next number after his is already past the other two, so they aren't. The rest of Nova's list is never opened.

What does this buy? A look isn't one entry. It reads inside one block of {{block_size}}. So the looks for Acme's people read at most {{jump_reads}}.

Two fingers would read nearly all of Nova's {{nova_shard}}, about {{jump_gain}} as many.

{{figure: list-sizes}}

And the shorter the short list, the more it saves. Asha has about {{near_shard}} on each shard. To find who she and Nova both know, a shard opens that many blocks.

That's a saving, not a rescue. Reading Nova's whole slice from memory takes about a millisecond, so no page would break. But every shard would spend it, for each star in each search. Now the work follows the shortest list. The length of the others hardly matters.

It costs a little space for the signposts. And it needs one short list. A search for "dev" alone has none: it matches {{dev_matches}}.

## Step 6: Find the best few of a million matches {#best-first}

Someone types just "dev". {{dev_matches}} fit, and the page shows {{page_size}}.

> Think first: A search for "dev" matches {{dev_matches}}, and we show {{page_size}}. How can a shard avoid reading them all?

First we need a meaning for "best". Give everyone a fame score: how well known they are, going by how often their profile is opened.

| Option | Verdict |
|---|---|
| Each shard sends every match, and the server sorts them | Works at a cost: a million matches sent and sorted, to show a handful |
| Each shard reads all its Devs, and sends its best few | Works at a cost: little is sent, but a shard reads {{read_extra}} what it keeps |
| Put the best-known first in every list, and stop early | Our pick |

The middle one is a fair answer. But a shard has {{dev_shard}} named Dev, and it reads them all to send {{shard_take}}.

It does that for every such search, and {{peak_searches}} arrive in all. Our pick saves that reading.

When the nightly job builds a shard, it gives the shard's people new numbers, the best-known first. Every list on the shard is written in that order.

{{figure: dev-list@joined}}

{{figure: dev-list@known}}

The lists still share one order, so matching works exactly as it did. But now the first matches found are the best-known ones. A shard stops at {{shard_take}} and leaves the rest unread. Stopping once the best are surely found is **early termination**.

Each shard now has its own numbering, so numbers from two shards can't be compared. So a shard sends each match's real number, with its fame, and the server merges by fame. In our pictures, we keep the old numbers.

The cost is one order for everyone, fixed until the next build. And look at Dev Rao in {{fig:dev-list}}. He's now last, so this shard never reaches him.

## Step 7: Reach friends of friends {#two-hops}

Now Asha's own search: friends of friends who work at Acme. There's a list for Ben and one for Chen, but none for "friends of Asha's friends".

> Think first: There's no list for friends of Asha's friends. Would you store one for everybody, or build it when she asks?

Storing one for everybody works at a cost. It comes to {{two_hop_bytes}}, which is {{index_times}} the size of all our lists. And when two people connect, hundreds of stored lists change.

{{figure: two-hop-size}}

So make the list when she asks, in two rounds. A search that follows connections more than once is a **multi-hop query**.

Round one reads Asha's own connections from the database. They're saved together under Asha, so it's one quick read: Ben and Chen.

{{figure: two-rounds@round-one}}

Round two sends every shard one search: on Ben's list or Chen's, and on Acme's. Asha and the people she already knows are left out.

```json
{
  "on_all_of": ["works at Acme"],
  "on_any_of": ["friends of Ben", "friends of Chen"],
  "leave_out": ["Asha", "Ben", "Chen"],
  "send_best": 100
}
```

{{figure: two-rounds@round-two}}

Each shard reads its small slices of the friends' lists, and keeps the people who are also at Acme. Dev turns up twice, so he shares two friends with Asha. That count comes free.

The last line of the message caps what one shard sends back. When more people fit, a shard sends those who share the most friends with Asha, not the best-known.

Is it quick enough? Asha has {{avg_links}}, and each friend has about as many. That's about {{two_hop_people}}, or {{hop_shard}} on each shard. It's a rough figure, since friends tend to have more than the average. A server reads that from memory in well under a millisecond.

If one of her friends is Nova, the shard doesn't read Nova's slice. It looks up Acme's people in it, as in step 5.

The cost is two waits, one after the other. And round two carries the searcher's friends to every shard. Someone with more than {{hop_cap}} sends only the closest that many, so the message to one shard is at most {{hop_message}}. They may miss matches.

Keeping Asha's connections in a cache, a fast store of ready answers, would save round one. But each new friend must then refresh it, and round one is already the short one.

## Step 8: Put the right Dev first {#rank-for-asha}

Asha types just "dev". She means Dev Rao, a friend of two of her friends. Few people know him, so his shard stops long before it reaches him.

> Think first: Asha types "dev" and means a friend's friend whom few people know. Each shard sends its best-known Devs. What goes wrong, and what would you add?

Scoring the Devs that came back can't fix it, because Dev Rao never came back. Asking each shard for more doesn't either: he could be anywhere among {{dev_matches}}.

So ask for the people near Asha apart. The same message to the shards now asks two things: the best-known Devs, and the Devs among her connections and theirs.

The second list is short, because few people are near her. A shard can read all of it, so fame can't cut Dev Rao off. If too many fit even there, it sends her own friends first, then those who share the most friends with her.

{{figure: near-and-known}}

Stars are left out of the second list. Sharing Nova with someone doesn't make you close.

Then the server scores what came back for Asha. This second scoring of a short list, with facts about the person asking, is **reranking**. Say a shared friend is worth 10 points, the same city 5, and fame 0 to 20.

Dev Rao has two shared friends, her city and a fame of 1, so he scores 26. Dev Patel, a famous actor, has only his fame: 20. Dev Rao goes first. The real weights are tuned on which results people open.

The cost is that a plain "dev" now carries Asha's friends with it. It does the work of a friends-of-friends search too.

## Step 9: Keep up when Ivy changes jobs {#stay-current}

At 9:00 Ivy, a friend of Chen's, starts at Acme. The lists were built last night, so Asha's search won't show her until tomorrow.

> Think first: Ivy starts at Acme at 9:00. The lists were built last night. How does her change reach them within seconds?

| Option | Verdict |
|---|---|
| The app saves to the database and to the lists | Breaks: if it crashes between the two, they disagree, and nobody knows |
| Build the lists more often | Works at a cost: the whole index again each time, and still not within {{fresh_s}} |
| Copy the database's own changes to the shards | Our pick |

Ivy's phone sends the change to a profile server, which saves it in the database. That's the only place anyone writes.

A database already keeps a record of every change it saves. Copy that record, in order, to a log: a list of messages that only grows, such as Kafka. This is **change data capture**.

The log is filled from what was saved, so a crash between two writes can't leave a change behind. The copier only has to remember its place. If it ever loses that, the night's build puts the lists right.

Each shard reads the changes for its own people. It can't squeeze them into the big lists, which are packed tight with no gaps. So it keeps a small fresh part beside them: Ivy added to Acme, Ivy taken off Birch. A search reads both and puts them together.

{{figure: fresh-part}}

Each night's build starts from the database, which has the change too. So the fresh part starts again, nearly empty. A shard that restarts loads the last build, then reads the log from the point where that build was made.

The cost is a short delay, usually a few seconds. For that long, a search can miss Ivy at Acme, or still show her at Birch.

A copy that falls more than {{fresh_s}} behind is taken out of use until it catches up, and another copy answers. If every copy is behind, search carries on with older lists, and new things are found late.

A new job can wait a few seconds. A block can't.

## Step 10: Hide someone the moment they block you {#block}

At 9:02:00, Gus blocks Asha. At 9:02:01 she searches, and the shards haven't heard yet. Gus is third on her page.

> Think first: Gus blocks Asha, and she searches a second later. The lists don't know yet. What keeps him off her page?

{{figure: block-time}}

Making the log faster doesn't fix this. A shard that's behind or restarting would still show Gus, and a block has to hold every time. Keeping a ready-made list of who each person may see doesn't work either. It differs for every pair of people, and one changed setting rewrites millions of them.

So don't ask the lists. They only suggest people. Ask the database, last, just before the page goes out. Checking results after the search is **post-filtering**.

There may be far more matches than we can check. So the server first gives each match a rough score: the score from step 8, on what the shards sent. It passes the best {{check_batch}} to a permission check, which asks two things:

1. Is there a block between Asha and this person, either way?
2. May she see their profile at all?

The first would be slow if Gus's block sat only under Gus. We'd have to ask every person's shard. So a block is saved under both people, on both their database shards, before Gus's phone says "blocked". One read of Asha's own blocks then covers everyone on her page.

Each database shard has a main copy, which takes every save, and others that can trail a moment behind. The check reads only the main ones. So every search that starts after the phone says "blocked" sees it.

{{figure: answer@block}}

Why that many? It's five pages' worth, so a page still fills when most are dropped. If it doesn't, the server checks the next {{check_batch}}. After three batches it stops, and shows a short page.

At peak, with one batch for each search, the checks make {{check_reads}}. It sounds like too much for a database. But each person's facts sit on their own shard, so the lookups spread out: {{check_shard}} on each. One server answers about {{db_reads}} from memory.

Most of those lookups are for people who won't be shown, and that's the cost. If the check can't answer for someone in time, they're left out. If Asha's own blocks can't be read, she sees an error, never unchecked people.

## Step 11: Keep hidden facts hidden {#hidden-facts}

Back to the problem from the start. Fay hasn't blocked anyone, and Asha may see her profile. But only Fay's friends may see where she works. Asha searched for people at Acme, and there is Fay.

> Think first: Asha may see Fay's profile, but not where Fay works. Asha searched for people at Acme. Should Fay be in the results?

No. Leaving her job off the page isn't enough. Asha asked who works at Acme, so just being in the results answers her. Working out a hidden fact from what a system answers is an **inference attack**.

Leaving every hidden job out of the lists would stop it. But then Fay's own friends, who may see her job, couldn't find her by it.

So check the facts that put each person there, not only the person. Each match comes back from its shard with its reasons: works at Acme, connected through Ben.

The check asks two things of each reason. Is it true right now? And may Asha see it?

{{figure: reasons}}

Dev and Ivy pass. Fay's job fails, so Fay is dropped. Gus fails at the first question, so the rest is never asked.

{{figure: answer@hidden-facts}}

If Ben hid his connections, Dev would stay only because of Chen. And the server now scores again, on only the facts that passed. If Dev's city were hidden, it would earn him nothing. So the order of the people she sees rests only on facts she may see.

The same check catches a late list. Someone who left Acme a second ago is dropped, because it's no longer true.

The cost is more to carry and more to look up. A shard sends at most {{reason_friends}} with each match, and each friend's setting is a lookup too. If every match brought that many, one batch for each search would be {{check_worst}} on each database shard.

That's under what one server answers, but a second batch for everyone wouldn't be. So when the database is busy, the server stops after one batch, and some pages come up short.

And "two shared friends" on the page counts only friends who were sent and passed. It can be lower than the truth. And if the ones we sent are all hidden, we drop someone we could have shown. When unsure, hide.

The core is done. A page can still come up short when most matches are hidden, and Go deeper takes that on.

## The final design {#final}

Here's the whole system, and what each step added to it. A search goes in through the search server, and a change through the profile server.

{{figure: map}}

Two flows run through it. The first is Asha's search.

{{figure: flow-search}}

The shards do the finding, from lists that may be a few seconds old. The check decides, from the database. So a late list can hide someone for a moment, but it can't show someone it shouldn't.

The second is Ivy's new job on its way to the lists.

{{figure: flow-change}}

Her phone hears "done" at the third message, before any shard knows. Everything after that may be late, but the change itself is safe in the database. Here's what each part stores.

{{figure: stores}}

Only the database can't be rebuilt. If every list shard were lost, the build job would make the lists again, and search would be down until it finished.

## In the interview {#interview}

Spend your time where the interviewer will push: mixing names and connections, huge lists, and privacy. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what is searched, how many hops, how soon a change or a block shows |
| 9 | Steps 1 to 3: a table, a list for each word, the same lists for jobs and friends |
| 11 | Steps 4 to 6: splitting by person, long lists, stopping early |
| 9 | Steps 7 and 8: friends of friends, and the right Dev |
| 11 | Steps 9 to 11: changes, blocks and hidden facts |

Say early that the lists only suggest, and that a check decides at the end. It makes every later answer about privacy short.

Expect a push on one of these. Each is answered under Go deeper.

- What does a star's own search do?
- What happens when almost every match is hidden?
- The main copy dies just after a block. Does the block still hold?
- One shard is slow. What does Asha see?

What each level should show:

{{levels}}

## Recap {#recap}

One idea carried us: a friend list and a word's list are the same thing. Each later step asked one more thing of those lists.

1. Reading every row: make a list for each word.
2. Jobs and friends: they get lists too, in the same order.
3. Too big for a machine: split by person, so each shard decides alone.
4. One huge list: let the short one lead, and jump.
5. A million matches: best-known first, and stop early.
6. Friends of friends: two rounds, built when she asks.
7. The right Dev: ask for the people near her apart, then score.
8. Changes: a log and a small fresh part.
9. Blocks and hidden facts: a last check against the database, on every reason.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Inside one shard {#inside-shard}

A shard keeps a directory: for each word, job and person, where that list starts. Then come the packed lists, in blocks.

{{figure: inside-shard}}

The entries are small, but the directory isn't. Asha's connections leave about {{near_shard}} on a shard, and even so short a list needs its own line in the directory. That's why we count {{entry_bytes}} for an entry, about half of it for the directory.

People on a shard are numbered by fame, so a small table turns each fame number back into the person's real number. Someone who joined today has no fame number. They live in the fresh part until tonight's build, and a search reads all the fresh matches as well.

A new build goes in one copy of a shard at a time. A copy stops answering, loads the new slice beside the old one, and reads the log from where that build was made. Then it answers again, and the old slice stays for a while in case the new one is bad. The other copies answer meanwhile.

So the log must reach back to the oldest build a shard might load. We keep {{log_days}}, which covers two failed nights.

### When Nova is the one searching {#star-searches}

Nova looks for friends of friends at Acme. She can't send {{nova_links}} to every shard, so round one picks her closest {{hop_cap}}. "Closest" is a score kept with each connection, from messages, visits and how recent it is.

She may miss someone she knows only through a distant fan. We agreed to that: for a star, a good sample will do.

Some of her searches can run the other way. Say she asks for friends of friends at a firm of ten people. Start from the firm.

Round one asks the shards for the ten. Round two reads their connections from the database, and asks which of those people Nova is connected to. That's a few thousand lookups, and it misses nobody.

So the search server asks the shards for the size of each side, and starts from the smaller.

### Groups, pages and a third hop {#more-hops}

"Groups my friends are in" is the same two rounds. Each person has a list of the groups they're in. Round one finds Ben and Chen. Round two asks for groups on Ben's list or Chen's, and the count says how many friends are in each.

A third hop is different. Each hop multiplies, as {{fig:hop-growth}} shows.

{{figure: hop-growth}}

Round three would have to carry {{two_hop_people}} to every shard, and each shard would read a slice of every one of their lists. Together those reach about {{three_hop_people}}, counting repeats. Being that far apart says little about two people.

So we allow a third hop only from a small side, such as a ten-person firm. Otherwise the search keeps the closest {{hop_cap}} after each hop, and the page says it shows some of the matches.

### Hidden matches, and page two {#mostly-hidden}

Say nearly everyone at some company shows their job to friends only. Then nearly every match fails the check. The server tries three batches, and Asha gets a short page after a long wait.

So give the shards a hint. Split Acme's list in two when it's built: jobs open to all, and jobs for friends only. A job shown to anyone in between, such as friends of friends, stays in the first list and is left to the last check. A job shown to nobody goes in neither.

{{figure: audience-lists}}

The first list is searched as before. From the second, a shard keeps only people on Asha's own friend list. Ben and Chen don't work at Acme, so nobody comes back. Fay never reaches the check.

Blocks can go along as a hint too. The server reads Asha's blocks in round one, and the shards leave those people out.

Hints only save work. They come from lists that can be seconds late, so the last check stays as it was.

Now Asha taps "more". The server kept a note of her search for a few minutes: whom it has shown, and whom it dropped. It searches again with those people left out, and checks the next batch afresh. So nobody shows twice, and someone who blocked her since page one stays off page two.

Her phone gets only a ticket for that note, never the names of the dropped. If the note has gone, she starts again at page one. And the server stops after a few hundred people, since the note can't grow for ever.

### Why a block holds {#block-holds}

A block is two writes, on two database shards. Gus's phone says "blocked" only when both are saved.

The half under Asha is saved first, because that's the one her searches read. If the profile server crashes after it, Gus is already hidden from her. The phone gets no answer and sends the block again, and saving a block twice changes nothing. If the phone never tries again, the saved half still goes through the log, and a small job that reads it saves the other half.

Next, a machine dies. Behind each main copy is a second one that gets every write. The main copy says "saved" only once the second has the block too.

{{figure: block-failover}}

When the main copy stops, the second takes over, and it has the block. If it copied a moment later instead, a block could vanish with the machine.

What if the main copy is only cut off, and still running? It could go on answering "no block". So it holds a lease, a right to answer that runs out unless it's renewed. The second copy takes over only after that lease has run out, with a margin for clocks that disagree.

And the second copy may be the one that dies. Then a block isn't saved until another copy has caught up. Gus's phone says "try again", not "blocked". A third copy kept ready makes that wait short.

Don't put a cache in front of blocks without care. A search can read "no block" from the database just before Gus's block lands, and write that into the cache just after. Then the old answer stays. Give each person's blocks a version number, and never let an older version replace a newer one.

A search already under way when the block lands may still show Gus. We promised the next search, not this one. His profile page runs its own check, so opening it shows nothing.

With servers in several regions, the check still asks the main copy of Asha's blocks. Keep it in the region where she lives, and that read is short.

### One slow shard {#slow-shard}

Say a shard is slow for {{slow_share}} of searches. Every search asks {{shards}}, so {{slow_searches}} of searches meet at least one slow shard. The rare case is now the usual one.

So round two has two timers. After {{hedge_ms}}, the server asks another copy of any shard that hasn't answered, and takes whichever comes first. That's a **hedged request**. At {{hop_two_ms}} it stops waiting.

Round one stops at {{hop_one_ms}}. If Asha's friends can't be read by then, a search by name goes on without them, and the page says so. A search for friends of friends shows an error.

{{figure: time-budget}}

With everything slow at once, a page takes {{slow_total}}, or {{slow_twice}} if it needs a second check. That's inside {{page_ms}}, with room for a third.

If a shard misses the cut-off, its people are missing from this page. Asha might not see Dev this time, and the next search finds him. If many shards are missing, the page says so.

One server answers about {{server_rate}}. To take the peak, with one copy to lose and one being swapped, each shard needs {{copies}}. That's {{list_servers}} in all.

A hedged request adds a little load, so cap them at a few in every hundred.

### Choosing the weights {#scoring}

Ten points for a shared friend is a guess. A shared friend with 50 connections says you move in the same circle. A shared friend like Nova says almost nothing. So each shared friend should count for less, the more connections they have.

Learn the weights from what people open. Each search leaves a small record: what was shown, in what order, and what was opened. A model then finds the weights that would have put the opened result higher.

People open what's on top, just because it's on top. So shuffle the first few results for a small share of searches, and learn from those.

Someone who joined today has no shared friends and no fame. Their city and company still count, and a full name usually finds them.

Watch two things: how often a search ends with something opened, and how far down the page it was.

### Other ways a search can leak {#other-leaks}

**Counts.** "About 12 results" counted before the check tells Asha there's someone hidden. Count only what passed, or say "more".

**Two searches.** If "Fay" finds her and "Fay, not at Acme" doesn't, the gap gives her job away. Treat a fact Asha can't see as unknown, and let an unknown fact never decide a "not".

**Who gets checked.** The rough score uses facts nobody has checked yet. So a hidden city can still nudge someone into the first {{check_batch}}, or out of it. It never shows on the page. Splitting lists by who may see them, as above, removes most of it.

**Groups.** A group can hide its members. Then "groups Ben is in" needs two yeses: Ben shows his groups, and the group shows its members.

**Two owners.** Ben and Dev's connection belongs to both. If either hides it, it's no reason to show anyone.

Test it with a searcher who should see nothing. Give a test account no friends, and have some test people block it. Run thousands of searches as that account every day. Any result with a hidden reason is an alarm.
