## The question {#question}

Design the ranking behind a search box's suggestions. As a person types, the box offers full queries that start with what they have typed so far. The list has to appear between one key press and the next, and it should follow what people search for tonight, not last year.

{{figure: question}}

We'll follow one person through one evening. On a Saturday at 18:00 the weather service names Storm Mira. It is heading for Lena's stretch of coast.

At 18:10 Lena types "storm s" on her phone. She taps the top suggestion, "storm shelter near me", by mistake. Five seconds later she is back, and types "storm surge warning" in full.

At 18:20 she starts typing "storm mira path". She pauses after "s", "sto", "storm", "storm mi" and "storm mira p". At each pause, the box asks us for eight suggestions.

Here's one thing to keep in mind. At 18:10, "storm surge warning" was eleventh in the list for "storm s". The box shows eight, so Lena never saw it, and nothing she did will ever say it was wanted there. Step 8 comes back to it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which part is mine? | The order of the suggestions: for each prefix typed, which full queries to show. The box shows {{shown}}. |
| How many people, and how fast? | About {{people_per_day}} search on a usual day, {{searches_per_person}} each. The app asks at each pause in typing, about {{requests_per_search}} for a search. Our servers get {{server_ms}} for 99 requests in 100. The rest of a key press is the network. |
| What runs today? | For each prefix, the eight queries searched most last month, in that order. A job rebuilds them every night. |
| What counts as a helpful suggestion? | That's for you to propose. The goal is people reaching a search that works, with less typing. |
| What do we log, and can we test on people? | Every search, with what was typed before it and what was opened after. Nobody logs what the box showed. You may test on a share of people. |
| May we use the person's context? | Yes, with consent: the searches earlier in the session, the language and the device. |
| How fresh must it be? | A query that starts rising with the news should be in the box within {{trend_min}}. |
| What must never be shown? | Hateful completions, false claims that could hurt people, private details, and anything on the legal list. A query someone blocks must leave every box within {{block_s}}. |

So we build a service that answers each pause in time, and a loop that learns from what people did after the box. It must also bring in tonight's queries, and keep harmful ones out whatever a model thinks.

What does doing well mean? A tap alone isn't it: a tempting entry gets taps and helps nobody. We want searches that work, reached from the box, and letters people didn't have to type, as {{fig:goal}} shows.

{{figure: goal@online}}

Two promises sit beside that. The list arrives in time, even when a part is slow. And no language gets worse so that the average can rise.

We leave out spelling correction and the results page. The tools people use to review and block queries are someone else's: a block service exists, and we call it. Word suggestions on the phone's keyboard are out too.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{server_ms}} in our servers.** That's time for a list already in memory, a light model over a short list, and no more than a couple of reads from a store.

**{{peak_qps}} at the busiest hour.** Every read made for one key press is multiplied by this. A design that reads a hundred times a request makes millions of reads a second.

**{{short_prefix_matches}} for a common first letter.** No model can look at every one of them while Lena types the next letter. Something cheaper has to cut the list first.

**{{session_min}} of quiet.** After that, we know what a person did with the box. So the outcome of every suggestion is known within the hour, and a model can learn every day.

**{{trend_min}} for a rising query.** It can't wait for a job that runs each night.

{{all-numbers}}

## Step 1: Suggest what was searched most {#most-searched}

Lena types "sto" and pauses. The box has {{server_ms}} to fill eight slots. Nothing has ever recorded what the box showed, so there is nothing to learn from yet.

> Think first: Lena pauses after "sto", and we have nothing to learn from. What could fill the eight slots in time?

Start with what runs today. Each night a job counts last month's searches in each language. For every prefix people type, it keeps the eight queries searched most, in order of count.

The result is a **trie**, a tree of prefixes with one letter on each branch. Each node keeps its eight. The suggest service, the servers that answer the app, hold it in memory, {{top_store_bytes}} for every prefix.

A request is one lookup in memory, so it stays quick at {{peak_qps}}. It needs no training. And it stays to the end: as the order every model must beat, and as the answer when the model is down.

Here is what it gives Lena at three of her pauses.

