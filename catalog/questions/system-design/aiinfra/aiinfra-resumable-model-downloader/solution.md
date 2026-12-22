## The question {#question}

A company runs an AI assistant from several regions. Its serving machines need model files that run to tens of gigabytes, and the network between regions drops often.

Build a downloader that puts a model on a machine and says when it's ready to load. It must carry on after a cut, prove the files are complete and unchanged, and keep many machines from overloading the source. And it must say what happens when a download never finishes.

{{figure: question}}

We'll follow one machine. Machine 17 is in the East region, and serves an assistant called Quillby. It is serving version 6.

The model team has just published version 7. Lena, on that team, looks after a name, `quillby-latest`, which people point at whichever version is newest.

One download sounds simple: ask for the file, write it, load it. We'll break that in the order it would really break.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is one model, and how many machines fetch it? | A model of {{params}} at 16 bits, so {{version_bytes}}, in several files. There are {{regions}}, with {{region_machines}} in each. |
| How fast is the network, and how often does it drop? | A machine may use {{fetch_bw}} for downloads. One connection to another region carries about {{conn_bw}}. Any connection has even odds of lasting {{half_life_min}}. |
| Where do versions come from, and can one change? | One origin store holds them all, and sends up to {{origin_bw}}. A published version never changes. A name can be moved to a newer version at any time. |
| Who decides what a machine fetches? | A scheduler. It names the version, and sends traffic for it only once the machine has loaded it. |
| Do all of a region's machines ever ask at once? | Yes. The link from a region to the others keeps {{link_bw}} for models. You may add servers inside a region. |
| How fast must it be? | No fixed target. A new machine, with no older version, costs {{machine_price}} and serves nothing while it waits. |
| What is on a machine's disk? | {{disk_bytes}} for models, on a disk that logs share. Keep the version that is serving and the one before it. |
| May every machine fetch every model? | No. A few teams have private ones. Be ready to show that no other machine gets them. |

A few words first. A model's **weights** are its learned numbers, one for each parameter, and they are nearly all of the file. The **origin store** is the one place that holds every version, far from the regions.

The **scheduler** is the service that decides which machine holds which model. The program on each machine that does the fetching is the **download agent**, or just the agent.

So we build an agent that puts one version on a machine, and carries on after a cut or a restart. Nothing loads a version until all of it is there and unchanged. A whole region can fetch the same version at once.

The agent says when a version is ready to load, and says so when it never will be. And only machines that may hold a model get it.

How well? A cut costs seconds of work, never the whole download. And the limit after which we call a download failed is one we can defend.

We leave out spreading a version over the whole fleet in waves, with machines passing it to each other. We leave out loading the weights into the accelerators, and sending a new version up to the origin.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{version_bytes}} in a version.** That's two bytes for each parameter. Over one connection it takes long enough for a lot to go wrong.

**{{half_life_min}} for a connection.** Half of all connections are cut before that. So any download outlasts its connections, and carrying on after a cut is the normal case.

{{figure: outlast}}

**{{region_machines}} in a region.** They can all want the same version in the same minute.

**{{link_bw}} into a region.** That's what the link keeps for models. It brings in one copy of a version quickly. One copy for every machine would take hours.

{{all-numbers}}

## Step 1: Ask only for the bytes still missing {#resume}

Machine 17 asks the origin for version 7 in one long request, which takes {{one_conn_min}}. But a connection has only even odds of lasting {{half_life_min}}, so this one is almost sure to be cut.

> Think first: The connection drops with {{first_cut}} of version 7 on disk. What does Machine 17 ask for next?

The simplest answer is to start again and hope. But every {{half_life_min}} the odds of still being connected halve, and this download needs more than four of those in a row. On average it takes {{whole_tries}} to get one through.

{{figure: drop@again}}

So keep what has arrived, and ask for the rest. Machine 17 looks at how far it got, and asks from the next byte on. This is a **byte-range request**: a request for part of a file, by the first and last byte it wants. Most file stores answer them.

{{figure: drop}}

Machine 17 has {{first_cut}}. It opens a new connection and asks for everything after those. The remaining {{left_bytes}} come over as many connections as it takes. An average download is cut about three times, and each cut costs a moment.

The cost is small. The source has to serve any part of a file, and Machine 17 has to know exactly how far it got.

