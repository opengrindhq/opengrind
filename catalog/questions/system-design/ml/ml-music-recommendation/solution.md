## The question {#question}

Design the daily mix of a music app. Each night it builds a list of songs for every listener from what they played, skipped and saved. The list should feel like their taste, without the same songs and the same band again and again. New artists and new listeners need a way in, and every change must be tested without spoiling regular listeners' days.

{{figure: question}}

We'll follow one listener. Ines plays folk singers and old soul, mostly on the train to work and home. On Monday morning she opened the app's mix, made from her top genres and this week's charts.

It opened with "Neon Weekend", a chart hit, and she left it after 4 seconds. She heard "Harbour Lights" by The Low Hollows all the way through.

She left a folk song she knows at 70 seconds, and saved "Slow River" by Anna Kell. At slot 18, the eighteenth song of the mix, she got off the train.

We'll build her Tuesday mix with each design, and follow her day. Each thing it gets wrong brings in one part.

Keep one song in mind. "Winter Orchard" by Sela Mott will sit at slot 24 of her Tuesday mix, past where she stops. Few listeners like her reach it, so their plays say almost nothing about it.

Is it a bad song, or a bad slot? Step 11 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What should go up if this works? | Days people listen, and saves. Not a press on play that ends in a skip. |
| How is the mix made and used? | It's built each night, {{mix_size}}, opened once a day and played from the top. People get through about {{songs_reached}}. After a few quick skips in a row, the app asks for a different next song. |
| How many listeners and songs? | {{dau}} open the app on a usual day, and {{mix_listeners}} get a mix built each night. The catalogue holds {{catalogue}}, and {{uploads_per_day}} come out, many by artists nobody has heard yet. |
| How fast? | The nightly build has {{batch_window}}. Opening a mix or changing the next song answers within {{latency_budget}}. |
| How strict are repeats and one artist? | A song from the last {{memory_days}} of mixes doesn't come back unless the listener saved it. At most {{artist_cap}} by one artist. |
| What do we have today? | A mix of the listener's top genres and this week's charts, less recent songs. We log each play with the seconds heard, each skip and each save. You can add to that. |
| Are there new listeners? | Yes, {{new_listeners_per_day}}. Their first mix has to be good too. |
| Can we try changes on real listeners? | Yes, on a share of them, for as long as you need. Regular listeners mustn't get a bad mix for long. |

So we build a nightly job that makes every listener's mix, and a service that hands it over at once. A quick way to change the next song sits beside them. It all learns from what people played, skipped and saved, and gives newcomers a way in, whether songs, artists or listeners.

What does doing well mean? Plays alone aren't it: a catchy first few seconds wins a press on play and loses the listener. We aim for listeners who come back and songs they keep, as {{fig:goal}} shows.

{{figure: goal@live}}

Two promises sit beside that. Every mix is built within {{batch_window}}, and opens within {{latency_budget}}. And a mix opens even on a night the build failed.

We leave out licensing, payments and playing the audio. Search, playlists people make by hand and lyrics are someone else's, and so are podcasts.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{catalogue}} to choose from.** No careful model can look at every one of them for every listener in one night. Something cheap has to pick {{shortlist_size}} first.

**About {{songs_reached}} of a mix are heard.** The rest is never reached on a usual day. Those songs get no verdict from the listener, and so nothing to learn from, as {{fig:reach}} shows.

{{figure: reach}}

**{{latency_budget}} to change a song.** When a listener skips again and again, the next song has to come from songs kept ready with the mix. Building a mix again would use most of that time.

**{{uploads_per_day}}.** Nobody has played any of them yet. Each one needs a planned way into mixes, or it never gets a play.

{{all-numbers}}

## Step 1: Fill the mix from her genres and the charts {#chart-mix}

Ines opens the app on the train on Monday morning, and expects {{mix_size}} at once. Nothing has been trained yet, and nobody has said which plays were good ones.

> Think first: Nothing has been trained yet. What can fill Ines's mix tonight that beats an empty screen?

