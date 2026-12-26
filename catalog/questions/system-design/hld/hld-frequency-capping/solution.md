## The question {#question}

Tess reads the web on her laptop. A tea company, Harbor Tea, pays for its ad to be shown, and it doesn't want to annoy her. So its ad may be shown to her at most three times in any 24 hours.

She meets the ad on a recipe site, a news site and a sports site. The next page has to show another one, whichever site or app it is, and whichever region the request reaches. Design the service that knows when she has seen an ad often enough.

{{figure: question}}

Here's one problem to keep in mind. A copy of what Tess has seen is kept in Europe, and another in the US, and each says she has seen the ad twice. Has she seen it twice, three times or four? Step 8 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Is the limit on one ad, or on everything an advertiser runs? | One ad. Each ad has its own limit, over an hour, a day or a week. |
| Does a day mean until midnight, or any 24 hours? | Any 24 hours. A few advertisers want midnight. That can come later. |
| How strict is a limit? | One extra now and then is fine. Making the page wait isn't. |
| Who chooses the ad? | Our own ad servers. Each request has about {{candidates}} that could fit. You tell them which ones this viewer has seen enough of. |
| How do we know it's the same person on two sites? | Every request carries our id for that browser or phone. Once she signs in, her phone and laptop should share one limit. |
| What if we can't read what a viewer has seen? | You decide, and tell us. An empty slot earns nothing. But a few advertisers would rather miss a showing than risk one too many. |

So the service tells an ad server which ads a viewer has seen as often as allowed. It counts each showing once, and lets it stop counting when its hour, day or week is over. It answers in every region, with a set rule for when it can't read its data.

It must also be quick: our checks may add at most {{check_ms}} to an ad request. While everything is healthy, a limit should rarely be passed. When something breaks, we should be able to say by how much.

We're not choosing the ad, handling budgets or billing, or spotting fake traffic.

## The numbers that matter {#numbers}

The busiest region gets {{region_requests}} at peak. If we looked up every ad that could fit, that would be {{lookups}}. So one read must cover all of a viewer's ads.

{{viewers}} see an ad in a week. What we keep about them comes to {{all_records}}, far more than one machine holds.

A trip to another region and back takes {{region_trip_ms}}. That's far longer than a check may take, so every region needs its own copy.

{{all-numbers}}

## Step 1: Check, show, then count {#one-count}

Tess opens a sports site, and the ad server has a slot to fill. It has to know whether Harbor Tea's ad may be shown once more.

> Think first: Tess has seen Harbor Tea twice today. What must be stored, and when should it go up by one?

Start with two parts. The cap service is what we're building: ad servers ask it, and pages report to it. Behind it is one store, which keeps a number under a name, its key, as Redis does. Here the key is a viewer, an ad and a day: "Tess, Harbor Tea, Thursday" holds 2.

{{figure: three-acts}}

{{fig:three-acts}} shows the three acts.

1. Check. The ad server asks the cap service how often Tess has seen the ad today. Two is under three, so it may be shown.
2. Show. The page gets the ad. When it comes on screen, the page sends a report.
3. Count. The cap service adds one.

An ad that really came on screen is an **impression**. It's what the advertiser pays for, so it's what we count. If we added one when the ad was chosen, an ad low on the page that Tess never scrolled to would use up a place.

For now we take "a day" to mean the calendar day. At midnight, the store deletes the count.

The check and the count are two moments, usually seconds apart, and in between the count is behind. A rate limiter, which stops a client from sending too many requests, checks and counts in one step. We can't, and most of what follows comes from that gap. But midnight goes wrong first.

## Step 2: Keep the times, not a count {#keep-times}

On Monday night Tess sees the ad at 23:30, 23:40 and 23:50. At midnight the count goes, and she sees it at 00:05, 00:15 and 00:25. That's six times in under an hour.

> Think first: Three just before midnight, three just after. What could we store so the limit holds over any 24 hours?

{{figure: late-night@count}}

The count was right for each day, but the limit is for any 24 hours. A count can't say when its impressions happened.