So it finishes now, after {{drops_per_fetch}} on average. But one connection carries only {{conn_bw}}, and Machine 17 may use {{fetch_bw}}.

## Step 2: Fetch fixed chunks over many connections {#chunks}

One far connection carries {{conn_bw}}, and the machine may use {{fetch_bw}}. So it needs {{connections}} side by side. But "carry on from where I got to" means nothing when ten of them are filling one file.

> Think first: One connection can't fill what Machine 17 may use. How do ten share one download, and what does a drop cost?

Cut the version into fixed pieces of {{chunk_bytes}}, numbered from 1. Each is a **chunk**: one fixed piece of a version, with a number of its own. We lay the version's files end to end and cut them as one, so a chunk may cross from one file into the next. Version 7 has {{chunks}}.

{{figure: ten-lanes@start}}

The numbers nobody holds sit in a pile. Each connection takes the next one, asks for exactly that chunk's bytes, and writes them at the chunk's own place. Then it takes another.

{{figure: ten-lanes}}

In the picture, the connection carrying chunk 5 drops halfway. Number 5 goes back on the pile. The first connection to finish takes it, and the next one takes 11. So a drop costs at most one chunk, less than a second of one connection's work.

With all ten at full speed, the version takes {{alone_s}}. Each connection asks for its next chunk a little before the current one ends, so no time goes on waiting.

Why not ten equal parts, one for each connection? The slowest would hold up the end while the finished ones sit idle.

Why not fifty connections? Ten already fill what the machine may use.

The cost is that chunks land out of order, so a half-fetched file has holes. Its length no longer says how far we got. For now the agent keeps its list of finished chunks in memory.

Then the power goes.

## Step 3: Record a chunk only once it's safely on disk {#record}

Machine 17 loses power with more than half of version 7 fetched. When it comes back the files are there, full of holes, and nothing says which parts are real. It would have to fetch all of it again.

> Think first: The power can go at any moment. In what order do the chunk and its mark reach the disk?

Keep a small record on disk, with one mark for each chunk. Then the order is what matters.

{{figure: power-cut@mark-first}}

Say we mark chunk 701 and then write it. If the power goes in between, the mark is there and the chunk isn't. After the restart, the agent trusts the mark. The hole is never fetched.

Writing the chunk first isn't enough either. A write lands in the machine's memory, and reaches the disk a little later. The mark can get there before the chunk does.

So the agent first makes the disk store what was written. The call for that is **fsync**: it returns once the disk itself holds the data. Only then does the agent mark those chunks.

{{figure: power-cut}}

Doing that for every chunk means a wait for each. So we do it once a second:

1. Write chunks as they arrive.
2. Once a second, fsync what was written.
3. Write a new record beside the old one, with those chunks marked, and fsync it too.
4. Swap it in by giving it the old one's name, and make the disk store the swap.

Without its own fsync, the new record could come back empty after a power cut. With it, a crash leaves the old record or the new one, never half of each. So a mark can be behind the data, but never ahead of it.

Machine 17's record marks {{recorded}}. Since then a dozen more were written, and ten are on their way. After the restart it fetches the other {{refetch}}, so those twenty-two come twice.

At full speed the most it can lose is about {{crash_loss}}, or a little more if the disk is slow. That's the cost, under two seconds of work.

Machine 17 now finishes, whatever drops or restarts. But are these the bytes the model team published?

## Step 4: Check every chunk against a signed list {#manifest}

Two things go wrong at once. One chunk arrives with a flipped byte. And halfway through the download, Lena points `quillby-latest` at version 8. Machine 17 was asking by that name, so the second half of its chunks come from version 8.

> Think first: The name moves to version 8 halfway through. How does Machine 17 notice, or never get into it?

{{figure: moved-name@by-name}}

Both versions have the same shape, so every size is right. The model loads, and its answers are quietly wrong.

So when a version is published, write down exactly what it is. A **manifest** is that signed list: the version's ID, its files and sizes, and a hash of every chunk. A hash here is a cryptographic one, a short fingerprint that changes if any byte does. The model team signs the list with a key, so nobody else can alter it unseen.

The scheduler now asks for version 7 by its ID, never by a name that can move. That deals with Lena. Machine 17 fetches the manifest from a small store that holds them all. It checks the ID inside, and checks the signature with the model team's public key, which every agent carries.