Start with what the app does today, which needs no model. Each night a job, the mix builder, makes every listener's mix. It reads the last month of their plays from the play log, a long record of every play, skip and save.

For Ines it takes her top genres, folk and old soul. It adds the best-played songs of those genres in her language, and this week's chart hits. It drops songs from her recent mixes. Then it stores the list under a key, her listener id, in the mix records.

When she opens the app, the mix service reads that stored list and answers at once.

{{figure: first-mix}}

Here's Monday's mix for Ines, built at 03:10. "Neon Weekend" and two more chart hits sit on top. Then come the best-known folk and soul songs, "Harbour Lights" and "Slow River" among them. At 07:40 she presses play and leaves "Neon Weekend" after 4 seconds.

{{figure: map@chart-mix}}

This mix stays to the end of the design, for two jobs. It's the bar every later design must beat with real listeners. And it's what a listener gets on a night a later part fails.

Its price is that every folk listener in her language gets nearly the same thirty songs. A small artist never reaches a top-songs list, and the charts feed themselves.

Ines's Monday plays should tell us what she likes. Which of them say she liked a song?

## Step 2: Read each skip by the second it came {#skip-second}

Monday's log for Ines holds four songs she touched. "Neon Weekend" left after 4 seconds, "Harbour Lights" heard through, a song left at 70 seconds, "Slow River" saved. Counted as plays, all four look the same, and the chart hit wins: it's first in every mix.

> Think first: Here is Ines's Monday, song by song. Which songs should a model learn to bring her more of, and which fewer?

Before any model, choose what counts. First, each mix gets an id, and the app reports every song under it: the seconds heard, and whether it was saved.

Then each song she reached gets a **label**: the answer we give a song a listener reached, for a model to learn from. What should it be?

| Option | Verdict |
|---|---|
| A play | Breaks: the chart hit she left in 4 seconds counts as much as the song she saved |
| Seconds heard | Breaks: a nine-minute song left halfway beats a three-minute song heard through and saved |
| Every skip is a dislike | Breaks: the song left at 70 seconds is one she knows well; she wanted something else just then |
| Three outcomes by the second, a save on top, songs never reached left out | Our pick |

So a song she reached has one of three outcomes, and only one. It's heard through, or left within the first {{early_skip_s}}, which is an early skip, or left later. A save is counted on top. A song left later is neutral: she knew it, and moved on.

{{figure: morning@seconds}}

Here's Monday by this rule. "Neon Weekend" is an early skip, and "Harbour Lights" is heard through. The song at 70 seconds is a later skip, which counts for nothing either way. "Slow River" is heard through, and saved.

{{figure: morning}}

What about the songs past slot 18? She never reached them, so she gave no verdict on them, good or bad. They get no label at all. On a usual day that's every song past about {{songs_reached}}.

A save can come later, from her library, so labels wait a day before they're final. A small job joins each day's reports to its songs once that day is over.

{{figure: map@skip-second}}

A label is a sign, not a feeling: a phone playing on in a pocket hears every song through. And coming back tomorrow, the real goal, can't be pinned on one song. We keep it for judging whole designs, in step 12.

To learn from Monday, we also need each song as the builder saw it at 03:10, not as it looks once the labels are ready.

## Step 3: Keep what the builder knew {#as-built}

We rebuild Monday's rows on Wednesday, looking up each song's facts. "Neon Weekend" came out last week, so its early-skip rate still moves fast. It now shows 33 in 100, counting Monday's and Tuesday's skips, all made after the mix was built.

{{figure: one-row@rebuilt}}

> Think first: We are building the row for "Neon Weekend" in Monday's mix. Which day's early-skip rate goes in it?

At 03:10 on Monday, its rate was 30 in 100. A model trained on the Wednesday row learns from a value it can never have tonight, when today's skips haven't happened yet. It looks good on old mixes, and worse on new ones.

That gap has a name, **training-serving skew**: training on values that differ from what the live system read. Nothing fails, so it's easy to miss. The model is only worse than its tests say.

So save the values the builder used, at the moment it used them. When it puts a song in a mix, it writes what it read under the mix id:

- Ines's recent plays and genres
- the song's plays and early-skip rate as of 03:10, and its sound
- the hour and the device she usually listens on
- the slot the song got

These are the inputs a model will learn from, its features. The builder saves them for every song of the mix, reached or not.

{{figure: one-row}}

Once the day's wait for saves is over, each reached song's report meets its saved values, by mix id and song. One row holds what we knew, and what happened.

{{figure: map@as-built}}

The way we count can change too, and nothing would fail. So a small daily check rebuilds a sample of rows from old plays, and compares them with the saved ones.

This costs storage. A row is saved for every song in every mix, and {{rows_per_day}} are reached and labelled each day. And a new value has no past: it must be saved for weeks before a model can learn from it.

Now there are honest rows. A model can learn to guess each outcome for a listener and a song. For which songs, though?

## Step 4: Score a thousand songs, not the catalogue {#shortlist}

A careful model takes {{score_us}} to score one song for one listener. That's quick for one song. But there are a lot of songs.

> Think first: The ranker takes {{score_us}} for one song. How many songs can it score for every listener in one night?

Work it out. Every song in the catalogue, for Ines alone, is {{catalogue_scan_hours}} on one core, one processor of one machine. Every listener within {{batch_window}} is {{catalogue_cores}}. No fleet is that big.

So split the work in two. First, something cheap picks {{shortlist_size}} songs that could suit her. That's **candidate generation**: a cheap first pass that picks a short list for the careful model.

{{figure: funnel@catalogue}}

Then the ranker, a model trained on step 3's rows, looks closely at each candidate and guesses its outcomes. Each half has one job. The cheap half only has to not miss good songs. The careful half only has to put a short list in order.

{{figure: funnel}}

Scoring a shortlist for every listener takes {{shortlist_cores}} on average over the night. With the cheap half, and room for a slow night, we plan for a few times that: a few dozen machines.

Why not build each mix when its listener opens the app? It would skip the {{unopened_mixes}} never opened, and it fits in {{open_build_cores}} at the morning peak.

But one mix's scores take {{open_build_ms}} on one core, most of the {{latency_budget}}, so each open must spread them over cores. And a mix built ahead is ready in a tunnel, or after a failed night. So we keep the nightly build.

Each way the cheap half picks songs is a finder. For now, the finders are the genres-and-charts lists we already have, only longer.

They now keep songs from recent mixes too. "Slow River" is one: Ines saved it, so it may come back, and the ranker should judge it. Which songs may play again gets settled once, at the end of the build, in step 7.

{{figure: map@shortlist}}

The ranker can only order what it's handed. A song the cheap half misses is lost.

The ranker orders the folk and soul lists well for Ines. But they're still lists of the best-played songs. A small singer she'd love isn't on them.

## Step 5: Find songs played beside the ones she keeps {#played-together}

Every candidate is still a best-played song of a genre. Sela Mott, a small folk singer whose songs sound much like Anna Kell's, is on no such list. So the ranker never sees her.

> Think first: How do we find a thousand songs that suit Ines without scoring the catalogue?

Give every song a place: a point set by a short list of numbers, learned from what people play beside it. Across all listening, from mixes, albums or anything else, songs heard through one after another are neighbours.

{{figure: neighbours@sequences}}

A model reads all that listening and gives each song an **embedding**: a short list of numbers for a song, so songs played together sit close. The place model learns them from the play log each night.

> Know first: An index of places is a structure that finds the places nearest a point without comparing it to every one. It's approximate, and now and then it misses one.

Ines's own place is the average of the songs she lately heard through and saved, the newest counting most. Each night a new finder looks up the songs nearest her place, in an index of all places.

{{figure: neighbours}}

"Slow River", which Ines saved, has "Winter Orchard" among its neighbours. People who play one often play the other next. So Sela Mott reaches Ines's shortlist for the first time. A metal song lands far from her place, and stays out.

Another finder adds songs often played right after ones she saved. Each finder fills its share of the {{shortlist_size}}, and a song two finders bring is kept once. Songs from recent mixes stay in, for the ranker to judge.