| Option | Verdict |
|---|---|
| Delete the count 24 hours after the first impression | Breaks: one at 09:00, two just before 09:00 the next day, three just after. Five in a few minutes |
| A count for each hour, adding up the last 24 | Works at a cost: an impression leaves up to an hour early or late. Good when a limit is in the hundreds |
| Keep the time of each impression | Our pick |

So keep the impressions themselves: for Tess and Harbor Tea, a short list of times. A check counts the times in the last 24 hours. Each one leaves on its own, exactly a day after it happened, and nothing resets all at once.

{{figure: late-night@times}}

At 00:05, the list holds 23:30, 23:40 and 23:50. All three are inside the last 24 hours, so the ad waits. At 23:30 on Tuesday the first one leaves, and the ad may be shown again.

A list is bigger than a number, but limits are small. A limit of three never needs more than the three newest times.

And nobody has to clean up. We give the list a **time to live** (TTL): a time set on stored data, after which the store deletes it by itself. It's as long as the ad's window, here 24 hours, and each write sets it again. Once the newest time is a day old, the whole list goes.

That leaves one list for each viewer and ad. The ad server has far more than one ad to ask about.

## Step 3: Check every ad with one read {#one-record}

Each ad that could fit has its own list to look up. In the busiest region that makes {{lookups}}, and one store machine serves about {{node_ops}}.

> Think first: The ad server has {{candidates}} that could go in the slot. How do we check them all without a lookup for each one?

| Option | Verdict |
|---|---|
| Ask for all the lists in one batch | Works at a cost: one message, but still a lookup for each ad, nearly all for ads she has never seen |
| Choose the ad first, then check only that one | Works at a cost: if it's at its limit, the ad server must choose and ask again, and its best ads are used up most often |
| One record for each viewer | Our pick |

Turn the key around. Keep one record per viewer, under her id, with every limited ad she has seen and its times.

{{figure: record}}

The cap service keeps every ad's limit in memory, and loads them again from a small table every {{reload_s}}. It reads Tess's one record, and answers with the ads she has seen enough of. In {{fig:record}} that's Oak Bikes. The ad server drops those ads, then chooses.

The check needs only Tess's id, so the ad server can send it while it's still finding the ads that fit.

{{figure: lookups}}

One thing from step 2 has to change. A record holds many ads, some with an hour and some with a week, and it's written to all the time. So its time to live can't clear out each ad's old times. Three small rules do:

- A check ignores any time whose window is over, like Nova Phones' in the picture.
- A write drops those times, and any beyond the newest few that the ad's limit needs.
- The record as a whole goes a week after its last write, since a week is the longest window.

A read brings back everything about Tess, but that's only about {{record_bytes}}. One read for each request is still more than one store machine serves. Step 6 splits the store.

So a check is one read. But are the times in the record right?

## Step 4: Count a report sent twice once {#same-id}

Tess's 09:00 impression is reported, but the reply gets lost. So the page sends the report again. Her record now shows 09:00 twice, and 12:30. At 18:00 she's refused an ad that she has seen only twice.

> Think first: The page can't tell a lost report from a lost reply, so it sends again. How do we keep that from counting twice?

The page is right to send again, or a report that really was lost would never be counted. And we can't drop a report because its time matches one we have: two slots on a page can really show the ad in the same second.

So give each showing an id. When the ad server chooses an ad, it makes an id, notes the time, and puts both in the page. The page's report sends them back. Say the 09:00 showing gets the id A.

{{figure: resend}}

The record keeps the id beside the time. In {{fig:resend}}, the second copy of A finds A already there and changes nothing. An id made once for one event, so that doing it twice counts once, is an **idempotency key**. It has to be made before the ad goes out: made when a report arrived, it would differ for each copy.

The time comes from the ad server's clock, not the page's or the store's. It's fixed once, so every copy of A says 09:00, wherever it lands. Ad servers' clocks are kept within a fraction of a second of each other, which is nothing against an hour.