Then it hashes each chunk as it arrives. If the hash matches the list, the chunk is written, and later marked. If it doesn't, the chunk is thrown away and asked for again. That deals with the flipped byte.

{{figure: moved-name}}

| Option | Verdict |
|---|---|
| Trust the encrypted connection and the file sizes | Breaks: both versions have the same sizes, and encryption only guards the bytes on their way |
| Send a tag with each request, naming the file we started on | Works at a cost: the source refuses if the name has moved, but a flipped byte still gets through |
| One hash for each whole file | Works at a cost: it catches any wrong byte, but only at the end, and then the whole file is fetched again |
| A signed list with a hash for each chunk | Our pick |

Checking is cheap. At full speed it keeps {{hash_core_pct}} of one processor core busy, so all {{chunks}} are checked as they land.

The cost is a signing key to keep safe. And the manifest proves only that these are the bytes they published, not that the model is any good.

Every chunk was right as it arrived. But the files sit in the folder the model server reads, half finished.

## Step 5: Show the version only when it's whole {#commit}

The model server is the program that loads a model and answers with it. It restarts when version 7 is 60% fetched. It opens the folder, finds files with the right names, and loads a model that is part weights and part holes.

> Think first: The model server may restart at any moment. When may it see version 7?

{{figure: two-folders@in-place}}

Fetch into a staging folder, one the model server never opens. When every chunk is marked, three things are left:

1. The agent reads the whole version from the disk, and checks each chunk against the manifest once more.
2. It moves version 7 from the staging folder to the ready folder, beside version 6, by one rename. Then it makes the disk store that too.
3. It tells the scheduler that version 7 is ready to load.

Why read it back? A mark says what was written, not what the disk kept. The read has to come from the disk itself, not from the copy still in memory, or it proves nothing.

On one disk, a rename is a single step. This is an **atomic rename**: a change of name that happens all at once, so nobody sees it half done. Before it, the model server sees no version 7. After it, a whole one.

{{figure: two-folders}}

Machine 17 reads its {{version_bytes}} back in {{readback_s}}, with {{readback_cores}} doing the checking. One chunk doesn't match. The agent clears its mark, fetches it, writes it and reads it again. Then comes the rename.

A "done" file beside the weights would nearly do. But every program that reads the folder must remember to look for it.

The cost is that every download waits {{readback_s}} longer. And version 7 sits beside version 6 on the disk until the switch.

One machine on its own now does everything we asked. At 9:00 the scheduler places version 7 on all of East.

## Step 6: Bring one copy into the region, not five hundred {#cache}

Alone, Machine 17 took {{alone_s}}. Now {{region_machines}} pull their own copies over the one link into East, and that link keeps {{link_bw}} for models. The last machine is done after {{no_cache_h}}.

> Think first: Three machines in East want the same chunk at the same moment. How many times should it cross the link?

{{figure: one-copy@each}}

Once is enough. Put a shared cache in the region: {{cache_nodes}} that keep a copy of every chunk they fetch. Machines ask the cache instead of the origin. When it fills up, the versions nobody has asked for lately go first.

A chunk's version ID and number decide which server keeps it. So everyone who wants that chunk meets at the same server.

But at 9:00 the cache is empty. Machines 17, 18 and 19 ask for the same chunk within a moment. A request for a chunk the cache doesn't hold is a miss. If each miss started its own fetch, three copies would still cross the link.

So the first to ask starts one fetch from the origin. The other two wait for that same fetch, and all three get its bytes. This is **request coalescing**: one fetch shared by everyone who asks for the same thing while it runs.

{{figure: one-copy}}

| Option | Verdict |
|---|---|
| Every machine asks the origin | Works at a cost: every copy crosses the narrow link, so a new region waits for hours. That is {{idle_direct}} of idle machines, against {{idle_cache}} with a cache |
| A cache that starts a fetch for every miss | Breaks: at 9:00 every request is a miss |
| Machines pass chunks to each other | Works at a cost: it goes further than any cache, but serving machines must now send too, and someone has to plan who sends to whom |
| A shared cache where the same miss is fetched once | Our pick |

Now all of version 7 crosses the link in {{fill_s}}. Call that the fill. After it, the cache servers' own speed is the limit. Each can send {{node_bw}}, and we plan on {{cache_use}} of that, to leave some spare.

Shared among all of East, that gives each machine {{region_share}}. So East has version 7 in about {{region_pull_min}}, once the cache is full.