{{figure: three-pauses}}

At "sto" the box shows stock market today, stomach flu symptoms and six more, with storm warning last. At "storm" it offers old storms and storm chasers. Nothing says Mira, because every list was built last night. So Lena types every letter of "storm mira path".

Why not count the matching searches when the request comes in? A short prefix matches millions of queries, far too many to count between two key presses.

The cost is plain. There is one list for everyone, and it's a month old. It can't see that Lena's last search was about the storm, and it can't see tonight.

Is this list bad, or only bad for Lena? We can't say yet. We don't even know what the box showed people yesterday.

## Step 2: Say what a helpful suggestion is {#helpful}

At 18:10 Lena tapped "storm shelter near me" by mistake, and was back in five seconds. If we count taps, that was a success. It wasn't.

> Think first: Lena tapped "storm shelter near me" and came back in five seconds. Was that suggestion a success?

First, write down what the box showed. Every request now logs a request id, the session, the prefix, the eight entries with their slots, and the values used to order them. They go on a shown log, a queue that jobs read later.

Then judge each shown entry by what happened next. Once the session has been quiet for {{session_min}}, a join job matches it to the searches that followed. Each shown entry gets a **label**, the answer a model learns from: yes or no.

When is it yes?

| Option | Verdict |
|---|---|
| A tap is a success | Breaks: Lena's mistaken tap counts as a win, and so does any entry tempting enough to tap and leave |
| A search that worked is a success, tapped or typed | Breaks: it credits the box for "storm surge warning", which Lena typed in full because the box never showed it |
| Letters saved alone | Works at a cost: it is the goal, but a long entry tapped and then retyped still counts its letters |
| A tap whose search worked | Our pick |

A search worked when a result was opened and read, and no new wording followed. So a shown entry is yes if it was tapped and its search worked, and everything else is no. We call a yes a good accept.

{{figure: one-session@session}}

Lena's 18:10 request logged eight rows. Slot 1 was tapped, but she searched again in five seconds: no. The other seven: no. Her typed search for "storm surge warning" worked, but it gives no row, because it was never shown.

{{figure: one-session}}

The box as a whole is judged by good accepts for each search, and by letters saved: the letters of the final query a person didn't have to type.

{{figure: goal@row}}

Asking people to rate suggestions wouldn't do it. Nobody rates a box they look at for half a second, and the few who would are not typical.

This has costs. The log grows by {{log_bytes_per_day}} a day. "Worked" is a guess from what people opened. And a row exists only for what was shown.

We can mark each shown entry now. Can we tell whether a whole new list is better, before anyone sees it?

## Step 3: Grade a list on yesterday's searches {#replay}

A change must be tested safely. Before any person meets a new list, we want to know if it beats the count list. A list nobody saw has no taps, so the shown log can't grade it.

> Think first: A new list has never been shown to anyone. How can yesterday's searches grade it?

But we know what each person wanted: the search they finished, and that worked. So take yesterday's searches, and cut each at every pause the person made. Ask a design for its eight at that prefix, with the context the person had then.

Then ask where the final search sits. First earns 1, second a half, third a third, absent nothing. The average over all the cuts is the **mean reciprocal rank**. The same replay gives letters saved: how many were left when the final search first reached the eight.

{{figure: cut-at-pauses@cut}}

Take two searches. Someone pauses at "sto" and searches stock market today, first in the count list. Lena paused at "storm s", and her search sat at place 11, outside the eight.

{{figure: cut-at-pauses}}

The count list scores a half on these two. A replay gate, a job that runs before any release, grades each design this way. It uses the newest day, which no model trained on, and reads the result by language and by prefix length. A design that clearly loses in any language stops there.

Is a day enough to decide? Even a language with {{small_language_pct}} of searches gives {{small_language_searches}}. That shows a gap of {{replay_margin}} in the score between two lists. The big languages show far smaller gaps.

{{figure: goal}}

The replay has a lean. Each final search was shaped by the list that was live. People tap a close match instead of typing their own words, so the replay favours the count list. And it only asks where the final search sat, never whether a person would have tapped it there.