{{figure: map@played-together}}

Why not learn from mix plays only? The old mixes chose those songs, so the finder would learn their taste, and never meet Sela Mott. Genre tags help little: "folk" is millions of songs.

The model and its index are swapped together each night, so the builder never looks up a place from one model in an index built from another.

The price: a song's place comes from plays, so a song nobody has played has none. The search for the nearest now and then skips one. And it finds more of what she already plays.

Her place is one average, so it sits between folk and old soul. One place for each kind of song she keeps would fix that, at a few more lookups.

Good songs now reach the ranker. It guesses the chance each song is heard through, and the mix is ordered by that. Is that the order we want?

## Step 6: Weigh a save against an early skip {#three-chances}

Ordered by the chance of hearing it through, "Harbour Lights" comes before "Slow River". But Ines saved "Slow River", and saves are what bring her back. The order counts nothing she does except finish a song.

> Think first: "Harbour Lights" is likelier to be heard through, and Ines saved "Slow River". What else should the ranker guess, and how do the guesses become one order?

Here are the ranker's guesses for two songs, for one slot in Tuesday's mix. "Harbour Lights" is heard through {{harbour_through}} of the time, saved {{harbour_save}}, left early {{harbour_early}}.

"Slow River" is heard through {{river_through}}, saved {{river_save}}, left early {{river_early}}. By the first chance alone, "Harbour Lights" wins.

{{figure: two-songs@one-chance}}

So the ranker guesses three chances: heard through, left early, and saved. One model does it, a **multi-task model**: one model with shared layers that guesses several outcomes at once. Its layers are shared, so the rare saves learn from the plentiful skips.

Then the chances become one score. A song she reaches ends in one of three ways: heard through, left early, or left later. Heard through is worth 1, an early skip takes away {{w_early}}, and a later skip is worth nothing. A save can come with any of them, and adds {{w_save}} on top.

The score is what the song is worth on average: each chance times its value, added up. Adding is fair because a song ends only one way, so no ending is counted twice. Weighed, "Harbour Lights" scores {{harbour_score}} and "Slow River" {{river_score}}.

{{figure: two-songs}}

Why not also guess "any skip" and take that away too? An early skip is a skip as well, so it would be taken away twice. Songs she knows but sometimes moves past would sink.

Because the chances are added, each one must be a real chance. Step 10 checks that.

People pick the values, and settle them by trying them on listeners: nothing in the logs says what one save is worth. To favour saves more, they change a value, and the model stays as it is.

{{figure: map@three-chances}}

The values are opinions until a test on listeners backs them. And one value moves every mix at once, so a change to it is tested like a new model.

Each song now has a sensible score. But the top thirty for Ines hold nine songs by The Low Hollows, and "Harbour Lights" again, which she heard on Monday.

## Step 7: Build the mix as a sequence, not a top thirty {#sequence}

The top thirty for Ines: nine by The Low Hollows, and "Harbour Lights" from Monday, since the finders now keep recent songs. Each is a fair pick. Played in order, she hears one band again and again, and a song from yesterday.

{{figure: top-thirty@by-score}}

> Think first: Every song in the top thirty is a fair pick, and the mix is still bad. Where do we fix it?

Not in the ranker. It scores one song at a time, and any one song by The Low Hollows is a fine pick. The fault is nine at once, and only a step that sees the whole mix can see that.

So add a last step, **re-ranking**: a last step that builds the final list from the scored one, with rules on the whole list. Ours builds the mix song by song, in the order it will play.

It walks down the ranker's order, and takes each song unless it breaks a rule:

- no song from the last {{memory_days}} of mixes, unless she saved it
- at most {{artist_cap}} by one artist, and never two side by side
- less credit for a song that sounds like the one before it

The first slot goes to a song she's likely to hear through, since the first seconds decide whether she stays.

{{figure: top-thirty}}

Here's how Tuesday comes out. "Harbour Lights" is out: heard on Monday, not saved. "Slow River" stays, since she saved it.