That holds only if all eight servers stay busy. If every machine began at chunk 1, they would all crowd the same few. So each one starts at a random place in the list.

What about the origin? With no cache it would have {{direct_requests}} open at once. The narrow links hold the total to a rate it can send, so it would survive. But it would send a copy to every machine, for hours.

Now it sends one copy to each region. A region's cache opens at most {{region_fills}} to it, all that its link can carry. With every region filling at once that's {{merged_requests}}, and the origin can serve {{origin_conns}} at full speed.

The cache checks each chunk against the manifest before it keeps it, so one bad chunk isn't handed to a whole region. Machines still check every chunk too, so nobody has to trust the cache.

The cost is eight servers in every region, busy mostly when a version is placed. And every machine in East now depends on them.

## Step 7: Leave a source that stops making progress {#silence}

At 9:04 Machine 17 has about {{done}} of its {{chunks}}, and East's cache goes silent. No connection closes, and no error comes. So the agent would wait all day.

> Think first: The connection is open and nothing arrives. What tells Machine 17 to give up on East's cache?

{{figure: quiet-line@gap}}

Watch progress, not connections. The agent keeps one clock: the time since a chunk last passed its check. It runs only while requests are open.

In this busy pull a chunk lands about every {{chunk_gap_s}}. If none does for {{stall_s}}, the agent leaves the source. That's a **stall timeout**: how long a download may go with no progress before it leaves a source.

{{figure: quiet-line}}

{{stall_s}} is many times the usual gap, and short beside the whole pull.

One longer wait is healthy, though. At 9:00 the cache is empty, and a chunk may have to wait for most of the {{fill_s}} the fill takes. So while its own copy keeps growing, the cache answers "coming" every few seconds, and that restarts the clock too. A cache that hangs says nothing.

Where does the agent go? To the cache of another region, West, which already holds version 7. The scheduler's request lists the caches to try. The origin is left alone, since every region's cache fills from it.

Machine 17 asks West for the {{missing}} it lacks. Neither the record nor the manifest names a source, so chunks from West would fit beside those from East. But none has come yet. West has to let Machine 17 in first.

Why count checked chunks, and not bytes? A source that sends only bad bytes looks busy, and this clock catches it. It doesn't catch a source that sends one good chunk just inside every {{stall_s}}, or says "coming" forever. Step 9 catches both.

The cost is distance. West is far away, over the same narrow link into East, and that carries {{rescue_machines}} at full speed. But the cache went silent for all of East at once. Half a minute later, they all turn to West together.

## Step 8: Retry at random, growing waits {#backoff}

All of East arrives at West with {{retry_burst}} at once. If West took them all, one chunk would take {{swamped_s}}. Every stall clock would run out first, and nobody would get anything.

So West has a limit for machines from other regions. It gives them places, {{rescue_machines}} at a time, and a place belongs to one machine until it has the version or goes quiet. The rest hear "busy" at once. West's own machines never need a place, since they don't use that link.

> Think first: West is full and tells all of East "busy". When does each machine ask again?

Say they all wait a second. Machines refused in the same second come back in the same second. West gets the same wave again and again.

{{figure: waves@same-second}}

Two changes fix that. First, each machine waits up to a ceiling that doubles with every refusal: one second, two, four, to at most {{backoff_cap_s}}.

Second, the wait is a random time under that ceiling, which breaks up the wave. Together these are **exponential backoff with jitter**: waits that double after each refusal, each picked at random up to that limit.

{{figure: waves}}

A refused machine asks again with one request, not ten. A wait is about half its ceiling on average. So once the ceilings are at the top, West hears about {{backoff_rate}}, spread out, and hardly notices.

Machine 17's stall clock doesn't run while it waits by choice. Between tries it also asks East's cache, and goes back there when that answers.

Why not a queue at West? Serving all of East over that link would take {{rescue_all_h}}, and a machine deep in the queue would hear nothing for most of that.

The cost is that a place can stand free for a moment before anyone asks. And the waits protect West. They don't rescue East. Give it twenty minutes or so, and West can finish about {{late_served}} of East's {{region_machines}}.

So most of East still has no version 7, Machine 17 among them. And the scheduler is counting on all of them.

## Step 9: Fail out loud after a deadline {#give-up}