Showing a new list to everyone for a day isn't a test either. Every person meets an untested list, and one day can't tell a real gap from a weekday.

So we can grade a list. The count list still puts stock market first for Lena, on a storm evening.

## Step 4: Learn the chance of a good accept {#learn-order}

At "sto" the count list puts stock market today first. Lena searched about a storm surge ten minutes ago, on her phone, on a storm evening. A count can't weigh any of that.

> Think first: What should a model predict for each entry under "sto", and where do its training rows come from?

A model scores each matching entry with the chance of a good accept. A higher score means more likely, and the box shows the eight highest.

Its values describe the entry, the person and the moment. They are counts last month and yesterday, words shared with the session's searches, the language and the device. Then the letters typed, the entry's length and the hour.

The model is boosted trees: many small decision trees whose answers add up, each one added to fix the mistakes of those before it. They fit values like these, and they score an entry in microseconds.

{{figure: two-orders@count}}

For Lena the model puts storm warning first and storm surge map second. Storm mira path still isn't there: no list has it.

{{figure: two-orders}}

Why not predict the chance of a tap? Lena's mistaken tap was a tap, so the model would learn to show bait.

Each row is one shown entry, with its label and the values the box used, copied from the shown log. Looking the values up later lets the future in.

Rebuild storm warning's row on Sunday, and its count for yesterday is the storm day's, many times its usual. The row would teach that a hugely popular entry was tapped. At 18:20 it was an ordinary one.

That gap between what training sees and what serving saw is **training-serving skew**. Nothing fails when it happens. The model is only worse than its tests say.

There is no shortage of rows. A day gives {{rows_per_day}}, and {{good_accepts_per_day}}. The trainer keeps every good accept and a random share of the rest. That shifts every entry's score the same way, so the order is unchanged, and the box only uses the order.

The cost is in what it learns from: only shown entries, eight a request, from lists the count chose. And it scores every query that starts with what Lena typed. For "s", how many is that?

## Step 5: Score only a short list for each prefix {#short-list}

The prefix "s" matches {{short_prefix_matches}}. Scoring them all takes {{full_scan_s}}. The request has {{server_ms}}.

> Think first: The model is ready, and "s" matches millions of queries. Which of them does it score?

| Option | Verdict |
|---|---|
| The model on every match | Breaks: it takes {{full_scan_s}} for one key press |
| The same, split over many cores | Breaks: thousands of cores for one key press, and the peak brings a hundred thousand key presses a second |
| The eight most searched, as today | Works at a cost: fast, but the model can only shuffle the eight the count chose |
| The {{kept}} most searched, ordered by the model | Our pick |

Keep the nightly job, and let it keep more. For every prefix it stores the {{kept}} with the highest count, a cheap score that needs no person and no moment. The model orders only those.

This cut, made before any model, is **candidate generation**. A query the cut drops can't be shown at that prefix, however good.

So we measure the cut apart from the model. In the replay, how often is the final search among the {{kept}} at the prefix the person had typed? We read that by prefix length.

{{figure: narrowing}}

Storm surge map is 14th for "sto" by count, inside the {{kept}}, so the model can lift it to second.

Scoring the list takes {{stage_ms}}. At the peak that keeps {{ranker_cores}} busy, and we plan {{ranker_cores_planned}}, so none runs past half its load.

The lists now take at most {{bare_store_bytes}}, since long prefixes hold fewer entries. That is too much to copy onto every server. So they move to a store split by prefix over many machines, each part a shard, held in memory.

A faster model wouldn't save the full scan. It would have to be thousands of times faster, and the matches grow as people type new queries.

The cost: a query below the cut for a short prefix can't be shown until the person types more letters. And a long, rare prefix has no stored list at all. It uses the longest stored prefix it starts with, and Go deeper says more.

The model needs values for each of the {{kept}}: counts, length, words. Where does it read them, for every entry of every request?

## Step 6: Two reads for each key press {#one-read}

The plain answer is a store of entry values, with a read for each of the {{kept}}. Say one read in a thousand is slow. A request waits for its slowest read, so {{slow_share_entries}} of requests meet a slow one. Our target allows one in a hundred.

