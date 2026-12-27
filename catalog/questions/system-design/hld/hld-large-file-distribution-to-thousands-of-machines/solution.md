## The question {#question}

A company has one very large file, such as a disk image or a set of maps. It must reach thousands of machines in data centres around the world, and every copy must be exact. Some machines will be off, slow or faulty when it goes out. Design the system that gets it there, and that shows operators how far it has got.

{{figure: question}}

Ines looks after a company's map data. On Tuesday at 10:00 she has a new file ready in Dublin, called Atlas 12. We'll follow it to one data centre, Pune, and mostly to four machines there: Pune 1 to Pune 4.

Here's one problem to keep in mind. The four machines are passing around a file cut into four pieces, A to D. Everyone asked for A first, then B, and {{fig:after-four}} shows what they hold. What can they still give each other? Step 6 answers it.

{{figure: after-four@file-order}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How big is the file, and how many machines need it? | {{file_bytes}}, on {{machines}}: five data centres with {{dc_machines}} each. It starts in one of them. |
| How soon must they have it? | Within an hour, for every machine that is switched on. Each may use its copy as soon as it is ready. |
| How fast are the links? | The source can send {{source_bw}}. The copy may use {{link_bw}} of the link into each data centre, and {{machine_bw}} of each machine's own link, each way. The rest is for live traffic. |
| Can the file change while it is being copied? | No. A changed file is a new version with a new name, such as Atlas 13. |
| Is there room on the disks? | Yes, for the old version and the new one side by side. |
| Do we expect attackers inside our network? | No. Expect broken disks, bad memory, dropped links and machines that are off. |
| What about a machine we can't reach? | It must not hold up the others. It gets the file when it comes back, and operators can see it is missing. |

So the system must do four things:

- Put an exact copy of the file on every machine.
- Prove each copy is exact before any program can open it.
- Carry on when a machine or a link fails, without starting again.
- Show operators which machines are ready, still copying, stuck or silent.

Two limits come with that. The source should send the file a handful of times, however many machines there are. And the copy must stay inside its share of every link, so live traffic doesn't notice.

We're not building the file, keeping old versions for years, or deciding when programs switch to the new one. And we only serve the company's own machines, not customers' phones.

## The numbers that matter {#numbers}

Four numbers set up the problem. The first two say how much has to move.

- Each machine must take in {{file_bytes}}. The whole question is who sends it.
- All the copies together are {{fleet_bytes}}. No single sender can send that in an hour.

The other two say how long that takes, at worst and at best.

- One source sending every copy needs {{direct_days}}. That's what we have to beat.
- One machine taking in the file at its own limit needs {{floor_min}}. No design can be faster.

Speeds are in gigabits a second, or Gbps, and files are in bytes. A byte is 8 bits, so 2 Gbps moves a quarter of a gigabyte each second.

{{all-numbers}}

## Step 1: Send the file to every machine {#one-source}

Atlas 12 is ready in Dublin, and every machine must have it. Start with the simplest design that does it.

> Think first: One server has the file, and every machine downloads it. How long does the last machine wait?

Put the file on one server, the source. Ines runs a script that signs in to each machine and starts a download. For ten machines, that's the right design, with nothing to build.

For ours, the source must send {{fleet_bytes}}, and at full speed that takes {{direct_days}}. Ines has an hour.

Running all the downloads at once doesn't help. They share one server's link, so a thousand downloads at the same time are each a thousand times slower.

The source is too slow. But is it the only thing that is?

## Step 2: Cross each long link once {#relay}

Suppose we buy a source ten times faster. Pune would still wait for days.

> Think first: With a source ten times faster, what still stops a thousand machines in Pune?

The link into Pune. It carries the same file {{dc_machines}} times over, one copy for each machine. That's a fifth of all the copies, over a link where we may use a fifth of the source's speed. So the link alone needs {{direct_days}} too.

{{fig:long-link}} shows it at the top.

{{figure: long-link}}

So send one copy into Pune, and hand it out there. A **relay** is a server in the data centre that downloads the file once and gives it to the machines beside it. It passes bytes on while it is still receiving, so nobody waits for it to finish.

Starting the machines in groups, at different times, wouldn't have helped. Just as many copies cross the link, so the last machine is no sooner. With a relay the file crosses each long link once. The source sends {{source_out}} in all, not {{fleet_bytes}}.

It costs one more server in each data centre, and everyone there depends on it. The relay also has the source's old problem, only smaller. It sends the file {{dc_machines}} times, and that takes {{relay_h}}.

## Step 3: Cut the file into chunks {#chunks}

Everyone in Pune shares the relay, so a download takes {{relay_h}}. Pune 2 restarts when it is halfway. It starts again from the first byte, and {{lost_h}} of waiting is gone.

> Think first: Pune 2 restarts halfway through a long download. What does it need to have written down to carry on?

It needs to know which parts it already has. So cut the file into **chunks**: fixed-size pieces of {{chunk_bytes}}, numbered from the start. Pune 2 asks for each chunk by its number, and writes it at its place in the file.

It also keeps a small record on disk of the chunks it has. After a restart, it reads the record and asks for the rest. {{fig:half-way}} shows both ways, with the file cut into four.

{{figure: half-way}}

The order of two writes matters here. A chunk goes into the record only after its bytes are safely on disk. If the record came first, a power cut between the two would leave a chunk that is listed but was never written. Nothing would ever fetch it again.

Writing down only how many bytes have arrived would repair a restart too. But that works only while the bytes come in order. Numbered chunks can come in any order, even from several senders, and we'll need that next.

The cost is {{chunks}} to ask for and remember. The record can also run a little behind the disk, so a restart fetches a few chunks twice. That's harmless. But the relay still sends every chunk to every machine, and that is as slow as before.

## Step 4: Let machines pass chunks to each other {#share}

The relay needs {{relay_h}}, and we have an hour. Meanwhile a thousand machines hold pieces of the file and send nothing.

> Think first: The relay is busy for {{relay_h}}. Who else in Pune could send Pune 4 a chunk?

Any machine that holds it. A machine with one chunk can send that chunk to one that lacks it, long before it has the whole file. This is **peer-to-peer**: the machines that want the file also send it to each other.

On each machine a small program, the agent, does the asking and the sending. The relay only has to bring each chunk into Pune once.

{{fig:four-machines}} runs it on four machines and four chunks. A turn is the time it takes to send one chunk. In each turn a sender sends one at most, and a machine takes in one at most.

{{figure: four-machines}}

The relay alone sends four chunks to each of four machines, so it takes 16 turns. When the machines share, they finish in six, and the relay sends only four chunks, one of each.

Turn 1 has one sender. Turn 2 has two, and by turn 3 all four machines receive at once. In turn 5 Pune 3 gets nothing, because it lacks only D. Pune 1 has the only D in Pune, and is busy sending it to Pune 2.

The relay brings in a different chunk each turn, and step 6 says why. Notice too that a bigger fleet doesn't make the copy slower. Each machine that joins wants the file, but it also brings a link to send with.

Now at full size. One machine needs {{floor_min}} to take in the file at its own limit. The machines will sometimes have nothing for each other, so we plan on half of their sending being useful. That gives {{copy_min}}, as {{fig:copy-time}} shows.

{{figure: copy-time}}

| Option | Verdict |
|---|---|
| More relays | Works at a cost: an hour takes at least {{relays_needed}} in every data centre, and they must fetch one copy between them |
| A fixed plan, where each machine feeds the next few | Works at a cost: fast while all are healthy, but a machine that stops cuts off everyone after it |
| Any machine gives any chunk it has to one that lacks it | Our pick |

More relays run into the long link again. If each of the {{relays_needed}} fetched its own copy, the link into Pune would need {{relay_copies_h}}. They could each fetch a part and swap. But that is already sharing, and the machines can do it without new servers.

The cost is that machines now depend on each other, and each one sends about as much as it receives. So the agent keeps the copy to {{machine_bw}} each way, and live traffic goes first.

One question is open. Pune 4 wants chunk C, and a thousand machines stand around it. Which of them has it?

## Step 5: Find out who has which chunk {#neighbours}

Pune 4 can't ask a thousand machines for C. One service could keep a list of who has what. But every machine gains every chunk, so the copy means {{updates}} to that list.

> Think first: One service could keep the list of who has which chunk. What happens to the copy when that service is slow, or down?

One server can keep up, if each machine bunches its news and sends it once a second. That's {{batched_ps}}. But every request for a chunk then waits on that one list, which is always a little old. When the service stops, the whole copy stops.

So split the question in two. A coordinator, one small service in Dublin, knows only which machines want the file. It gives each machine about {{neighbours}}, picked at random in its own data centre. Random picks spread the names, so no small group knows only each other.

Neighbours then tell each other directly which chunks they hold, and say so again when they gain one. All the machines sharing one file like this are a **swarm**.

{{figure: who-tells-whom}}

Could every machine tell every other instead? That works too, but each would hear {{all_tell}}, far more than it needs to find a chunk.

With about {{neighbours}}, one of them nearly always has something this machine lacks, and losing a few doesn't matter. Yet it's few enough to listen to: each machine hears {{news_ps}}, all tiny, and several can travel together.

Pune 4 may never hear of the first machine that held C. The chunk moves from neighbour to neighbour until one of Pune 4's has it. When some neighbours go quiet, Pune 4 asks the coordinator for more names.

The cost is that nobody has the whole picture. A machine sees only its neighbours' chunks, and what it knows may be a second old. That's fine: a neighbour asked for a chunk it doesn't have just says no.

Pune 4 now sees several chunks it could ask for. Which one first?

## Step 6: Ask for the rarest chunk first {#rarest}

File order seems natural: A, then B, then C. The problem from the start shows where it can lead. After four turns three machines hold A and B, and one holds A. Soon they all want the same next chunk, and only the relay has it.

> Think first: Three machines hold A and B, one holds A, and only the relay has C and D. Which chunk should each have asked for?

They have almost nothing left to give each other. So each machine looks at what its neighbours hold, and asks first for the chunk that the fewest of them have. Ties are broken at random. This is **rarest first**. A chunk that nobody nearby has is the rarest of all, which is why the relay brings in a different one each turn.

{{figure: after-four}}

{{fig:after-four}} puts the two side by side, after the same four turns. With rarest first, the whole file is already in Pune. Turns 5 and 6 of {{fig:four-machines}} finish it, with no help from the relay. The file-order run needs at least four more turns.

It protects us from two things. Machines rarely run out of chunks to trade. And a chunk held in one place is soon held in several, before that place can fail. If the relay dies after turn 4, our run still finishes, and the other never does.

Picking any missing chunk at random is simpler, and far better than file order. But a chunk with one holder can stay that way for a long time.

The file now fills in no useful order, so nothing can read it from the start while it arrives. That costs us nothing here, because no program needs the file before it is whole. And "rarest" is a guess from about {{neighbours}}, not a count of all Pune.

The copy is fast now. But every machine takes bytes from many others, and so far it believes all of them.

## Step 7: Refuse a chunk that doesn't match {#refuse}

In turn 4 Pune 3 passed chunk C to Pune 2, and all was well. Then Pune 3's memory went bad, and changed one byte of it. In turn 5 it sends C to Pune 4.

> Think first: Pune 3 sends a chunk with one wrong byte. How can Pune 4 tell, and what should it do next?

The network won't catch this. Its own checks cover the trip between two machines, and these bytes were wrong before they left. Pune 4 would keep the bad chunk and pass it on.

> Know first: a **hash** is a short fingerprint worked out from some bytes. The same bytes always give the same hash, and changing even one byte gives a different one.

So Ines doesn't just copy the file to the source. A publishing tool in Dublin works out the hash of every chunk first. That list of hashes is the **manifest**, and the hash of the manifest is the version's ID. {{fig:fingerprints}} shows the three layers.

{{figure: fingerprints}}

The coordinator tells each machine the ID of Atlas 12. We trust that ID, because it comes straight from the publishing tool and never through the swarm. A machine gets the manifest, {{manifest_bytes}} in all, and checks that it hashes to that ID.

Then it hashes every chunk as it arrives. Only a chunk that matches is written, recorded and offered to others.

{{fig:bad-chunk}} shows what Pune 4 does with the bad one.

{{figure: bad-chunk}}

After a second bad chunk from Pune 3, Pune 4 stops asking it, and tells the coordinator. If one machine refuses chunks from everybody, the fault is more likely its own.

One hash for the whole file, checked at the end, would find the damage too. But by then it has spread, and nothing says which chunk is wrong. With a hash for each chunk, one chunk was sent twice, not the whole file.

It costs some processor time on every machine, and a small list to send first. In return it no longer matters who sent a chunk, or whether that machine is healthy. A bad sender now costs bytes sent again, not a wrong copy.

Every chunk was right when it arrived. Is the file on the disk right?

## Step 8: Show the file only when it's whole {#whole}

Not yet. The map program on Pune 1 opens Atlas 12 while D is still missing. The name is right, and so is the size, because the space was set aside at the start. Where D belongs, it reads zeros.

> Think first: Every chunk of Atlas 12 matched when it arrived. Why might the file on Pune 1's disk still be wrong?

The check was on bytes in memory. The disk wrote them afterwards, and a disk can write badly.

So the agent fills a file with a temporary name. When it has every chunk, it makes sure they are on disk. Then it reads the whole file back and hashes every chunk again.

That read must reach the disk. An operating system keeps bytes it has just written in memory, in its page cache, and would answer from there. So the agent tells it to skip that copy.

A chunk that fails is fetched again and read back again. Only when all of them match does the file get its real name.

{{figure: names-on-disk}}

That last move is an **atomic rename**: a change of name that happens all at once. A program finds no Atlas 12, or all of it, and never half. A "done" file next to it would work too, but only if every program remembered to look for it.

Now the machine reports the ID it checked. That report is its proof. It says "every byte on my disk matched this version", not "my download ended".

The read-back takes {{readback_min}}. After {{copy_min}} of copying, a machine is ready about {{ready_min}} from the start, well inside the hour.

It costs one more read of the whole file, and room for it beside Atlas 11. And "ready" means right at that moment. A disk can still spoil the file later, and Go deeper comes back to that.

Each copy is now exact, or it isn't there. But one box can still stop all of Pune.

## Step 9: Carry on when the relay dies {#relay-dies}

That box is the relay. Suppose it dies after turn 3. Pune holds A, B and C, but D never came in. The machines trade what they have, and then all of them stop at three chunks of four.

> Think first: The relay dies before chunk D comes in. What do the machines in Pune end up with, and who should fetch D?

{{figure: missing-d}}

An ordinary neighbour can stop and little happens. After {{stall_s}} without an answer, a machine asks someone else for that chunk. The relay is different, because every new chunk comes through it.

If every machine then went to the source for D, a thousand would ask Dublin at once, and we'd be back at step 1. A second relay, waiting, would work. But it must notice the death, and learn which chunks never came in.

So we stop having a relay. The coordinator picks {{fetchers}} in each data centre, ordinary ones, as fetchers. It lends each one a share of the chunk numbers to fetch from the source.

The lower half of {{fig:missing-d}} shows a copy that starts this way. Pune 1 fetches A, Pune 2 fetches B, and so on. They hand their chunks to neighbours as before.

Why four, and not one? If one machine fetched everything, its death would stop every new chunk. Now it holds up a quarter of them.

Each share also comes with a speed limit. Without one, four machines could fill the link four times over. So each share may take {{fetcher_bw}} from the source, and together they keep to the {{link_bw}} we may use.

What if a fetcher dies too? A share is only lent. This is a **lease**: a job lent for a short time, which runs out unless it is renewed.

1. Every {{report_s}}, a fetcher tells the coordinator which chunks of its share have come in.
2. That news renews the lease, if the chunks come in at least half as fast as the other fetchers' do.
3. After {{silent_s}} without a renewal, the share goes to another machine, with its speed limit. The coordinator times this on its own clock, so no two clocks have to agree.
4. The new holder first asks its neighbours what they have. It fetches only what none of them holds.

Why look at the pace? A fetcher can be slow and still alive. With one new chunk every {{crawl_s}}, it would hold its share for {{crawl_h}}, and all of Pune would wait. If all four are slow, the link is the likely cause, and no share moves.

A fetcher that hears no renewal for that long stops by itself. But suppose Pune 4 only froze for a minute. It wakes, still thinks it holds the share, and finishes the chunk it was on. For a moment, two machines fetch the same thing.

That costs a few bytes, and it's safe. Both copies are checked against the same manifest, so they're the same chunk.

The coordinator now makes decisions, and that's the cost. So it keeps the shares in a database, and runs in more than one copy. The source serves only machines that hold a share.

If the link into Pune itself goes down, no share helps. The fetchers try again after waits that grow and are partly random, so they don't all come back at once. Until then, the swarm trades what is already inside.

Machines that stop during the copy are covered. What about one that was never there?

## Step 10: Reach a machine that was switched off {#switched-off}

Pune 9 was off on Tuesday. Ines's script tried to sign in, failed, and moved on. On Wednesday at 8:00 Pune 9 starts, still with Atlas 11. Nothing will ever tell it about Atlas 12.

> Think first: Pune 9 was off when Atlas 12 went out, and nobody remembers it on Wednesday. How does it get the file?

Turn it around: let the machine ask. Ines writes one line in the coordinator, saying which machines should hold Atlas 12, with its ID. That's the **desired state**, a written record of what each machine should hold.

Each agent asks "what should I hold?" when it starts, and every {{ask_s}} after that. If its disk doesn't match the answer, it joins the swarm like any other machine, with no chunks yet.

{{figure: day-late}}

The machines that finished keep answering for chunks. So Pune 9 finds neighbours a day later, and the source sends nothing. With so many senders and nobody else asking, it's ready in about {{alone_min}}.

The script is gone. It could have tried its failures again for a day, but someone must choose when to give up, and the script itself can die. Now if Atlas 13 comes out overnight, Pune 9 asks the same question and goes straight to it.

It costs a little delay: a machine learns of a new file up to {{ask_s}} late. And finished machines go on answering for chunks, until the desired state names a newer version. Until Pune 9 catches up, it has only Atlas 11, and programs there use that.

Pune 9 will be fine. But on Tuesday evening, how does Ines know it is missing?

## Step 11: Tell nearly done from stuck {#progress}

Each machine reports once its copy is checked, so Ines can count those. On Tuesday at 10:40 it's 96% of them, and it was 96% ten minutes ago. Is the copy nearly done, or will the last 4% never come?

> Think first: The page has said 96% for ten minutes. What would you need to see to know if that is a problem?

One number can't tell her. The other 200 machines may all be a minute from done. Or they may have nothing, and never get it.

The fetchers already report to the coordinator. Now every agent does. It sends a **heartbeat**, a small report, every {{report_s}}: which ID it is copying, how many chunks it has, and how many it has read back.

Now the page can put each machine in a group:

- Ready: its read-back passed.
- Copying: new chunks keep coming.
- Checking: it has every chunk, and is reading them back.
- Stuck: it reports, but for {{stuck_min}} it has neither gained a chunk nor read one back. Its reports then also name a few of the chunks it lacks.
- Silent: no report for {{silent_s}}.

{{figure: one-page}}

Now the last 4% has a meaning. A few machines are still copying or checking, and need only time. The silent ones will catch up when they are back. The 50 that are stuck need a person, and {{fig:one-page}} says where to look.

One is alone in Denver, so its own disk is the likely fault. The other 49 are in Sydney. A click shows they are all in the same two racks, the cabinets that machines stand in. That points to a switch, the box that connects a rack to the network.

Suppose instead that all of Pune were stuck, naming the same few chunks. Those chunks never came in, so look at the link, or the fetchers.

The table's bottom row adds up to the list of machines that should hold the file, not to the ones that happen to report. A machine that is off sends nothing. In an average of the reports it would vanish, and the page could read 100% while it has nothing.

All of this comes to {{reports_ps}}, which one server takes with ease. The coordinator keeps only each machine's last report, and the time of its last gain.

The cost is that the page lags a little. It learns that a machine is silent after {{silent_s}}, and that it is stuck after {{stuck_min}}. And silent doesn't mean broken: a machine cut off from Dublin may have finished long ago.

So when is the copy done? When every machine we can hear from is ready, and the rest are listed by name.

## The final design {#final}

Here's the whole system. The machines, the fetchers and the other machines are all the same thing: an ordinary machine running our agent. The rest is in Dublin.

{{figure: map}}

Two flows run through it. The first is one chunk on a normal day, from Ines to Pune 4.

{{figure: flow-copy}}

Most chunks pass through several machines on the way. The second flow is the machine that was off.

{{figure: flow-late}}

Nothing in it is special to a late machine. It's the same question and the same swarm, a day later.

{{fig:stores}} shows what each part keeps. A machine that restarts loses only what it held in memory: its neighbours' names and what they have. It asks for those again.

{{figure: stores}}

## In the interview {#interview}

Spend your time on who sends the bytes, and on what proves a copy. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how big, how many, how soon, how fast |
| 7 | Steps 1 to 3: one source, a relay in each place, numbered chunks |
| 13 | Steps 4 to 6: machines share, who knows what, which chunk first |
| 10 | Steps 7 and 8: a hash for each chunk, a read-back, a rename |
| 10 | Steps 9 to 11: a dead relay, a machine that was off, the page |

Open with one sum: the file times the machines, over one server's link. After that, do a sum only where it decides something. Leave time for "exact". A fast copy is half the answer, and the other half is how a machine knows its file is right.

Expect a push on one of these. Each is answered under Go deeper.

- One machine is waiting for its last chunk. Why, and what do you do?
- What stops the copy from hurting live traffic?
- Ines published the wrong file. How do you stop it?
- The coordinator is down. What still works?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server, and moved the slow place until there was none. Then we broke things one at a time.

1. One source is far too slow: it sends every copy.
2. A relay in each data centre: the file crosses each long link once.
3. Numbered chunks, with a record on disk: a restart costs little.
4. Machines pass chunks to each other, so more machines bring more senders.
5. A coordinator gives names, and neighbours say what they have.
6. Rarest first keeps everyone with something to trade.
7. A hash for every chunk: a bad one is refused, whoever sent it.
8. A temporary name, a read-back, then one rename.
9. Four fetchers with shares that run out, in place of the relay.
10. Each machine asks what it should hold, so one that was off catches up.
11. A page of machines in five groups, counted against the full list.

One idea carries the second half. Once a chunk can prove itself, every other mistake is cheap.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### How big is a chunk? {#chunk-size}

{{figure: chunk-sizes}}

Small chunks mean more hashes, a longer record and more news. With the smallest size in {{fig:chunk-sizes}}, every machine would hear {{small_news}} from its neighbours.

Large chunks waste more when one is bad or cut off. They also hold up sharing, because a machine can't check a chunk, or pass it on, until it has all of it.

Anything from about one to sixteen megabytes would do here. We pick {{chunk_bytes}}.

### The last few chunks {#last-chunks}

A machine asks many neighbours at once, so one slow neighbour doesn't matter. Near the end it does. If Pune 4 lacks one chunk and asked a slow machine for it, the whole file waits.

So for its last few chunks, a machine asks two neighbours for each. It keeps the first copy that matches and cancels the other request. That sends a few chunks twice, which is cheap when only a few are left.

{{figure: last-one}}

The senders need a rule too. Sending to all its neighbours at once would be slow for each. So a machine sends to a few at a time, about five, and lets the others wait. Every so often it gives one of those places to another neighbour, so that a new machine gets its first chunks.

### Slowing the copy, or stopping it {#slow-or-stop}

Each machine keeps to {{machine_bw}}. But a thousand of them sending at once can still fill the links between racks, where live traffic also runs.

So the coordinator doesn't pick neighbours purely at random. Most are in the same rack or a near one, so most chunks never cross those links. A few are from other racks, so that no rack is cut off from a chunk it lacks. The network also marks the copy as low priority, so live traffic goes first when a link fills.

The coordinator also holds the speed limits, and agents read them each time they ask what to hold. So Ines can slow every copy, or only Pune's, within {{ask_s}}.

Stopping works the same way. Say she published the wrong file. She sets the desired state back to Atlas 11. Each agent sees that it no longer needs Atlas 12, stops trading it, and deletes the temporary file.

A machine that had already finished deletes its copy as well, unless a program has opened it.

### A planned tree, multicast, or just relays {#other-ways}

A **planned tree** says in advance who feeds whom. The first machine feeds two, those feed two more, and so on, and each passes chunks on as they arrive. A machine that feeds two splits its sending between them. So even a healthy tree takes about {{tree_min}}, no better than our plan.

A chain, where each machine feeds just one, comes close to {{floor_min}}, the least possible. But then one stop cuts off everyone behind it.

{{figure: cut-branch}}

A tree has the same weakness, and {{fig:cut-branch}} shows it. A machine that stops cuts off all those below it, until someone changes the plan. A slow one slows its whole branch. With thousands of machines, some are always slow or stopping.

**Multicast** is one send that the network itself copies to many machines. But few networks between data centres allow it. Every machine must also receive at the same speed, and still fetch the pieces it missed some other way.

A plan suits a small, healthy fleet, because nobody has to ask who holds what. Often relays alone are enough.

With fifty machines in a data centre, one relay serves them all in a little over an hour. Two do it with time to spare. Sharing is worth its trouble only when the relay's sum fails.

### When Dublin goes dark {#dublin-dark}

**The coordinator is down.** Agents keep the names, the ID and the manifest they have. They go on trading, checking and renaming whatever is already in their data centre. But no new machine can join, and the page stops. The fetchers hear no renewal, so they stop too, and chunks that hadn't come in must wait.

We could let the fetchers carry on, since a repeat is harmless. But when the coordinator comes back, it may lend the same shares to others. Then twice as many machines would fetch, and the copy would break its limit on the link.

So the coordinator runs as several copies, over a database that is itself copied to a second place. If a crash loses the last few writes, a share may be lent twice for a short time. That costs some bytes, and every copy is still exact. A desired state could be lost too, so that write waits until both places have it.

**The source is down.** Chunks that already left keep spreading, and the rest must wait. But once the machines of one data centre hold the whole file between them, they can stand in as the source. The coordinator sees that when some of them are ready.

It then spreads the fetchers of the other data centres over several ready machines. Their speed limits are set again, to fit what the copy may use of that data centre's link out. One link now feeds all the others, so the copy is slower until the source is back.

That's safe, because the manifest says what every chunk must be, wherever it comes from.

### What "ready" proves, and for how long {#what-ready-proves}

"Ready" proves that at one moment, every chunk read from this disk matched the version's hashes. Three things can still go wrong.

A disk can spoil a file later. So each agent reads its files again slowly, over a week or so, and fetches any chunk that no longer matches.

The machine itself can be bad. Pune 3's memory changed one byte, and it could also spoil the check. A machine that others refuse chunks from is therefore marked on the page, even when it says it is ready.

And an agent can have a bug. So Ines can pick a few stretches of the file at random, and ask any machine for their hashes. Then she compares the answers with Dublin's.

The stretches start and end inside chunks, because the hashes of whole chunks are in the manifest, which every machine has. To answer, a machine must read the file itself.

Could two different chunks have the same hash? With a modern hash of {{hash_bytes}}, chance won't make such a pair.

### If someone inside is hostile {#attackers}

We were told not to expect attackers, but interviewers like to add one. The hashes already stop a machine that sends bad chunks. They don't stop someone who can publish. Whoever can change the ID in the coordinator can put any file on every machine.

So the publishing tool signs the ID with a **digital signature**, a mark that only the holder of a private key can make and anyone can check. Every agent has the public half, and refuses an ID without a good signature. Now breaking into the coordinator isn't enough.

The other question is who may read the file. Give each machine its own key and certificate, and encrypt every link. An agent then sends chunks only to a machine that proves it may hold this file.

### Sending only what changed {#next-version}

A month later, Atlas 13 changes a small part of the map. Most of its chunks may be the same as Atlas 12's.

The two manifests say which. Before an agent asks for a chunk, it looks for the same hash in Atlas 12's manifest. If it's there, the agent copies the chunk from its own disk, and checks it like any other.

This works well when a file is changed in place. It fails when one byte is added near the start. Then everything after it moves by one, so every later chunk holds different bytes, and every hash changes.

The cure is to cut where the content says so. The tool slides along the file and cuts wherever the last few bytes match a chosen pattern. An added byte then changes only the chunk around it. The cost is chunks of uneven size, so the manifest must also store where each begins.