Machine 17 retries politely, forever. The scheduler counts it as a machine that will soon serve version 7. It never will, and nobody comes to help.

> Think first: How long may a download take before Machine 17 calls it failed, and who hears about it?

Give every download a deadline. Too short, and healthy machines fail. Too long, and nobody finds out.

One machine alone needs under two minutes, so a few times that seems generous. It isn't. A whole region pulling through an empty cache is healthy too, and takes up to {{region_ready_min}}: the fill, the pull from the cache, then the read-back.

{{figure: deadline}}

| Option | Verdict |
|---|---|
| A few times what one machine needs alone, {{tight_limit_min}} | Breaks: every machine in a healthy region would fail |
| Retry forever | Breaks: slow and stuck look the same, so nobody acts |
| {{slack}} the slowest healthy pull, {{give_up_min}} | Our pick |

Three times leaves room for a slow link or a lost cache server. The start time is in the record, so a restart doesn't reset it. A new request from the scheduler does.

All along, the agent reports its state: fetching, checking, ready to load or failed, with the chunks done and the source. Past the deadline it says "failed", and why. Some things waiting can't fix, such as a version deleted everywhere. Those fail at once.

Ready to load isn't ready to serve. After the agent's report, the model server still has to load the version. So the scheduler asks the model server a **readiness probe**, the question "can you take traffic for this version?". The answer is no until version 7 is loaded. Until then Machine 17 goes on serving version 6, and its users notice nothing.

At 9:28 it reports "failed: no source", with {{done}} safe on disk. The scheduler sees most of East fail together, so it blames the region, not the machines. It leaves East on version 6, calls a person, and asks again once the cache is back. If one machine failed alone, it would move that machine's work to another.

The cost is that a machine that's truly stuck wastes up to {{give_up_min}} before it says so.

Now Machine 17's chunks are still on its disk, in case version 7 is asked for again. So are the leftovers of other failures.

## Step 10: Claim the disk before the first byte {#disk}

Machine 17 keeps versions 5 and 6, {{kept_bytes}} of its {{disk_bytes}}. Beside them there is room for {{partials_fit}} more. Leftovers of failed downloads fill that room, logs share the disk, and the next download stops near its end with nowhere to write.

> Think first: Failed downloads leave their chunks behind. How do we keep them from stopping the next one?

{{figure: shelf@full}}

Settle the space before fetching anything. The agent looks at what is really free, and then:

1. If a whole version fits, go to 4.
2. If not, delete leftovers of versions nobody wants. Then delete the oldest ready version, but never the one that is serving or the one before it.
3. If it still doesn't fit, fail at once and say why.
4. Claim the full size.

Line 4 is **preallocation**: claiming a file's full size on disk before any of it is written. Logs can't take that room later. They get a limit of their own, and a little of the disk stays free for them and the records.

{{figure: shelf}}

Now the scheduler asks for version 7 again. Three leftovers have claimed the free room, and one of them is version 7's own. The agent finds that space already claimed, keeps it, and starts a new deadline. It fetches only the {{missing}} it lacks.

When version 8 is asked for next, a leftover nobody wants is deleted first. Leftovers also go when the scheduler says no machine needs their version, or after a day untouched.

Why not delete everything as soon as a download fails? Version 7 would start from nothing. And cleaning up only when the disk is full is too late.

The cost is that a leftover takes a whole version's room, however little of it was fetched.

Machine 17 can now finish, carry on or fail. But East's cache still gives its chunks to anyone who asks.

## Step 11: Give a chunk only to a machine that may have it {#isolation}

The Payroll team has a private model, and it sits in the same cache as Quillby. Machine 90, also in East, may never hold it. But Machine 90 can ask for its chunks by ID, and the cache answers anyone.

> Think first: Machine 90 asks East's cache for a chunk of Payroll's private model. What should the cache check, and when?

{{figure: two-askers@anyone}}

Nothing we've built stops this. Hashes and signatures prove the bytes are right. They don't say who may have them.

The scheduler does know which machine may hold which model. So when it asks Machine 17 for a version, it hands over an **access token**: a signed, short-lived pass that says who may fetch what. It names one machine, one version and the time it runs out, which is the deadline. The machine shows it each time it asks for a chunk.

{{figure: two-askers}}