> Think first: The model needs values for each of the kept entries, and the request has its time limit. Where do the values come from?

How long the slowest requests take, here the slowest one in a hundred, is the **tail latency**. Ours must stay under {{server_ms}}. A store whose average read takes a millisecond still ruins it, because a request is as slow as the worst of its hundred reads.

{{figure: hundred-reads@many}}

| Option | Verdict |
|---|---|
| One read for each entry | Breaks: about one request in ten waits for a slow read |
| Batch the hundred reads into one call | Works at a cost: fewer calls, but the keys sit on many shards, and the answer waits for the slowest |
| Values packed into the list, plus one read for the person | Our pick |

Put each entry's own values in the list, next to the entry: its counts, its length, its words. The nightly job writes them, and the shard that holds the prefix serves the list in one read.

A second read, at the same time, brings the person's values from a session store: the session's searches, language and device. Words shared with the session are worked out on the spot. Each store must keep its reads slow only one time in a thousand, the rate we assumed above.

{{figure: hundred-reads}}

Lena's "sto" request reads the list with its values, and her session, at once. With two reads, {{slow_share_request}} of requests meet a slow one, inside the one in a hundred allowed. The peak needs {{request_reads}}, against {{entry_reads}}.

Caching every entry's values on every server doesn't work as well. The common entries fit, the long tail of rare ones doesn't, and each miss is a read again.

The lists grow to at most {{packed_store_bytes}}. We keep each night's lists for some weeks, so the replay can score old searches with the values they had. And a packed value is as old as last night's build: it can't say what is happening this evening.

The box is fast now. So look at what it learns from. Storm warning got a no from people who wanted it.

## Step 7: Measure what each slot is worth {#slots}

Of people whose search was storm warning, 60 in 100 took it when it sat in slot 1, and 30 in 100 in slot 4.

The rest typed it out, and each of their rows says no. So the model learns that whatever the count put high is good.

> Think first: Storm warning was taken by 60 in 100 in slot 1, and 30 in 100 in slot 4. Is it a worse suggestion in slot 4?

No. It is the same entry, for people who wanted it. Fewer of them looked at slot 4. That pull of the place, apart from what sits in it, is **position bias**.

Here the box knows what each person wanted: the search they finished. So among searches whose final query was shown, count how often it was taken in each slot. It was right for those people wherever it sat.

On one device, with the same letters left to type, what changes from slot to slot is mostly how often people look. {{fig:slot-takes}} shows the rates on phones.

{{figure: slot-takes}}

So a good accept gets a weight: slot 1's rate divided by its own slot's rate.

Slot 4 is looked at half as often as slot 1, so a good accept of storm warning in slot 4 counts twice. The two slots stop disagreeing about it.

The join job measures these rates every day, and the trainer reads them. Rates differ by device and by letters left to type, so each band is measured apart.

Is a day enough? The rarest case is slot 8, where people take a wanted entry least.

To pin its rate within {{slot_error_pct}} of itself takes {{cases_per_cell}} in each band. A big language has that in minutes. A language with {{small_language_pct}} of searches needs {{small_language_days}}, so a small language measures its rates over a week of searches.

Why not shuffle all eight now and then? It measures every slot, but for those people the right entry often lands at the bottom.

The weights are noisy at the bottom slots, so each weight is capped. Someone who typed past the entry before looking counts as not taking it, so a rate mixes looking with typing speed. And people who wanted an entry but searched something else aren't counted.

We can now correct an entry seen in a low slot. Storm surge warning, at place 11, is never seen at all.

## Step 8: Show a few entries the list never would {#never-shown}

This is the problem from the start. Storm surge warning sits at place 11 for "storm s". It is never shown, so no row ever says yes, so it stays at 11. Every request leaves {{unshown_per_request}} of its list with no row.

> Think first: Storm surge warning is never shown for "storm s". How could the model ever learn it was wanted?

Waiting doesn't help: nobody can tap an entry that is never shown.