The ad server also signs the id, the time, the ad and the viewer, with a secret it shares with the cap service. Without that, anyone could send made-up reports and use up a rival's ad.

It costs a few more bytes for each impression. And the time is when the ad was chosen, usually seconds before it was seen. An ad far down a page can be seen minutes later, and then it leaves the window those minutes early. That matters only for a limit over an hour.

So once the reports are in, the record is right. Until they are, it's still behind.

## Step 5: Reserve a place before showing the ad {#reserve}

At 18:00 Tess opens a sports page with two slots, top and side. Both ask at the same moment, both see two impressions, and both show Harbor Tea. That makes four.

{{figure: two-slots@both-read}}

> Think first: Both slots read "two seen" before either ad is on screen. How do we let only one of them through?

Reading again just before showing doesn't help: both can do that before either has reported. Locking her record is worse: the page may never report, and every other slot would wait.

| Option | Verdict |
|---|---|
| Let it slip, since one extra now and then is allowed | Works at a cost: pages with several slots are common, so it wouldn't be now and then |
| Have one request choose for the whole page | Works at a cost: it fixes this page, but not two tabs opened together |
| Hold a place in the store before showing | Our pick |

A held place is a **reservation**. When an ad server has chosen an ad with a limit, it makes one more call: "reserve C for Tess, if she has fewer than three". C is the id it just made.

The store counts her impressions and her live reservations, and adds C if there's room. The count and the add are a single step, and nothing else touches the record in between. That's what stops both slots from taking the last place.

{{figure: two-slots@one-step}}

The top slot gets the third place, as {{fig:two-slots}} shows. The side slot finds Harbor Tea full. Its call also named its next choices, so the store reserves the first one with room, Elm Shoes, without a second call.

Then one of two things happens to C.

- The ad is seen. The report comes in with the same id, and the reservation becomes an impression. The record is A, B, C.
- It never is. After {{reserve_s}} with no report, the reservation stops counting, and the place is free again.

So the check in step 3 is only a first look. The reservation decides.

That's one more call for each ad shown. And an ad that was chosen but never seen blocks its place for up to {{reserve_s}}. Some slots are sold in an auction, where most of the ads we offer lose. There, we'd reserve only after ours had won.

Everything about Tess is right now, but one store can't hold everyone.

## Step 6: Split the records by viewer {#split-viewers}

A record is small, but there's one for every viewer of the past week. Together they are {{all_records}}. A store machine has room for {{node_memory}}.

> Think first: The records need {{all_records}} of memory, and one machine has {{node_memory}}. What do we split them by?

Two structures save memory by letting entries share space. A Bloom filter remembers whether something was seen. A Count-Min Sketch is a small grid of shared counters. Both can sometimes say "seen enough" for an ad she never saw.

| Option | Verdict |
|---|---|
| Split by ad | Breaks: a check for Tess would ask nearly every machine, and a popular ad's machine would take all its traffic |
| Keep the records on fast disks | Works at a cost: cheaper, and most reads take well under a millisecond. But under this many writes a few reads are far slower, and the disks wear out |
| Shrink them, with a Bloom filter or a Count-Min Sketch | Breaks: neither can let one old time leave, and a filter can only guess at a repeat, sometimes wrongly |
| Split by viewer, in memory | Our pick |

Limits are small, so exact lists are short, and we can afford them in memory.

Split the viewers into many small groups, each one a **shard**. A hash turns a viewer's id into a number that looks random, and that number picks her shard. The shards are spread over the store machines, and we'll call each machine a node. {{all_records}}, at {{node_memory}} a node, makes {{nodes}} in each region.

{{figure: split}}

All of Tess's record is in one shard, so it's on one node. Her check is still one read. Her reservation is still one step in one place, as {{fig:split}} shows. The cap service keeps a small table of which node has which shard.

Memory sets the number of nodes, not traffic. Each one gets less than half of the reads and writes it can serve.

All of this is in one region, though, and our ad servers aren't.

## Step 7: Keep a copy in every region {#every-region}