Two songs by The Low Hollows go in, apart, and the third is passed over for the next one down. Every mix now has at least {{min_artists}}.

The rules live apart from the model, each with an owner, so the product team can change one and test it.

{{figure: map@sequence}}

Every rule passes over a higher score. A listener who wants only one band gets less of it. A saved song may come back the very next day, as "Slow River" does, so the ranker must judge whether she wants it again. And rules pile up and pull against each other, so each is tested like a model.

The mix looks right. But Marla Venn released her first song at midnight, and it's nowhere in it.

## Step 8: Give a new artist's first song its listeners {#first-listeners}

"Kettle Song", Marla Venn's first song, came out at midnight. At 03:10 nobody has played it, so it has no place among the neighbours, and the ranker has no plays to go on. Nobody hears it, so nobody ever will.

{{figure: release-day@no-place}}

> Think first: "Kettle Song" is three hours old and nobody has played it. How does it reach anyone?

That's a **cold start**: a song or listener with no history for the model to go on. And {{uploads_per_day}} arrive like it every day.

Two parts kept it out: the finders, since it has no place, and the ranker, since it has no plays. So it needs two fixes. First, give a new song a place from the song itself.

A sound model, a second model that reads a song's audio and tags, learns to put a song where its neighbours would be. It trains on songs that already have a place from plays. So "Kettle Song" lands near folk the moment it's released.

Second, hold a few slots for new songs. Each mix holds {{fresh_slots}} for songs out less than {{fresh_days}}. They're spread over the first ten slots, which nearly every listener reaches. They're filled by the new songs nearest the listener.

{{figure: release-day}}

Is that enough? {{uploads_per_day}} new songs a day, each new for {{fresh_days}}, makes {{fresh_pool}} at a time.

The held slots in a day's opened mixes come to {{fresh_slots_per_day}}, about {{slots_per_fresh_song}} for each new song.

Nearly all of those are heard, so a day of them tells its heard-through rate within about {{fresh_margin}}. That's enough to stop showing a dud early. A place from plays needs a few days of them.

Each new song may fill only so many slots a night, so a few songs can't take them all. Its slots are drawn at random among the listeners nearest it, and each row saves the chance of that draw.

At 03:10 the sound of "Kettle Song" puts it near "Slow River", and near about {{near_listeners}}. It fills only a few hundred slots that day, the average above. Spread over that many listeners, Ines getting it is a lucky draw, about one in {{kettle_odds}}.

It takes the held slot at 6 in her mix, and she hears it through on the morning train.

Most listeners near it meet it later in its week, or once it has a place from plays. A small job counts its first plays within minutes. Once it has enough, the night's index gives it a place from plays, like any other song.

A new listener has no plays either. On their first day they get a stored mix for the genres and artists they pick at sign-up, in their language. Go deeper follows their first day.

{{figure: map@first-listeners}}

Three slots of thirty go to songs with no record, and some are dull. And the average hides a spread: songs near many listeners fill more slots, and a singer with a small audience fewer.

Tuesday's mix is built. On the train home, Ines skips three songs in a row.

## Step 9: Change the next song after quick skips {#skip-streak}

At 18:20, on the train home, Ines leaves three upbeat songs, each within seconds. The mix was fixed at 03:10, and the next song is upbeat too. She wants something quiet, and a list made last night can't know.

> Think first: Ines has left three songs within seconds. What can answer within {{latency_budget}}, and what does it know that the mix didn't?

Let the app ask for a different next song. That change is a swap: after three early skips in a row, the app sends the mix id and the songs just skipped to the mix service.

The mix record already keeps the next {{backups}} of her ranked list as backups, with the values the builder used. The service scores them again, with what she did in the last minutes as extra inputs. Those are **session features**: inputs from what the listener did in the last minutes. Here, what she skipped, how fast, and how much each backup sounds like it.

Scoring them again takes {{swap_ms}} of one core, well inside the budget. "Low Tide" by Anna Kell, a quiet song near "Slow River", comes out on top.

It's her second song by Anna Kell, within the limit, and far from the first. So the step 7 rules allow it, and it plays next.