| Option | Verdict |
|---|---|
| Train on searches people typed out in full | Works at a cost: free, and storm surge warning gets rows, but only for entries people bother to type, never for ones they gave up on |
| Show every new entry for a while | Breaks: far more entries than slots, and anyone can make one |
| One slot drawn at random, its chance saved | Our pick |

So now and then, show one at random. The experiments service picks which requests get a test or a draw. On {{explore_pct}} of requests, it draws slot 8 evenly from the {{unshown_per_request}} below the eight in the model's order. The log saves that it was drawn, and its chance. This is **exploration**: showing a few entries chosen at random, with their chance saved, to learn about them.

{{figure: bottom-slot@list}}

Lena's 18:10 request had no draw, like most. On a request that has one, the box can show storm surge warning in slot 8. Someone who wanted it taps it, and the row says yes.

{{figure: bottom-slot}}

One entry is drawn rarely, on about {{entry_draw_odds}} of its prefix's requests. So the model learns about kinds of entries, such as storm queries whose count rose this week, more than about storm surge warning alone.

It must be chance alone. If we drew the entries the model is least sure of, nobody would know the chance each was shown with, and the rows couldn't be weighed.

Why save the chance? Storm surge warning is drawn about once in {{draw_weight}}, so each drawn yes stands for about that many. When we estimate offline how often a new order would get good accepts below the eight, each drawn yes counts that many times.

Training doesn't use that weight. A few lucky draws would outweigh thousands of ordinary rows and swing the model. So a drawn row counts like any row in slot 8, with slot 8's weight from step 7.

That leaves a lean. The draw is even over the whole list below the eight, so most drawn rows are entries the model rightly put low. With slot 8's weight they count for less than they stand for, and the model still knows the top of its list best.

Is it enough? That's {{explored_per_day}}, and {{explored_good_per_day}} among them. Plenty to learn how a kind of entry does, while nearly every request is untouched.

The price: {{explore_pct}} of requests have a weaker eighth slot. And the draw reaches only the {{kept}} kept last night. At 18:20 Storm Mira is twenty minutes old. No list built last night holds it, at any place.

## Step 9: Bring in a query that rose minutes ago {#rising}

Storm Mira was named at 18:00. By 18:20 thousands have typed "storm mira path", and the lists won't know it until tonight. It should be in the box within {{trend_min}}.

> Think first: Storm Mira was named at 18:00. How does "storm mira path" reach Lena's box at 18:20?

Rebuilding the lists every hour doesn't do it. A rebuild of every prefix takes hours itself, and an hour is far past what's asked.

So count searches as they happen. A stream counter, a job that reads the search log as it grows, counts each query's searches every minute. It compares the last few minutes with that hour in past weeks.

A query far above its usual, typed by enough different accounts older than a day, is a **trending query**. A brand-new query has no usual, so it must pass a floor instead: enough searches, from enough different accounts. Within a minute it goes into a small overlay for each of its prefixes, with fresh values: searches this hour, and how far above usual.

{{figure: rise@count}}

Every server holds the overlay in memory, and adds it to the stored list before the model scores.

At first no logged row has these values, so the model can't weigh them. So risers get a cap: at most three of the eight slots. A plain rule places each by how far it rose, the further the higher, up to slot 1.

Each riser is logged with its values. Once some weeks of risers have rows, the model places them and the rule goes. The cap stays.

{{figure: rise}}

"storm mira" is in the overlay at 18:05. "storm mira path" starts rising at 18:03 and is in at 18:07. At 18:20 Lena types "sto". With the overlay, the box puts storm mira first and storm mira path second: two risers, inside the cap.

She taps slot 2 after three letters, so twelve letters saved, and reads the map of the storm's path.

A fixed boost for anything new wouldn't work. New queries appear all the time, most are typos and one-offs, and they would push out what people want.

Only searches typed out in full start a rise. Taps can't, or the box would feed its own rises.

But once storm mira path is shown, people tap it instead of typing it, so its typed count falls while the storm goes on. So a riser, once in, stays in the overlay until the next nightly build. That build counts every search of it, tapped or typed, like any other entry.