On Saturday Tess turns on her work VPN, which sends her traffic out through her company's network, near our US region. So the US ad servers get her requests, and her record is in Europe.

> Think first: Tess's request comes in through the US, and her record is in Europe. The check has {{check_ms}}. What do we do?

{{figure: trip}}

The trip to Europe and back takes {{region_trip_ms}}, as {{fig:trip}} shows. So the US can't ask Europe, neither to check nor to reserve.

| Option | Verdict |
|---|---|
| One region has the records, and all the others ask it | Breaks: the trip alone is far too long |
| Keep each viewer only in the region they usually use | Works at a cost: far less memory, but a viewer who moves starts blind, and a region that stops takes its viewers' records with it |
| Every record in every region, copied after the answer | Our pick |

So every region keeps every viewer's record, and answers from its own copy. When Tess's record changes in Europe, the cap service saves it there and answers the page. Only then does it send the changed record to the other regions. If two versions meet, the one with the later time of change replaces the other.

Answering first and copying afterwards is **asynchronous replication**. No check, reservation or report ever waits for another region. Reservations aren't copied. They last {{reserve_s}} at most.

Each region pays for all {{all_records}}. And it hears about another's impressions about {{copy_s}} late. Until then, it can fill places that are already taken, so a viewer who moves in those seconds can get extras, at worst a whole limit's worth. Few people change region in the middle of a page.

But look again at that last rule. For {{copy_s}}, two regions can both change Tess's record. What was in the one that lost?

## Step 8: Merge two regions' records {#merge-copies}

At 10:00 on Saturday Tess saw the ad in Europe, D, and both copies know it. At 14:00:00 she opens a page, and Europe shows it again, E. Her VPN connects. At 14:00:01 the US shows it too, F.

Each region now has two, and she has seen it three times.

{{figure: two-copies@records}}

By step 7's rule, each region sends its whole record to the other. The US changed it last, so D and F replace D and E. E is gone from both copies, as {{fig:two-copies}} shows. At 19:00 she'd see the ad a fourth time.

> Think first: Europe has D and E. The US has D and F. What should each send the other, so both know she's seen it three times?

That's the problem from the start: two copies that each say two. A number doesn't say which impressions they share, and adding them up counts D twice.

| What to send | Verdict |
|---|---|
| The whole record, and the latest wins | Breaks: one of two changes made together is lost |
| "Add one" to a count | Breaks: a message sent again adds one again |
| A count for each region, added up | Works at a cost: it merges safely, but each count must still be split by hour to let old ones leave |
| The impression, with its id and time | Our pick |

So go back to 14:00:01, and this time send only what's new. Europe sends E, and the US sends F. Each adds what it's sent to what it has, and keeps every id once. Both end with D, E and F.

{{figure: two-copies@union}}

The order doesn't matter, and neither does a copy that arrives twice. Data that can change in two places and always merge to the same result is called a **CRDT**.

If the cap service sent E straight to the US and crashed on the way, the US would never know. So an impression travels on a log: a list on disk that only grows, kept on several machines. Kafka is a common one. Each reader works through it at its own pace, and can go back.

Every region has its own log, split by viewer the same way as the store. The cap service adds the impression to it, and only then answers the page. If it crashes first, the page gets no answer and sends the report again.

Every region also has its own writers, programs that read every region's log and add what they find to their own region's store. They share out the parts of the logs between them.

This is now the only way an impression gets into a record, at home too. It takes a writer a moment, and the reservation covers that moment.

A writer can stop too. It notes in the store how far it has read, but only after the store has the impression. After {{notice_s}} of silence, another writer takes over from that note. It may add the last few again, which changes nothing.

All this fits inside the {{reserve_s}} a reservation lasts. Go deeper covers writers that fall further behind.

Two regions can still pass the limit together inside those {{copy_s}}. The merge makes sure that the next check knows.

Tess's laptop is counted right now, wherever it connects. But she also has a phone.

## Step 9: Give her phone and laptop one limit {#same-person}

