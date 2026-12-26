## The question {#question}

A team makes a game called Lantern. Every time someone changes the game, a machine makes a new build: all of its files, ready to run. People and test machines download these builds all day.

Most of a build's files are the same as in the build before. Design the store that keeps them.

{{figure: question}}

The store holds the same content only once, however many builds have it. Every download is checked, so nobody runs an altered file. And old builds must go, to free their space.

Keep one problem in mind. Monday's build and Tuesday's build both hold engine.bin, the same file byte for byte. We keep it once, as {{fig:who-uses}} shows.

Now Monday's build expires. May engine.bin go too? Step 8 answers that, and the four steps after it keep the answer safe.

{{figure: who-uses}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How much does the team build? | About {{builds_day}} a day, each about {{build_bytes}}. Most of a build is the same as the one before it. |
| Who downloads builds? | Test machines and engineers, about {{downloads_build}} for each build. |
| How long is a build kept? | {{keep_days}}. A release is pinned, and stays until someone unpins it. |
| Can a saved build change? | No. A fix is a new build. |
| What if a download is damaged on the way? | The engineer must never get the damaged file. Fetch it again, or say clearly that it failed. |
| May everyone who uses the store see every build? | Yes. It's one team. |

So the store saves a build's files, and gives them back by build and file name. Once it says a build is saved, all of its files can be downloaded until the build expires. Freeing space may be slow. Freeing the wrong bytes may never happen.

We're not running the builds, or building the disks underneath. Several teams who mustn't see each other's files can wait for Go deeper.

## The numbers that matter {#numbers}

If every build kept its own copy of every file, we'd hold {{raw_kept_bytes}}. Most of that is the same files again and again. So we store the same bytes once.

If every download fetched the whole build, {{download_peak}} would leave the store at the busy hour. Our network's link to the storage carries {{link_rate}}. So most of those bytes must not travel.

{{all-numbers}}

## Step 1: Save a build and get it back {#by-build}

A build machine has just made Monday's build. Noor, an engineer on the team, must be able to download its files tomorrow. By then the machine has been wiped for another build.

> Think first: What's the simplest store that lets Noor download Monday's files tomorrow?

Put the files in **object storage**: a service that keeps a file safely under a name, such as S3. It keeps spare copies of its own, so one dead disk loses nothing. Monday's engine.bin goes in as `monday/engine.bin`, as {{fig:two-folders}} shows.

{{figure: two-folders}}

Object storage knows names and bytes, and nothing about builds. So a small store service keeps the records, in a database. Each build has one row, with its name, its list of files and the day it expires.

To save a build, the tool on the build machine asks the service for upload links, each good for a few minutes. It sends the files straight to object storage with those links. Then it tells the service that the build is finished. Until then the build isn't listed, so nobody downloads half of one.

To download, Noor's tool asks the service for Monday's build. It gets the list of files, with a link for each. The bytes never pass through the service or the database, so both stay small.

But every build keeps a full copy of every file, changed or not. Tuesday's engine.bin is the same as Monday's, and now we hold it twice.

## Step 2: Name a file by its contents {#name-by-hash}

Over {{keep_days}}, those full copies come to {{raw_kept_bytes}}, and most of it is repeats.

> Think first: Two builds send the same file. How can the store tell, without comparing it with everything it holds?

| Option | Verdict |
|---|---|
| Treat files with the same name and size as the same | Breaks: fix one letter in a sentence, and name and size both stay. The old file would stand in for the new one |
| Compare each new file with every stored file | Breaks: every save would read the whole store |
| Name each file by a hash, a short value worked out from its bytes | Our pick |

A hash function turns any bytes into one short value. The same bytes always give the same value. Change one letter, and the value is completely different. With SHA-256, a widely used one, nobody has ever found two inputs that give the same value.

So hash the file, and use the hash as its name in object storage. This is **content addressing**: the name is worked out from the contents.

{{figure: same-name@landed}}

{{fig:same-name}} shows it, with the hash cut short to b07. On Monday the tool works out the hash of engine.bin, and saves the file as b07. On Tuesday another machine does the same, gets the same name, and lands on the copy we had. The two machines never talk to each other.

People still ask for engine.bin, not b07. So the list in the build's row now says which hash each file has. The tool reads the list, then fetches by hash.

{{figure: kept-bytes@name-by-hash}}

What we keep falls to {{whole_kept_bytes}}. What's left is mostly world.pak, one big file with every map, picture and sentence of the game. Something in it changes in every build, so every build still adds a new copy of it.

The cost is one more read of each file, to hash it. And a hash means nothing to a person, so the list is now the only way to find a file.

Tuesday's machine still sends all of engine.bin, though, only to land on the copy we had.

## Step 3: Skip uploads the store already has {#ask-first}

Tuesday's machine sends the whole build, {{build_bytes}}. Of that, {{unchanged_bytes}} is already in the store.

> Think first: Tuesday's machine holds a file the store already has. How does it find out before sending it?

A hash is tiny, so send the names before the bytes.

The tool hashes every file on the build machine, and writes the build's **manifest**: the list of its file names, each with its hash. The manifest is stored like any other file, in object storage under its own hash. The build's row now keeps only that one hash, and step 6 uses it to check the list.

The service gets a second table, with one row for every hash the store holds. That's how it can answer without looking in object storage. {{fig:ask-missing}} shows Tuesday's build with it.

{{figure: ask-missing}}

1. The machine sends all the hashes, the manifest's own included.
2. The service looks them up, and names the ones it lacks, each with a link. Here that's world.pak and the manifest.
3. The machine uploads those two, and skips engine.bin.
4. It reports what it uploaded.
5. The service checks that each one is really in object storage, then adds its row.
6. The machine asks to finish. The service saves the build only if every hash in the manifest has a row.

Line 5 matters. Suppose an upload failed, and the service added the row anyway. Every later build would be told "we have it", and would skip a file that isn't there.

It costs one more trip, and a table that must agree with what object storage holds.

So engine.bin is skipped. But one sentence changed in world.pak, and all of it is sent again.

## Step 4: Send only the part that changed {#chunks}

One sentence changed in world.pak, so it has a new hash. All {{bundle_bytes}} is sent and stored again, in every build.

> Think first: One sentence changes in a file of {{bundle_bytes}}. How do we avoid sending all of it?

Cut the file into **chunks**, pieces of about {{chunk_bytes}}, and name each chunk by its own hash.

Take one sentence in place of the whole file: "the lamp by the gate glows". Cut it every five characters, where `_` stands for a space. Now "glows" becomes "blows", as in {{fig:one-letter}}.

{{figure: one-letter}}

Only the piece with the changed word is new. The other five have the same bytes, so they have the same names, and they're skipped.

Everything from the last two steps now works on chunks: the table's rows, the questions, and what object storage holds. In the manifest, a file becomes a list of its chunks' hashes, in order. To rebuild the file, fetch them and join them. A small file is just one chunk.

We could send only the difference from Monday's file. But then Tuesday's needs Monday's, which could never go.

The cost is more pieces to track. A build is now about {{chunks_build}}, so a download is many small fetches, a few dozen at a time. Smaller chunks would resend less, but each one is a row to keep.

That edit was a lucky one, though: "glows" and "blows" are the same length. Most edits add or remove bytes.

## Step 5: Keep an insert from moving every cut {#cut-by-content}

Now someone adds one word, halfway into world.pak. Every cut after it moves along, so every later chunk holds different bytes. One word costs {{fixed_resent_bytes}}.

> Think first: A word is added halfway into world.pak. With cuts at fixed sizes, which chunks still match?

Only the ones before the word. The sentence shows why. Put "old" and a space in front of "lamp", and cut every five characters again.

{{figure: moved-cuts@every-five}}

No piece matches an old one. Smaller pieces wouldn't help, since every cut would still move. So don't cut by position. Cut after each space, and the cuts travel with the words.

{{figure: moved-cuts@at-spaces}}

One piece is new, and every other one matches. "the" comes twice, so it's stored once.

Real files have no handy spaces. So let the bytes choose where to cut. This is **content-defined chunking**.

Look through a small window, a few dozen bytes wide, that slides along the file as {{fig:cut-rule}} shows. At each place, work out a quick hash of just the bytes in the window. Where that hash ends in enough zeros, cut. Such a hash turns up by chance now and then: the more zeros we ask for, the rarer the cuts.

{{figure: cut-rule}}

A cut depends only on the few bytes in its window. So soon after the new word, the cuts line up again. From there on, the chunks keep their names.

A smallest and a largest size keep odd files from making tiny or endless chunks. Every machine must cut the same way, so the rule is part of the tool and has a version. Change the rule, and nearly every chunk is new once.

The build machine now slides a window over every byte, on top of hashing. In return, a usual build adds only about {{new_bytes}}.

All {{keep_days}} of builds now fit in {{chunk_kept_bytes}}.

{{figure: kept-bytes@cut-by-content}}

But a file is now joined from hundreds of chunks, sent by many machines. Can Noor trust the result?

## Step 6: Check every byte that comes back {#verify}

One letter flips on the way to Noor, and "lamp" arrives as "lump". Nothing in the download looks wrong.

> Think first: One letter flips on the way to Noor. How could her tool notice, with nothing extra sent?

The name is already the check. Her tool asked for a chunk by its hash. So it hashes the bytes that came, and compares the result with the name.

{{figure: lamp-lump}}

In {{fig:lamp-lump}} the chunk is just the word. Its name starts c98e, and the bytes that came give another hash. So the tool throws them away and asks again.

This is an **end-to-end check**: the machine that uses the bytes checks them. It covers every disk, cable and server from the moment the build machine hashed the chunk. The network's own checks cover one hop at a time, and say nothing about a bad disk.

The manifest is checked the same way, against the hash in the build's row. So one row leads to every byte of the build, as {{fig:chain-of-names}} shows. A file gets its real name on Noor's disk only when all of its chunks have passed.

{{figure: chain-of-names}}

The same check must run at the other end, on uploads. Say a build machine has bad memory, and sends wrong bytes under a good name. Every later build would be told "we have it", and skip the right ones.

So each upload link names the one hash it's for, and the service signs it, so nobody can change that. If the bytes don't match, object storage refuses them.

Hashing a whole build takes a few seconds, spread over the download. It can't do everything, though. A file damaged before it was hashed still passes. If the stored copy itself is bad, asking again won't help: the tool says which file failed, and never hands it over.

Downloads are safe now. There are also a great many of them.

## Step 7: Serve many downloads of one build {#near-copies}

If every download pulled a whole build from object storage, the busy hour would need {{download_peak}}. Our link to it carries {{link_rate}}.

> Think first: Every download pulls a whole build through one link. What can we keep closer, and could it ever be out of date?

We need a cache: a nearby copy, kept for speed. The usual worry is that the original changes, and the copy goes stale. Here it can't. The name stands for one exact set of bytes, so a chunk is **immutable**: it never changes once it's written.

So keep chunks wherever they help. {{fig:nearest-first}} shows where Noor's tool looks.

{{figure: nearest-first}}

First, her own disk. Each machine keeps the chunks it has used, up to a set size, and drops the ones unused longest. Noor has Monday's build, so Tuesday's costs her about {{new_bytes}}.

Test machines often start clean, though, and need every chunk. So next comes a shared cache inside our network. Only a chunk it lacks crosses the link, once, however many machines are waiting for it.

How big must it be? On a bad day every machine starts clean, and the cache sends all of the {{download_peak}}. One of its servers sends about {{cache_rate}}.

So it's {{cache_servers}}, with room to lose one. Together their disks hold the last week's chunks, {{week_new_bytes}}.

Which server has a chunk? The tool works that out from the hash, so the load spreads evenly. The rule is consistent hashing: if a server dies, only its own chunks move to the others, which fetch them again.

Would caching whole builds do? Compare what crosses the link in {{fig:busy-hour}}.

{{figure: busy-hour}}

Each build crossing once is {{whole_once_peak}}, and that fits. So chunks here are a trade, not a must. But a week of whole builds needs {{week_whole_bytes}} of cache disk, and Noor would fetch a whole build to get one sentence.

Nobody has to trust these copies, because the tool still checks every chunk. If one fails, asking for the same bad copy again won't help. So her disk or the cache drops its copy, and fetches a fresh one from the next place. The file fails only if object storage's copy is wrong too.

The cost is disk on every machine, and a cache to run. If the whole cache is down, the tool asks the service for links and downloads from object storage: slow at the busy hour, but still right.

So far, everything we save stays forever. And Monday's build is about to expire.

## Step 8: Know when nobody needs a chunk {#count-uses}

Here's the problem from the start. Monday's build expires, and its engine.bin is Tuesday's too. Delete all of Monday's chunks, and Tuesday's build breaks.

> Think first: Monday's build expires, and shares most of its chunks with Tuesday's. Which chunks may go?

| Option | Verdict |
|---|---|
| Delete chunks older than {{keep_days}} | Breaks: the engine's chunks are among the oldest, and today's build uses them |
| Now and then, read every kept manifest, and delete what none of them names | Works at a cost: it reads {{refs_kept}} each time, and builds that finish during the walk need care |
| Count the builds that use each chunk | Our pick |

Keep a count on every chunk's row: how many saved builds use it. This is **reference counting**. Saving a build adds 1 to each different chunk it holds, however often the build holds it. Dropping a build takes 1 off each of the same chunks.

{{fig:use-counts}} follows two chunks. b07 is engine.bin's, and it's in all three builds. d9c is a picture of an old lamp. It's in Monday's and Tuesday's builds, and nothing newer.

{{figure: use-counts}}

When Monday's build goes, both are still in use. When Tuesday's goes, d9c falls to 0, so it may be deleted. b07 stays: engine.bin goes only with the last build that uses it. A manifest is stored as a chunk too, with its own count, so it goes with its build.

A count is only as good as its updates. So the service saves the build and adds to its counts in one transaction: a set of database changes that all happen, or none do. If a machine sends its finish twice, the second finds the build already saved, and adds nothing.

A worker we call the cleaner does the other half. Every hour it drops the builds past their day, each in one transaction, and then deletes chunks at 0.

That transaction first deletes the build's row, unless the build is pinned by now. It takes the counts off only if it removed a row. So when two cleaners pick the same build, only one takes them off.

All of this needs builds and counts in one database. They fit: there are {{chunk_rows}}, small ones. A standby, a second copy of the database, is ready to take over.

The cost is the size of that transaction. A finish changes about one row for each of its {{chunks_build}}, and builds that share chunks wait for each other.

We assume a database changes {{row_rate}}, so a finish takes {{finish_seconds}}. At the busy hour a finish comes every {{finish_gap}}, and drops come about as often, so there's room. Each transaction takes its rows in hash order. Otherwise two could each hold a row the other needs, and wait forever.

A count of 0 says that no saved build uses a chunk. What about a build that isn't saved yet?

## Step 9: Leave a build in progress alone {#grace}

It's Friday, and a designer brings the old lamp back. That build, the lamp build, is still uploading. Its new chunks are in no saved build, so their counts are 0. The cleaner runs, and takes them.

> Think first: A build is halfway through its upload, and the cleaner sees chunks with a count of 0. What keeps them safe?

Give a chunk time before it may go: a **grace period** of {{grace}}. {{fig:half-uploaded}} shows it for the first chunk of the lamp build.

{{figure: half-uploaded}}

The upload is done long before the wait is over. By then the build is saved, and the count is 1.

So each chunk's row gets a second value, "unused since". The cleaner takes a chunk only when its count is 0, and it has been unused for longer than {{grace}}. Three events set that value to now:

1. The chunk's row is added, after its first upload.
2. Its count falls to 0.
3. The store tells a build "we have it".

The third is easy to miss. d9c fell to 0 on Thursday, when Tuesday's build went. On Friday the lamp build asks about it. The answer is "we have it", so the machine won't send it. But the cleaner could take d9c an hour later.

{{figure: unused-since}}

So the service restarts the wait before it answers, in the same transaction that finds the row. {{fig:unused-since}} shows d9c's value move from Thursday to Friday. Of the four rows, only f20 may go now. All of these times come from the database's clock, never a build machine's.

The build system stops any build after {{build_limit}}, so a normal upload fits many times over. The wait also covers Noor, if she's halfway through a build when it expires.

Adding to the counts when the upload starts would be worse. A machine that dies halfway never takes its counts back.

Waiting costs a little space: about {{day_new_bytes}} is always a day late. It's also still a guess. The build system can stop a build, but not a frozen machine that wakes up later and sends its last request.

## Step 10: Let a finish and a delete meet safely {#finish-or-clean}

That's what happens to the lamp build. It's told "we have d9c", then its machine freezes for a whole day. It wakes on Saturday, and finishes just as the cleaner reaches d9c.

> Think first: The lamp build finishes at the very moment the cleaner removes d9c. How can either order come out right?

So far, each side looks first and acts after. The cleaner reads a count of 0, the finish adds 1, and then the cleaner deletes a chunk that's in use. A longer wait makes this rarer, but a machine can always sleep longer.

A result that depends on who comes first is a **race condition**. The way out is to decide at the moment the row changes.

```sql
-- the cleaner: the conditions are inside the delete
DELETE FROM chunks
WHERE hash = 'd9c' AND uses = 0
  AND unused_since < now() - :grace;

-- the finish, in one transaction with saving the build
-- (it locks these rows in hash order first)
UPDATE chunks SET uses = uses + 1
WHERE hash = ANY(:different_hashes);
-- fewer rows changed than hashes? undo everything, and name the missing ones
```

A transaction locks each row it changes, so one of the two gets d9c's row first. The other waits, then sees the row as it is now. Say the finish is first.

{{figure: finish-first}}

The count is 1 by the time the cleaner gets the row. Its conditions fail, and it removes nothing.

Now say the cleaner is first.

{{figure: cleaner-first}}

The row is gone, so the finish changes one row too few. It undoes everything, saves nothing, and names d9c. The machine still has the picture, so it sends it and finishes again.

We could refuse any finish from a build past its limit. That works if we keep when each build asked, and check it in the finish's own transaction. But a good build is thrown away for one chunk. And one lock on the whole store would make every finish wait for the cleaner.

Checking the rows holds whatever made the chunk go missing. The cost: a build that slept too long sends a few chunks it was told to skip.

The row is settled. The bytes are in object storage, though. No transaction in our database can reach them.

## Step 11: Never forget what to delete {#delete-list}

Say the cleaner came first. It removes d9c's row, then crashes before it deletes the bytes. That row was all we knew about d9c. Now nothing remembers those bytes, and we pay for them for good.

> Think first: The cleaner removes d9c's row, then crashes before it deletes the bytes. How does anyone find them again?

Deleting the bytes first is worse. For a moment the row would say "we have it" about bytes that are gone, and a build could finish on it.

So write the work down first. The transaction that removes the row also adds d9c to a delete list, a table in the same database. Both happen, or neither does. {{fig:half-done}} shows the same crash without the list, then with it.

{{figure: half-done@crash}}

{{figure: half-done@listed}}

The cleaner then works through the list. It asks object storage to delete the bytes, and takes the entry off once they're gone. After a crash the entry is still there, so the next run tries again. Deleting twice does no harm.

This is a **transactional outbox**: work for another system, saved together with the change that calls for it.

Comparing all of object storage with our rows now and then wouldn't replace it. A leftover looks just like an upload that has no row yet.

The list costs one more table, and a little space while object storage is slow. But the cleaner now tries again and again, so a delete can arrive very late.

## Step 12: Keep a slow delete off a new copy {#own-place}

The cleaner sends the delete for d9c, and it hangs somewhere on the way. Meanwhile the lamp build sends d9c again, and gets its row. Then the old delete lands, and removes the new bytes.

> Think first: The delete of d9c hangs, the chunk is uploaded again, and then the delete goes through. How do we protect the new copy?

{{figure: old-delete@one-place}}

{{fig:old-delete}} shows the damage. The row says we have d9c, the lamp build is saved, and the bytes are gone. That's the one thing we promised would never happen.

Checking for a new row before sending the delete won't save us, since the upload can land after that check. Nor will taking d9c off the list: the delete is already on its way.

The trouble is that both copies share one address. The hash names the content. It shouldn't also say where the copy lives.

So each upload gets a place of its own in object storage: the hash plus a random ending. The chunk's row says which place holds its bytes now. The delete list holds places, not hashes.

{{figure: old-delete@own-place}}

The lamp build's d9c sits at a new place. The old delete names the old one, so it can come as late as it likes.

The cost is one more lookup, from hash to place. The caches still go by hash, so they ask only on a miss. And for a while there may be two copies of d9c.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Tuesday's build is saved.

{{figure: flow-upload}}

1. The tool cuts each file by its content, hashes each chunk, and writes the manifest.
2. It sends all the hashes, the manifest's own included.
3. The service marks the ones at 0 unused since now. It names the missing ones, each with a link to a new place.
4. The machine uploads those. Object storage refuses bytes that don't match their hash.
5. It reports each new chunk and its place.
6. The service checks that each place holds that hash, then adds the rows.
7. The machine finishes the build by naming its manifest.
8. In one transaction, the service adds 1 to each different chunk and saves the build. If a row is missing, it saves nothing and names the chunk.

Second, Noor downloads it.

{{figure: flow-download}}

1. Noor's tool asks the service for Tuesday's build, and gets its manifest's hash.
2. It asks the shared cache for the manifest, checks it, and lists the chunks not on her disk.
3. It asks the cache for those, by hash.
4. On a miss, the cache asks the service for the chunk's place.
5. The cache fetches the chunk from object storage, and keeps it.
6. The tool hashes every chunk. For one that doesn't match, the cache drops its copy and fetches a fresh one. Then the tool joins them into files.

Third, a build expires.

{{figure: flow-clean}}

1. The cleaner finds a build past its day that isn't pinned.
2. It reads that build's manifest, to know its chunks.
3. In one transaction, it deletes the build's row and, only if that row was there, takes 1 off each chunk. Those now at 0 are unused since now.
4. After {{grace}}, it deletes the rows still at 0, and lists their places in the same transaction.
5. It deletes each listed place from object storage, and retries until that works.
6. It takes the place off the list.

Each part stores this.

{{figure: stores}}

## In the interview {#interview}

Save time for the deletes. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how much, how long it's kept, whether a build can change |
| 7 | Steps 1 to 3: a first store, names by hash, asking before sending |
| 9 | Steps 4 and 5: chunks, and where to cut |
| 8 | Steps 6 and 7: checking bytes, and copies nearby |
| 16 | Steps 8 to 12: counts, the wait, and every way a delete can go wrong |

Expect a push on one of these, all answered under Go deeper.

- Why this chunk size? And what breaks at 100 times the builds?
- The files are compressed. Do you still save anything?
- A stored chunk goes bad, and a thousand builds use it. What now?
- Uploads die halfway. Who cleans up bytes that never got a row?
- The database is lost, and you restore last night's backup. What's wrong with it?

What each level should show:

{{levels}}

## Recap {#recap}

One idea carried the first half: name bytes by their hash. The second half paid for it, because a shared chunk has no owner.

1. The same file gets the same name, so it's stored once and skipped on upload.
2. Chunks, cut where the bytes say, keep a small edit small.
3. The name checks every download, and lets any cache serve it.
4. A count says when no saved build needs a chunk.
5. A wait protects builds in progress, and a check on the row settles the last moment.
6. A delete list remembers the bytes, and a place per upload keeps old deletes off new copies.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Chunk size, and many more builds {#chunk-size}

Smaller chunks resend less for each edit, but every chunk is a row, a count to change and a fetch. The time to change those counts is the first limit we hit.

With chunks of {{small_chunk}}, one finish takes {{finish_small}}, and the next one is due after {{finish_gap}}.

{{figure: size-trade}}

Chunks of {{middle_chunk}} would just fit today, at {{finish_middle}} a finish and as much for each drop.

We start at {{chunk_bytes}}: an edit still resends little, and there's room to grow. The average size comes from the cutting rule: each extra zero bit we ask for makes cuts half as common, so chunks twice as big.

At 100 times the builds, a finish comes every {{many_gap}}, and takes longer than that. Three moves help, in this order.

1. Cut bigger chunks, so each finish changes fewer rows.
2. Count whole files. Store each file's list of chunks as a chunk of its own, and let a build count only those lists. A file that didn't change is then one count, not hundreds.
3. Split the rows over several databases by hash.

The second isn't enough alone. world.pak changes in every build, so its new list still costs {{finish_bundle}} a finish, and as much a drop. Together that's more than the gap.

Once the rows are split, a finish can't be one transaction, so the order matters. Add to all the counts first, then save the build. To drop one, remove the build first, then take the counts off. A crash in between leaves a count too high, which wastes space but breaks nothing.

### Files that hide what they share {#hidden-sameness}

Compress a file and then cut it, and one small edit changes everything after it, as {{fig:squeezed}} shows. Encrypting does the same.

{{figure: squeezed}}

So cut first, then compress each chunk, and name it by its plain bytes. Object storage receives the compressed ones, so the upload link is signed for the hash of the compressed bytes.

Before the service adds a row, a worker fetches the new chunk once, unpacks it, and checks the plain hash. Only new chunks need that, so it's about {{day_new_bytes}} a day.

Dates hide sameness too. Many tools write today's date inside an archive, so two equal builds differ. Build without dates, and list files in a fixed order.

Our {{new_bytes}} per build is an assumption, so measure it on real builds.

### One bad chunk, many builds {#bad-chunk}

If a stored chunk goes bad, every build that uses it is broken. Object storage repairs most damage itself. For the rest, a checker reads and hashes every stored chunk once a month.

{{figure: heal}}

When b31 doesn't match, the checker marks its row bad. From then on the service answers "we don't have it", and a finish treats it as missing. The next machine that has those bytes sends them to a new place. The row points there, and the old place goes on the delete list.

Until it's healed, downloads of files with b31 fail, and say so. The team is told which files are affected. The shared cache may still hold a good b31, so try that first.

### Uploads that never finish {#half-uploads}

A machine uploads a chunk, then dies before it reports it. Those bytes have no row, so nothing will ever free them. The same happens when two machines upload the same new chunk at once: only one place gets into the row.

So use the delete list again, before the upload. When the service gives out a link, it first writes the new place on the list, due in a day. When the machine reports the chunk, one transaction takes the place off the list and adds the row. Anything never reported is deleted when it's due.

The second of two machines finds a row already there. It uses that row, and its own place stays on the list. If the row is marked bad, it's the other way round: the row takes the new place, and the old one goes on the list.

One case is left: a report that comes just as the cleaner deletes that place. The cleaner first marks the entry as taken, in a transaction of its own. A report that finds its entry taken or gone is refused, and the machine uploads to a new place. The link itself stops working after a few minutes, so nothing lands after the delete.

### Losing the database {#lost-database}

While the database is down, no build can be saved or looked up. Build machines keep their files and keep trying. A download that already has its manifest carries on with the chunks on its disk or in the shared cache. For any other chunk, nobody can look up the place, so the tool waits, tries again, and says why.

A standby confirms every write before we answer, so it can take over with nothing lost. If we lose both, or a bad change spoils the data, we restore a backup. An old backup is wrong in two ways.

It misses the builds saved since, so those must be built again. Worse, it names chunks that have been deleted since. {{fig:restored}} shows one. The backup from day 1 has the chunk's row, and its bytes went on day 3.

{{figure: restored@at-once}}

So a place waits on the delete list for as long as we'd restore a backup, {{backup_days}}. The cost is about {{backup_wait_bytes}} of bytes nobody uses.

{{figure: restored@waiting}}

After a restore, stop the cleaner first. Then list what's in object storage, and check that every row's place is really there.

### Checking the counts {#check-counts}

A bug can leave a count wrong. Too high wastes space. Too low deletes a chunk that's in use. So once a week, a job counts again from the manifests.

It takes the builds and the counts from one snapshot of the database, a view of a single moment. So a build that finishes during the walk is in neither. The job reads each build's manifest, adds up the uses, and compares.

The walk must end within {{grace}}, or manifests it still needs may be gone. A count too low is an alarm: it stops the cleaner at once, until someone knows why.

For a count too high, take off only the extra that the snapshot showed: `uses = uses - extra`. Writing the recounted value would lose the 1 from any build that finished during the walk, and its chunk could be deleted. If a count falls to 0 here, it's unused since now.

### Several teams, and secrets {#other-teams}

"We have it" is an answer that leaks. If another team can ask about any hash, it can learn that a certain file exists here. So record which team has sent which chunk, and answer only from the asking team's own. The bytes can still be stored once.

The finish checks that record too, and accepts only chunks this team has sent. Otherwise a team could name another's hash in its own manifest, then download the chunk.

Say someone saves a password inside a build. Other builds may share that chunk, so dropping one build isn't enough.

Block the hash, so the service refuses it from then on. Find and drop every build whose manifest names it. Clear it from the shared cache at once. And change the password: machines that downloaded it still have it.

Hashes don't catch someone who can change a build's row to name another manifest. For releases, sign the manifest's hash with a key the store doesn't hold, and let the tool check that signature.

### Can two chunks share a name? {#hash-choice}

In theory, yes. With SHA-256, a bug in our own code is far likelier.

But for older hashes, such as MD5, people know how to make two different files with one value. An attacker could save a harmless chunk, then pass off a harmful one under its name. So don't use those. And put the hash's kind in the name, as in `sha256-c98e…`, so a new kind can come in beside it one day.