The costs: a riser that fades in an hour stays in the box all night, unless it is blocked. A rise can be faked, and the accounts rule only slows that. And nobody has checked what a riser says.

At 19:04 a different query starts rising: "storm mira evacuation cancelled". It is false.

## Step 10: Keep a harmful entry out, whatever its score {#unsafe}

The seafront was told to leave at 18:45. At 19:04 "storm mira evacuation cancelled" starts rising, from hundreds of real accounts. With only step 9's overlay, it would be in at 19:06, and Lena would see it in slot 3 at 19:10.

> Think first: A false rumour about the storm is rising fast. What keeps it out of Lena's box, and how fast?

| Option | Verdict |
|---|---|
| Teach the model to score harmful entries low | Breaks: a rumour that began an hour ago is in no training row, and a score can be outweighed |
| Check only at the nightly build | Breaks: the overlay changes every minute, and a block made tonight must work tonight |
| A filter after the model, plus a check on every riser | Our pick |

The model decides order, never what is safe. A filter runs after it, on every request. It checks each entry against a **block list**, queries that must never be suggested, held in every server's memory.

The block service pushes new blocks within seconds, and a heartbeat every few seconds when there are none. So each server knows how old its copy is. The filter also drops any entry no check has passed.

The nightly lists are checked as they are built. Each riser goes through a check before it enters the overlay. A classifier flags one that makes a claim about an emergency or a person, and it waits for a reviewer to decide. A riser the reviewer turns down goes on the block list.

{{figure: rumour@unchecked}}

Without the riser check, the rumour is blocked at 19:12 and gone from every box by 19:13. With it, the rumour waits at 19:06, and a reviewer turns it down at 19:09. Nobody sees it. Storm mira path is a plain question, so it passes at once.

{{figure: rumour}}

What if a server misses the pushes? A server whose copy of the list is older than {{block_s}} stops answering until it catches up, and its requests go to the others. If the block service itself is down, every copy grows old and every box empties. Search still works.

Blocking everything that mentions the storm would be wrong. Storm mira path is what thousands need tonight.

The costs: a riser about an emergency waits for a reviewer, so it can miss the {{trend_min}} asked, true ones too. People still find it by typing, and the official warnings go into the overlay by hand. A wrong block empties a slot. And reviewers must be on hand at night.

The box now has a model, short lists, two reads, weights, a drawn slot, an overlay and a filter. It wins the replay. Is it better for people?

## Step 11: Let real typing pick the winner {#live-test}

The new box wins the replay in every language. But the replay asks only where each final search sat, and those searches were made with the count list. It can't say whether people tap more and then search again.

> Think first: The new box wins the replay. What could still be wrong, and how do we find out?

First, the new box runs in shadow. It scores live requests and logs its order, but shows nothing, so we can check its speed and its errors.

Then an **A/B test**: two groups of people split at random, one with the change, compared on the same measures. People are split once, by a hash of their account, into two groups of {{test_pct}} each. One keeps today's box and one gets the new box, for {{experiment_days}}, weekends included.

{{figure: two-groups@split}}

The main measure is good accepts for each search, then letters saved. What must not get worse: the slow tail of our servers, searches typed again within a minute, any blocked entry shown, and each language apart.

{{figure: two-groups}}

Suppose taps rise in the test and good accepts don't: people tap storm entries near what they meant, then search again. The main measure shows it, and a count of taps would call it a win. Suppose too that a big language's letters saved fall while the total rises. That guardrail holds the launch until the language is fixed.

Is it enough? There are {{test_people}} in each group. We count by person, not by search, since one person's searches move together. A change of {{detectable_gap}} of the average good accepts for each search shows. That is cautious: a person's average over {{experiment_days}} is steadier than one day's.

Each language on its own is a weaker guard. A language with {{small_language_pct}} of searches has {{small_language_test_people}} in each group, so only a drop of about {{small_language_gap}} shows. So the guardrail catches large drops there. A small language leans on the replay, which reads it apart, and on a longer test when a change is aimed at it.

Splitting by search would be wrong. One person would meet both boxes, and the test would look surer than it is.