On Saturday evening the laptop is at its limit. At 20:00 Tess opens a game on her phone. The phone has its own id and an empty record, so Harbor Tea starts again, with G.

> Think first: Tess signs in on her phone, and now we know both devices are hers. What happens to the two records?

{{figure: two-devices}}

Where we know the person, use the person's id as the key. When Tess signs in on both devices with one account, the account service links both ids to her. The table from devices to people is called an **identity graph**.

The ad server already looks a viewer up, to choose ads that suit them. That lookup now returns the person's id too, so the check gains no extra call.

A new link also goes on the log. Each region's writer reads it, and adds the impressions in the phone's record to Tess's, by id. D, E and F meet G. That's four in 24 hours, so the ad stops on both, and the record keeps the newest three.

Some reports may still be on their way under the phone's own id. The writer looks up the link before it writes, so they land in Tess's record. And it joins the two once more a minute later, for any it wrote just before the link arrived. Joining twice does no harm.

We could leave the records apart and read both. But then a reservation would no longer be one step in one place.

Only people who sign in get one limit. For everyone else, each device has its own. Guessing from a shared home network is risky, since a wrong guess hides ads from someone who never saw them. And on a shared tablet, one person's impressions use up another's.

Every step so far could read the record. What if it can't?

## Step 10: Choose an ad when the record can't be read {#no-answer}

At noon on Sunday, the node with Tess's record stops. Her page is loading, and the check has no answer.

> Think first: The store doesn't answer, and the page is waiting. Do we show Harbor Tea or not?

The ad server gives each call {{call_ms}}, once, and then goes on without it. The same goes for the reservation. Trying again doesn't help: the node may be gone for minutes. The next region is too far away.

No answer isn't the same as "she has seen nothing", so it's a reply of its own. Each ad server knows what to do then. The cap service can't decide it, since it may be the part that has stopped.

We could show no ad that has a limit. But nearly every ad has one, so most slots would be empty, for every viewer on that node.

So for most ads, we go ahead as if she were under the limit. That's called **fail open**. An extra impression wastes a little money, and an empty slot earns nothing.

A few advertisers would rather miss a showing, and they mark their ad strict. Without an answer, a strict ad is skipped. That's the opposite, fail closed, and it applies to that ad alone. A strict ad is also skipped when the writers are more than {{reserve_s}} behind, because the record can't be trusted then.

{{figure: no-answer}}

An ad shown this way still has an id, and its report still goes on the log, so whatever Tess sees now is counted later.

Until her record is back, Harbor Tea can come up on every page she opens. Strict ads miss this node's viewers altogether. And strict isn't a promise: two regions in the same moment can still pass a strict limit.

The node will be replaced. What will the new one say about Tess?

## Step 11: Refill a node before it answers {#refill}

We keep a few spare nodes, running and empty, and one of them takes over. To it, Tess has never seen an ad. The same goes for all {{node_viewers}} whose records were on the old node. Each could see every ad up to its full limit again, strict ones too.

> Think first: A new, empty node takes over Tess's shard. It can answer in a millisecond. Should it?

No. An empty node is worse than one that doesn't answer. No answer sets off the rule from step 10. "She has seen nothing" sounds like a real answer, so nothing would notice, and a weekly limit would stay wrong for up to a week.

| Option | Verdict |
|---|---|
| Start empty, and fill up as people see ads | Breaks: it looks healthy and is wrong for days |
| Read a week of impressions from the logs | Works at a cost: it gets there, but far slower than copying the records |
| Keep a second copy of every node in the region | Works at a cost: back in seconds, but twice the memory |
| Copy the records from another region, and read the logs from there | Our pick |

So a node may answer only once it's full. Here's how that goes.

1. A coordinator, a small service that runs on several machines, gets a heartbeat from every node each second: a short "I'm here". After {{notice_s}} of silence, it gives the node's shards to a spare. It writes that in the table the cap service reads.
2. The spare copies those shards from the US, which has every record.
3. That copy says how far it had read in each region's log. The spare reads the logs from that place on. This is **replaying the log**: reading it again from an earlier place, to redo what was missed.
4. Until the copy is done and the logs are read, it answers "not ready". The cap service treats that as no answer.