The cache checks the token before anything else. That means before it answers with a chunk it already holds, and before it lets a request join a fetch that's running. It checks the signature itself, so it needn't ask the scheduler. West's cache and the manifest store do the same, and the origin answers only the caches.

Each machine also proves which one it is as it connects, with a key of its own. So a token copied from Machine 17 is no use to Machine 90. That also makes it safe to keep on disk, beside the record. A restarted agent needs it to carry on.

| Option | Verdict |
|---|---|
| Version IDs nobody could guess | Breaks: IDs turn up in logs and on dashboards, so knowing one isn't permission |
| The cache asks the scheduler about every request | Works at a cost: always up to date, but downloads stop when the scheduler does |
| A cache of its own for each private model | Works at a cost: right where the law asks for it, but it's more servers in every region for a model few machines hold |
| A signed, short-lived token the cache checks itself | Our pick |

Machine 90 tries its token for Quillby on Payroll's chunk. The cache holds the chunk, and says no. It says exactly the same for a version that doesn't exist, so a refusal gives nothing away.

How would we show that no server forgets to check? A checker in every region asks each cache server, every minute, for chunks of a marked test model it may not have. It asks with no token, one that has run out, one for another version, and one that belongs to another machine. It asks for chunks the cache holds, and for ones it would have to fetch. Any chunk it gets rings an alarm. It also asks for one chunk it may have, since a server that refuses everybody would look perfect.

So a server that has stopped checking is known within about a minute. One that slips only now and then could take longer. So the caches also log who fetched what, and after an alarm we can say who got a chunk they shouldn't have.

The cost is a signing key, and a key on every machine, to look after. And a machine that loses its right to a model can still fetch it until its token runs out, up to {{give_up_min}} later. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, a normal download, from the scheduler's request to ready.

{{figure: flow-fetch}}

And the bad morning, when East's cache goes silent.

{{figure: flow-silent}}

Three small things hold it together: the manifest says what a version is, the record says how much of it is here, and the access token says who may ask.

{{figure: kept-where}}

## In the interview {#interview}

Spend most of your time on one machine and its disk. The boxes are easy. What gets asked about is the order of writes, and what each check proves. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: sizes, how often the network drops, who decides, who may fetch what |
| 10 | Steps 1 to 3: carrying on, chunks, the record |
| 8 | Steps 4 and 5: the manifest, the read-back, the rename |
| 12 | Steps 6 to 8: one copy a region, a silent source, retries |
| 10 | Steps 9 to 11: the deadline, the disk, who may have a chunk |

Work out early how often one download is cut. It shows why carrying on is the core.

Expect pushes on the size of a chunk, on one slow cache server, on a chunk that's wrong from everywhere, and on a scheduler that changes its mind. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with "fetch the file and load it", and broke it eleven times.

1. A cut connection: ask only for the bytes still missing.
2. One slow connection: ten of them, each carrying numbered chunks.
3. A power cut: mark a chunk only after the disk really has it.
4. A moved name and a flipped byte: ask by ID, and check every chunk against a signed list.
5. A server that looks too early: fetch to one side, read it back, then rename.
6. A whole region at once: one cache, and one fetch for each chunk.
7. A silent source: count checked chunks, and leave after a stall.
8. Everyone retrying together: a few places for outsiders, and random waits that grow.
9. A download that never finishes: a deadline from the slowest healthy case, reported.
10. A disk full of leftovers: claim the space first.
11. A machine asking for what it may not have: a signed pass, checked before every answer.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### How big is a chunk {#chunk-size}

A connection asks for a chunk, and waits one round trip for its first byte. To another region that's {{far_trip_ms}}. With small chunks, most of the time goes on that wait.

{{figure: three-sizes}}

At our size the wait would be {{chunk_wait_pct}} of a connection's time. Asking for the next chunk a little early hides it. Smaller chunks need more of that, and there are more of them to list, hash and mark.

Large chunks lose more at each drop. One late chunk also holds up the end of the whole download.

Could we finish a dropped chunk, and not fetch it whole? Yes, but it saves less than a second, and the first half can't be checked on its own.

### A restart, moment by moment {#restart}

When the agent starts, it first takes a lock on the staging folder. A lock is a claim only one program can hold. Without it, an old agent that hasn't quite died and a new one could both write there.

Then it reads the record. The record carries its own hash. If that doesn't match, the agent trusts none of the marks, and hashes everything in the staging folder against the manifest. That takes about as long as a read-back, and saves the download.