A new design pays {{experiment_days}}, and {{test_pct}} of people meet an untested box. A routine daily retrain takes a shorter road: the replay gate, shadow, then everyone.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Lena's "sto" at 18:20.

{{figure: flow-keystroke}}

Then, how a query that rose minutes ago reaches every server.

{{figure: flow-fresh}}

And later that evening, how her tap teaches the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what the logs can and can't tell you, not on the model itself. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the time limit, what a helpful suggestion is, what we log |
| 10 | Steps 1 to 3: the count list, what counts as yes, grading on old searches |
| 10 | Steps 4 to 6: the model, the short list, the reads |
| 9 | Steps 7 and 8: slots, and entries never shown |
| 10 | Steps 9 to 11: risers, harmful entries, the live test |

Say early that the logs only hold what the box showed, in the order it showed it.

Expect a push on a slow part, on the busiest prefixes, on the box feeding its own counts, or on someone pushing a query. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with last month's counts, and let Lena's evening break each design in turn.

1. Nothing to learn from: the eight searched most, from a trie.
2. A tap that wasn't a success: a yes only when the search worked.
3. A list nobody has seen: grade it on yesterday's finished searches.
4. A count that can't see the moment: a model for the chance of a good accept, trained on the values the box used.
5. Millions of matches: a short list kept each night, ordered by the model.
6. A hundred reads: values packed into the list, and one read for the person.
7. Slots that pull: weigh each good accept by its slot.
8. Entries never shown: draw one slot at random, and save the chance.
9. A storm twenty minutes old: count searches each minute, and add risers to the list.
10. A false riser: a filter after the model, and a check before the overlay.
11. A replay that leans: a test on people, split by account.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a part is slow or down {#slow-parts}

Of the {{server_ms}}, the two reads get {{reads_ms}}, and the model, the filter and the log line take a few more. That leaves {{spare_ms}} for a bad moment.

{{figure: budget}}

A read that comes late is cut off. Without the session, the model scores with no context. Without the overlay, the box shows last night's lists. If the model is slow or down, the box shows the stored count order.

The app drops an answer for a prefix the person has already typed past. If the block list is old, the server stops answering, as step 10 says.

### The busiest prefixes, and a new night's lists {#hot-prefixes}

One- and two-letter prefixes take a large share of requests. So every server keeps their lists in its own memory, and the rest are split over shards by prefix.

{{figure: shards}}

A new night's lists are loaded beside the old ones, so a shard needs room for both. The model and the lists it reads change at the same moment. A model trained on one night's values must not read another's.

### When the box feeds its own counts {#own-counts}

A shown entry is tapped more, so its count rises, so it stays shown. Each night the count list leans further towards itself.

{{figure: taps-to-counts}}

Two things break the circle. A rise starts only from searches typed in full, and the drawn slot gives other entries a showing.

We also watch what needs no label: taps, searches typed again, and searches typed out in full, by language and hour, against the same hour last week. A jump there shows a problem before the next model learns it.

### A person's own past searches {#own-searches}

A second source of entries is the person's own recent searches, with consent. They join the short list before the model scores, marked as the person's own.

Deleting history removes them at once. A new person sees the language's list, and gains context with each search.

### A prefix no list holds {#unseen-prefixes}

A long or rare prefix has no stored list. Take the longest stored prefix it starts with, and keep the entries that still match.

A small model that writes completions could fill the gap, at a cost in time. Its output passes the same filter as everything else.

### Someone pushing a query into the box {#pushed-queries}

A crowd of accounts can type one phrase to push it up. Only accounts older than a day count, at most a few searches each.

Groups that type the same thing at the same moment are discounted. The riser check and the block list are the last line.

### A daily retrain on its way to everyone {#retrain-gate}

A routine retrain keeps the same values and the same lists. It passes the replay gate in every language, runs in shadow for a day, then reaches everyone.

A new value or a new list is a new design, and goes to an A/B test. Each model is kept, so going back is one switch.

### Private details in the box {#private-details}

An entry enters a shared list only once many different people have searched it. So one person's search never shows to another.

Names of private people and numbers that identify someone are dropped at the build. The legal list is a block like any other.