{{figure: refill-time}}

That's about {{refill_min}} from the last heartbeat, as {{fig:refill-time}} shows. The copy and the reading run side by side, and may overlap. Both only add impressions by id, so nothing counts twice.

At 12:00 Tess's record had E, F and G still inside their 24 hours. The copy brings them back. The logs add H: Harbor Tea again, shown at 12:02 while her node was away. She has seen four, one over, and the next check knows it.

Perhaps the old node is only cut off. A node that can't reach the coordinator for {{notice_s}} stops answering by itself, so two nodes never both answer for one shard. It joins later as an empty spare.

While the spare fills, this node's viewers get no answer, so their limits can be passed. The reservations on the old node are lost as well, which matters for at most {{reserve_s}}.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Tess's second page on Thursday, when nothing fails.

{{figure: flow-check}}

The second is what happens when that ad comes on screen.

{{figure: flow-report}}

And this is what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the gap between the check and the count. It's what sets this question apart from a rate limiter. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: how strict, which windows, who chooses the ad, and the sizes |
| 9 | Steps 1 to 3: a count, then times, then one record a viewer |
| 10 | Steps 4 to 6: reports sent twice, two slots at once, splitting by viewer |
| 10 | Steps 7 to 9: a copy in every region, merging, one person's devices |
| 10 | Steps 10 and 11: no answer, and filling a node again |

Don't open with arithmetic. Each sum has a step: the lookups in step 3, the memory in step 6, the distance in step 7.

Say early that you'll allow a few extras, and why: an empty slot costs more than one impression too many. Each time you accept a gap, say how long it lasts.

Expect a push on one of these. Each is answered under Go deeper.

- The link between two regions is cut, or the writers fall behind. What happens to the limits?
- Where do the ten milliseconds go?
- What changes for a limit that resets at midnight, or covers a whole campaign?
- What if a whole region loses its records?

What each level should show:

{{levels}}

## Recap {#recap}

Midnight broke the count, so we keep the times. A repeat broke it again, so each showing has an id. Two slots broke the check, so a place is reserved first.

Too many lookups gave us one record for each viewer, and too much memory split the records. Two regions and two devices each hold part of the truth, so we merge them by id. When there's no answer, a rule decides, until a full node takes over.

One idea paid for most of it: keep the impressions themselves, each with an id and a time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### How far past a limit can it go? {#over-limit}

A check can only count what it can see. Here is each thing it can't, how long that lasts, and what gets through.

| What the check can't see | How long | What gets through |
|---|---|---|
| An ad seen after its reservation ended | until its report | one extra for each late report |
| An ad whose report never comes | the ad's whole window | one extra for each lost report |
| Impressions here, once writers are over {{reserve_s}} behind | until they catch up | up to a limit's worth every {{reserve_s}} |
| What another region showed | about {{copy_s}} | up to a limit's worth in each other region |
| Anything, while a node fills | about {{refill_min}} | each page can show the ad again |
| The other regions, when the link is cut | until it's back | up to a limit's worth in each other region, for each window |

A report is lost when the page closes before it gets through. If the cap service can't write to its own region's log, it uses another region's, since every region's writers read them all. The page can wait for that trip. If it fails too, the page keeps trying while it's open.

Late writers cost more. A reservation ends after {{reserve_s}} with its impression still not in the record, so the place looks free. We get an alert long before that, when a writer is {{notice_s}} behind.

The last row can go on longest. Every region goes on with its own copy, so someone who stays in one region notices nothing.

{{figure: cut-link}}

Tess, moving between two, can see Harbor Tea three times in each, as {{fig:cut-link}} shows. Each log keeps its impressions, though. When the link is back, the writers read on, and the copies agree again.

A strict ad needs more. For each log, the writers' note is a time: they have read everything before it. A check reads the notes with the record. Every viewer id also says which region first gave it out, the viewer's home.