A swap changes one song, and the mix plays on after it. If she leaves the next upbeat song early too, the streak goes on, and another swap follows.

{{figure: evening-train}}

Why keep the values in the mix record? At the morning peak {{peak_opens}} open a mix. If each led to a swap that looked up its backups' values one by one, that's {{peak_swap_reads}}: a price a cache, a fast store in memory, could pay. Kept in the record, it's one read per swap.

Rebuilding her whole mix would mean every finder and a thousand scores between two songs. The backups already hold the next best.

How does this model learn to use a streak of skips? At first it trains on ordinary mix plays, each with the skips just before it. Once swaps ship, each one is logged like any song, and it learns from those too.

{{figure: map@skip-streak}}

Every mix record now carries its backups and their values, a bigger record for every listener each night. And a swap can only choose among backups picked at 03:10.

The mix now copes with her whole day. Each night a new ranker is trained on newer rows. Is it better than last night's?

## Step 10: Judge a new ranker on the next day's plays {#next-day}

On Wednesday night a new ranker is ready. It reads one new input, each song's saves over the last week. Nobody has heard a mix it built. Does it order songs better, and are its chances still real ones?

> Think first: The new ranker puts Tuesday's heard-through songs higher. What else must hold before it builds tonight's mixes?

By late Wednesday, Tuesday's wait for saves is over, so Tuesday is the newest full day. Hold out the two newest days: the new ranker trains on rows up to Sunday. Score Tuesday's reached songs with both rankers, and run two checks.

The first is order. For each listener, take every pair of a song heard through or saved and a song left early. Count the share that the ranker puts the right way round, and compare the two rankers.

The second is chances. Group songs by their guessed chance of an early skip. Of the songs given 30 in 100, about that many should have been left early. That's **calibration**: making a guessed chance match how often the thing really happens.

{{figure: by-band@guessed}}

Step 6 needs it, because the score adds chances. Here the top group runs high: songs guessed at 50 were left early 38 times in 100.

Those songs would be pushed down for skips that don't come. So the new ranker gets a small correction: a curve from each guessed chance to the rate really seen. The curve is fitted on Monday, a day the ranker never trained on, and Tuesday is checked again.

{{figure: by-band}}

Why not fit it on a training day? There the chances already look right, since the ranker learned from those very rows. The fault shows only on days it never saw.

Why not train on Monday and Tuesday too, for more rows? Then the checks would hold rows the ranker learned from, and say nothing about tomorrow. Each day joins training a night or two later, once newer days take over the checks.

Both checks run on everyone, and on slices: new listeners, new songs, each kind of device. Labels are plenty. A day holds {{rows_per_day}}, and new listeners alone give {{new_plays_per_day}}. The limit isn't size.

{{figure: map@next-day}}

A nightly refresh, with the same inputs and values, goes out once it passes and a shadow build agrees. A shadow build makes tonight's mixes beside the live ones, to compare, and nobody hears them. A new design or a new value goes on to step 12.

The price is that every row is a song the old mixes placed and a listener reached. So the check replays what old mixes chose, and favours a ranker that agrees with them. A song they never placed, or placed past where people stop, has no row to judge it by.

"Winter Orchard" sits at slot 24 of Ines's Tuesday mix, and she stopped at 18. For most listeners near it, it ranks just below the mix, and isn't played at all. So neither check says anything about it.

## Step 11: Let chance place a few songs {#random-slot}

"Winter Orchard" sits at slot 24 in Ines's mix, past where she stops. For most of the {{near_listeners}} near it, it ranks a little lower, just below their mix. The few who reach slot 24 are often in long sittings, with the phone in a bag. Is it a bad song, or a bad slot?

{{figure: orchard@deep}}

> Think first: "Winter Orchard" has almost no rows. Which rows of next month's table could show that it is good?

More data won't fix it: it holds more songs near the top, and still almost none from slot 24 or below.

Why not move up the songs ranked just below the mix? The ranker would pick the same few each night. We'd learn about those, and nothing about the songs it never moved.