If the record is good, it still checks the newest marks. Some disks say "stored" a moment too early, and a power cut catches exactly those. It hashes the chunks from the last few records, and clears any that fail. Damage in older ones is caught by the read-back.

The read-back speaks only for its own moment, and the model server may load version 7 again weeks later. So the agent reads each ready version again every few days, slowly, and reports one that no longer matches.

How would you test all this? Kill the agent at random moments, many times, and cut the power on a test machine. After each one, let the download finish. The version must be right every time, and what is fetched twice must stay under the {{crash_loss}} we worked out.

### A chunk that is wrong from everywhere {#bad-chunk}

A chunk fails its check from East, and then from West. The agent stops there, since a third try would be no better. But is it the sources, or is it this machine?

Bad memory spoils good chunks from any source. So agents report failures by chunk, and the scheduler counts them across machines. If two machines on different hardware report the same chunk, the source is bad. If one machine is alone in its reports, it goes for repair.

Say a chunk goes bad in East's cache after some machines have it. Those machines are fine, because each one checked its own copy. On a report, the cache server checks its copy, drops it if it's bad and fetches it again. A server with many reports is taken out.

What if the signing key leaks? Then someone could sign a false manifest. The list of keys the agents carry can hold more than one. So the model team signs again with a new key, and the old one is taken off the list on every machine.

### When a cache server is slow or gone {#cache-servers}

Which server keeps a chunk? Taking the chunk's number modulo eight works until a server dies. Then almost every chunk changes server, and the cache is as good as empty.

**Rendezvous hashing** avoids that. Every server gets a score worked out from its name and the chunk's, and the highest score keeps the chunk. When a server is lost, only its own chunks move, an eighth of them.

The rest run at {{node_loss_pct}} of their speed on average, against the {{cache_use}} we planned on. Some hold a few more chunks than others, so the busiest may run flat out for a while.

A slow server is worse than a dead one. Say one server drops to a tenth of its speed.

{{figure: slow-server}}

Nothing trips the stall clock, because chunks from the other seven keep passing their checks. But connections that finish quickly take new chunks, and those on the slow server stay. Soon most of Machine 17's ten are waiting there.

So each request is watched too. When a chunk takes several times as long as usual, the agent drops it and asks the server with the next highest score. It also reports the slow one, which is taken out if enough machines agree.

### The scheduler changes its mind {#change-of-mind}

In ten minutes the scheduler asks Machine 17 for version A, then B, A again, B again, and then C. Messages can also arrive late, or out of order.

Each request carries a number that only goes up. The agent keeps the highest it has seen on disk, and ignores anything lower. So a late "fetch B" can't undo "fetch C", even after a restart.

Each version has its own staging folder and its own record. Going back to A carries on from A's chunks. Each switch costs only the chunks that were on their way.

At the end, C is being fetched, and the leftovers of A and B are still there. All three fit beside the two ready versions, since there's room for {{partials_fit}}. A fourth would push out the leftover that was wanted least recently.

### What a waiting region costs, and larger models {#cost}

Take a new region, whose machines have no older version to serve. Through the cache, waiting for its first model costs {{idle_cache}} of machine time. With no cache it costs {{idle_direct}}.

The cache servers cost {{cache_day}} in each region, so one placement on a new region pays for them for weeks. In a region that is already serving, the gain is time, and harder to price.

Now make the model five times larger. The pull, the read-back and the deadline all stretch five times, unless the cache gets more servers.

The disk is the real trouble. One version now fills all {{disk_bytes}}, so keeping two no longer works. Machines need larger disks, or must fetch the older version again to go back.

A new version often shares files with the last one. **Content addressing** names a piece of data by the hash of what's in it. If the cache and the agent name chunks that way, those the new version shares are already there.

It saves little when training changes every weight. And the access check must still go by version, since a hash alone says nothing about who may ask.

### Loading before the last chunk arrives {#early-load}

A new machine could load the first files while the last ones are still coming. That saves part of the wait.

So fetch the files in the order the model server loads them. Check, read back and rename each file on its own, so the server still never opens a half-written one. The machine takes traffic only when the whole version is in, since a model with missing layers can't answer.

There's a cost for the region. Machines no longer start at random places, so they crowd the same few cache servers, and the whole region's pull takes longer. It suits one new machine better.