If the note for this region's log or the home region's is more than {{reserve_s}} old, strict ads are skipped. Other ads go on, and may be shown too often.

Such an ad could also be reserved only in the home region. Then two regions can't both show it, but it can't follow someone who's travelling.

A daily job reads the logs and counts, for each ad, the viewers who went over. It can't see the reports that never came.

### Ten milliseconds, added up {#ten-ms}

We make two calls for each ad shown, and together they may add {{check_ms}}. So each gets {{call_ms}}, and that's its timeout. {{fig:check-time}} adds up both at the slow end, where only one call in a thousand is slower.

{{figure: check-time}}

The check goes to the cap service, then to one node, and back. With going through the record, that's {{check_done}}. The reservation takes the same trips, and both come to {{both_done}}. Both are rarely slow in one request, so the real total is nearly always less.

The check runs while the ad server is still finding ads, so most of it costs the page nothing. The reservation has to wait until an ad is chosen.

Another reservation call after a refusal wouldn't fit. That's why the first one names the next few choices as well. If all of them are full, the ad server shows an ad with no limit, or leaves the slot empty.

A slow node is worse than a dead one, since every call to it waits the full time. So when most of a second's calls to one node time out, the cap service says "no answer" at once for a few seconds, then tries a single call again.

### Midnight, big limits and campaigns {#midnight}

A window that covers any 24 hours is a **sliding window**. A few advertisers want the calendar day instead. The record doesn't change: the check counts the times since the last midnight, in the time zone the advertiser picked. The burst from step 2 comes back, and the advertiser should hear that: up to twice the limit around midnight.

An advertiser may change a limit in the middle of the day. The cap services know at their next reload, within {{reload_s}}, so a new ad waits that long before it's first shown. Raising a limit from three to five needs nothing else: the record holds three, and two more are allowed.

Keeping every time works because limits are small. For a limit in the hundreds, keep a count for each hour instead. An impression then leaves up to an hour early or late, which hardly matters there. Every region still reads every log, so each counts for itself.

But a count can't tell a repeat. So also keep each id for an hour after it arrives. A report sent again, or read again from a log, then counts once. After that hour it counts twice, which is little against hundreds.

Two copies of a count can't be merged, either. So a spare copies first and reads the logs after, and two devices' counts are added up once.

A limit can also cover a whole campaign: Harbor Tea runs three ads, and wants at most five a day between them. The record then keeps each time for the longer of the two windows, and as many as the larger limit needs. The check and the reservation test both limits. That's still one step, because everything about Tess is in one record.

### When a whole region's records are gone {#long-outage}

One node fills up again in minutes. What if a power cut empties every node in Europe? The logs are on disk, but the records were in memory.

{{figure: region-stops}}

The US has every record, so Europe's ad requests move there. Pages load a little slower, since each request crosses the ocean once, but limits hold. The other regions need spare room for this all year.

If the requests can't move, Europe's ad servers get no answer for anyone. Showing every ad would put the best-paid one on every page, so each ad server falls back on last hour's numbers. If Harbor Tea passed the check for six viewers in ten, it now goes ahead six times in ten, at random. Nobody is counted one by one, but no ad fills every page.

The last impressions before the cut may be only in Europe's log. When it's back, the writers read on, and late impressions merge like any others. Then Europe's nodes fill from the US, a few at a time.

### Viewers with no id {#no-id}

Some browsers block ids that work across sites. Some phones send an id made only of zeros, because their owner said no to tracking. As a key, that id would give millions of people one record, full for every ad at once. It would also be a **hot key**: one record that gets far more traffic than the others.

So treat "no id" and the blank id the same way: unknown. The site or the app can still keep its own count, with an id that works only there. The advertiser chooses whether to be shown to unknown viewers at all.

What if Tess asks us to forget her? Deleting her record isn't enough. A spare could copy it back from another region, or a late report could start it again.

So the request goes on the log too. Every writer that reads it deletes the record, and keeps a small marker with the time. Anything older is dropped. The marker outlives the logs, so nothing old can come back.