So let chance place a few songs, and write the chance down. That's **exploration**: placing a few songs by a logged chance, to learn about songs the ranker wouldn't pick.

In {{random_pct}} of mixes, one song is drawn at random from the next {{draw_range}} below the mix in that listener's ranked list. It's put at a random slot among the first {{random_places}}, which nearly everyone reaches. Its row saves the chance it had of being drawn.

{{figure: orchard}}

It can't be drawn into Ines's mix, since it's already there. But for most listeners near it, it ranks just below the mix, where the draw reaches. On Thursday it's drawn into slot 3 of another folk listener's mix, and heard through.

Only opened mixes give rows, so in two weeks it gets {{orchard_plays}}. That pins its heard-through rate within {{orchard_margin}}.

Over those two weeks, such rows show it heard through more often than most songs at its rank. The next ranker moves it up, and Ines hears it in a mix of her own. A song with a much smaller audience takes longer.

Why save the chance? In training, a row counts once for each draw it stands for. A chance of one in {{random_weight}} counts that many times, so these few rows speak for all the songs like them that were never drawn.

They speak only for songs just below the mix. A song ranked deeper, or off the shortlist, is never drawn. Rows from songs the ranker put in the mix keep a weight of one.

The slot was drawn too, so the same rows show what the slot alone does to skips. Each of the first {{random_places}} gets enough random rows in a day to tell two slots' early-skip rates apart within {{slot_margin}}. So the slot is an input when training, and set to the first slot when scoring. The model learns what the slot does, then scores every song as if it played first, so no song is marked down for where it sat.

{{figure: map@random-slot}}

It must be chance alone, never the songs that look safest, for the same reason as moving songs up.

One song in {{random_pct}} of mixes is a weaker pick on purpose. And heavy weights let one odd row swing the model, so they're capped in training, and step 10's check of chances runs at full weight.

The new ranker passes every check on old plays, random rows included. Is it better for listeners?

## Step 12: Test on a few listeners, slice by slice {#live-test}

The new ranker passes the next-day checks, and the random rows agree. But every check uses plays from mixes it didn't build. And the goal is listeners coming back, which no old play can show.

> Think first: The new ranker wins on old plays. What would convince you it is better for Ines, without souring her mornings?

Run an **A/B test**: a live test that splits people into groups, each on one design. Split listeners, not mixes, by a fixed rule on the listener's id. Then Ines hears one design for the whole test. The rule mixes in a number of the test's own, a salt, so each test splits people afresh.

Why not give each night's mix to a design at random? Then Ines hears both designs on different days, and Tuesday's repeats come from Monday's design.

{{arm_pct}} of listeners get the new design, and an equal group the old. It runs for {{test_days}}, since a new mix pleases for a few days, and coming back takes a while to show. It's judged on coming back, the share of listeners who still listen in the second week, not on plays. A design that opens with catchy songs wins plays and loses listeners.

Beside that stand guardrails, checked every day. They watch early skips, repeats and how many artists are heard. They also watch plays of new artists, and how long a swap takes. A breach stops the test that day. So a regular gets a worse mix for a day, not two weeks.

{{figure: margins}}

How small a change can it see? That's the minimum detectable change: the smallest gap the test finds 80 times in 100. With {{arm_listeners}} in each group, it's {{all_mde}} in the share who listen in the second week, taking the worst case of a half.

New listeners are harder. A new listener needs a whole second week, so only the first week's joiners count: {{new_arm_listeners}} a group. For them only a change over {{new_mde}} shows. A slice a tenth that size can't decide alone, and the report says so.

Read the result for slices too: new listeners, regulars, small artists. A winner reaches everyone in growing shares, and a small group stays on the old design for longer, to catch what fades after the test.

{{figure: map@live-test}}

It takes two weeks for each idea, and half the people in a test may get the worse mix. Most ideas don't win.

That's the whole design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Ines's mix is built at night, and opened on the morning train.

{{figure: flow-build}}

Then three quick skips on the way home.

{{figure: flow-swap}}

And a day later, her Tuesday helps to train the next ranker.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what makes a mix hard: what a skip means, the songs nobody reaches, and the mix as a sequence. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the goal, the scale, repeats and artists, what we have today |
| 9 | Steps 1 to 3: the baseline, what a skip means, the values the builder read |
| 11 | Steps 4 to 7: a shortlist, finders, three chances, the rules on the mix |
| 8 | Steps 8 and 9: new songs and listeners, and the swap |
| 11 | Steps 10 to 12: checks on the next day, songs placed by chance, a live test |

Say early that songs nobody reached give no verdict, even if you only fix it near the end.

Expect a push on a device that reports every song as heard through, on a build that fails, or on small artists who never get heard. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with today's mix, and let Ines's days break each design in turn.

1. Nothing trained yet: her genres and the charts, built each night.
2. Plays that all look alike: three outcomes by the second, and no label for songs never reached.
3. A row that holds its own answer: save what the builder read.
4. A catalogue no model can score: a cheap shortlist, then the ranker.
5. A small singer on no list: places learned from what's played together.
6. An order that only counts finishing: three chances, weighed once each.
7. One band nine times: rules that build the mix as a sequence.
8. A song nobody has played: a place from its sound, and held slots.
9. Three quick skips: backups scored again with her last minutes.
10. A new ranker: the next day's plays, order and chances.
11. A song nobody reaches: a few songs placed by chance, with the chance saved.
12. Coming back, which no old play shows: a live test, split by listener.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews.

### A new listener's first day {#first-day}

Ade joins at noon. No mix was built for her last night, and she has no plays, so she has no place yet either.

{{figure: sign-up}}

Sign-up asks for a few genres and artists, and her language. A stored mix waits for each common set of picks, built each night from the best-heard songs of those picks. So her first mix opens as fast as anyone's.

From the first hour, the swap reacts to her quick skips, since it needs only her last minutes. That night her own mix is built, with her picks standing in for a place until she has enough plays.

{{new_listeners_per_day}} join each day, and every check reads them as their own slice.

### When the mix runs out {#past-thirty}

Some listeners reach the end of the thirty. Play goes on like a radio: first the backups, then the nearest neighbours of the last songs heard through, under the same rules.

These are chosen one song at a time, so session features count most. Each is logged like any row, under the same mix id.

### When the night's build fails or a part is down {#night-fails}

Say the ranker is down for part of the night. Some mixes aren't built by morning.

{{figure: fallback}}

Those listeners open yesterday's mix, less the songs they heard, or else the genres-and-charts mix. Either way the morning open is as quick as ever, and the record says which one they got.

A missing value is quieter. It shows up as a rising share of songs scored with a default, and sends the build back to the last ranker that didn't need it. The share of mixes built each night is a guardrail.

### Plays nobody heard {#pocket}

A phone in a pocket, or a car unit that reports every song as heard through, fills the logs with songs that look loved.

{{figure: by-device}}

So compare the heard-through rate by device and app version, every day. When one stands far above the rest, leave that device out of the heard-through guess until its app is fixed. Count the rows that removes, so a slice doesn't quietly vanish.

### Small artists and a loop that narrows {#long-tail}

Finders built from plays favour what's already played. Left alone, the loop narrows: popular songs get more slots, so more plays, so more slots.

Held slots and songs placed by chance let small artists in. The share of plays to new and small artists is a guardrail in every test. We promise variety for listeners, not equal plays for every artist.

### Who sets the values {#values}

The save and early-skip values are product choices, settled by tests on listeners. A change is tested like a model, since it moves every mix.

The swap may use its own values. When someone has just skipped three songs, one quiet song they hear through matters more than a save.

### Counting a row placed by chance {#random-rows}

A row placed by chance counts {{random_weight}} times, from its chance. Counting each row once for each draw it stands for brings back the real rates. A cap on the weight brings back a little distortion, so the check of chances uses the full weight.

A song the ranker put in the mix wasn't drawn, so its row keeps a weight of one. On a night the draw doesn't run, the chance saved is zero, and those rows are left out of the weighted count.
