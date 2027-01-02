## The question {#question}

A weather service shows two things for any place in the country: the weather now, and a short forecast. Its readings come from a few thousand weather stations. Most people look up the same few cities, but anyone may ask about any village. And when a storm comes, everyone asks at once.

{{figure: question}}

We'll follow one reader. Mira lives in Tarn, a hill village with no weather station. The nearest station is Ridge, on the mountain above her. The next is Harbour, down on the coast in the city of Port Ansel.

Keep one puzzle in mind. This morning Ridge reads 8 degrees, and Harbour reads 20. Mira's own thermometer says 15. What should her phone show? Step 3 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How current is "now"? | A change at a working station should show within {{promise_min}}. |
| How often does a station report? | Once a minute. Each has its own clock, and keeps its last few days of readings in its own memory. |
| Do we run the physics of the forecast? | No. The national weather centre publishes a file every six hours. We correct it each hour with our newest readings. |
| How local must an answer be? | A few kilometres is fine. |
| In a storm, is an older answer better than none? | Yes, if the page says how old it is. Never show old weather as if it were now. |

So the service must do four things:

- Collect and keep the readings of every station.
- Show current conditions for any place, with or without a station.
- Show a forecast for the next 48 hours and the next 7 days, refreshed every hour.
- Keep answering during a storm.

An answer that is old, or estimated, must say so. We're not building storm warnings, radar pictures, or the physics of forecasting, and one country is enough.

## The numbers that matter {#numbers}

Three numbers decide the shape. All of them rest on assumptions, which you'd agree with the interviewer.

- **{{readings_rate}}.** That is every station in the country. One database takes far more, so the writes are not the hard part.
- **{{page_loads}}** in an ordinary busy hour. That is more than one web server takes, and most of what one database can read. So repeated work is worth removing.
- **{{storm_loads}}** in a storm. The design must not do more work just because more people ask.

Many people hear "thousands of stations" and spend the interview scaling the part that was never under load. Say the first number out loud.

{{all-numbers}}

## Step 1: Show the weather at any place {#nearest}

Mira types "Tarn" and wants the temperature there now. Start with the simplest thing that can answer her.

> Think first: What's the simplest way to show Mira the temperature in Tarn?

Use one web server and one database. Each station sends its reading every minute, and the database keeps one row per station, with the latest.

A second table holds the country's places. It turns "Tarn" into a point, which is a latitude and a longitude. The server then checks the distance from that point to every station, and shows the reading of the nearest one.

{{figure: first-load}}

There are {{stations}}, and they don't move, so the server keeps the list in its memory. Checking that many distances takes well under a millisecond.

A geospatial index finds nearby points without looking at them all. It gives the same answer, but it's one more thing to run, and the plain check is already instant.

The cost is that the page repeats what one station says, however far away that station is. And each new reading replaces the last, so the past is gone.

## Step 2: Collect and keep every reading {#readings}

At 08:00, Ridge's new reading replaces its 07:59 one. The forecast will need the whole last day, and it isn't there. Worse, a reading that was held up on the way arrives late, and replaces a newer one.

> Think first: The stations send {{readings_rate}} in total, and one database takes about {{db_writes}}. How should we store them?

Keep both. One table gets a row for every reading, and another keeps the latest row for each station. Values stored this way, each with its time, are a **time series**: rows that say what was measured and when, added in order and rarely changed.

Some people put a log in front, such as Kafka. A log is a list of messages that only grows, which programs read at their own pace. It earns its place when messages come faster than they can be saved. Ours don't.

| Option | Verdict |
|---|---|
| A log in front of a database split over many machines | Works at a cost: it holds readings safely, but it's built for far higher rates, and it's two more systems to run |
| One table by station and time, on one database | Our pick |

The readings also get their own server, the collector. So a surge of page loads can't use up the server that the stations need.

The collector answers a station only once the reading is saved in both tables. A station that gets no answer sends it again. So some readings come twice, and some come late. The station and the time together name a row, and that handles both:

```sql
-- station and time name the row. If it's there already, do nothing
INSERT INTO readings (station, measured_at, temp)
VALUES ('Ridge', '08:00', 8)
ON CONFLICT (station, measured_at) DO NOTHING;

-- the latest row only ever moves forward
UPDATE latest SET measured_at = '08:00', temp = 8
WHERE station = 'Ridge' AND measured_at < '08:00';
```

{{figure: two-tables}}

In {{fig:two-tables}}, the 08:00 reading comes in twice and is stored once. Then the 07:59 reading arrives late. It takes its place in the history, and the latest stays at 08:00.

The cost is a table that grows all year. So we split it by day. An old day can then be moved to cheap files in one go.

Now we have every reading, but only from places where a station stands. Tarn has none.

## Step 3: Answer for a village with no station {#blend}

The nearest station to Tarn is Ridge, and it reads 8 degrees. Mira's thermometer says 15.

> Think first: The nearest station to Tarn says 8 degrees, and Mira's own thermometer says 15. What went wrong, and how do we do better?

Ridge stands at 1,500 m and Tarn at 500 m. Air usually cools by about 6 degrees for every 1,000 m you climb. So move Ridge's reading down to Tarn's height: 8 becomes 14.

{{figure: tarn@same-height}}

That's close. But it rests on one station. If Ridge sits in a cloud this morning, or its sensor sticks, Tarn is wrong and nothing shows it.

So ask the stations around the place. Take the nearest {{blend_count}}, move each temperature to the place's height, and average them. A near station counts for more: one at half the distance counts twice. Working out a value from the measured places around it is called **interpolation**.

Here it is with two stations, to keep the sum small. Harbour reads 20 at sea level, which is 17 at Tarn's height. Ridge is 4 km away and Harbour is 8 km, so Ridge counts twice.

{{figure: tarn@blended}}

The sum is (14 + 14 + 17) / 3, which is 15. The page marks it as an estimate.

Why four? Four stations usually stand on more than one side of a place, so a single cloudy one can't decide the answer. A fifth is further away still, and would change little.

An estimate isn't a measurement. It's good for temperature, and rougher for rain and wind, which can change within a few kilometres. On still nights, a valley can even be colder than the hill above it. So the label stays.

There's another cost. Every page load now reads several stations and does the sum again, even when nothing has changed.

## Step 4: Serve the popular cities from memory {#popular}

The busy hour brings {{page_loads}}. One web server takes about {{server_loads}}, so this is where one stops being enough.

Web servers are easy to add, since they keep nothing about a reader and any of them can answer. We run {{web_servers}}, behind a **load balancer**, a front door that shares requests out among them.

The database is harder to multiply. Each load reads it twice: once for the place, and once for its stations. That is {{page_reads}}, out of the {{db_reads}} one database can answer. It fits today, without much room.

> Think first: Port Ansel's page is opened {{city_loads_minute}}, and its weather changes once a minute. What should we stop doing?

Stop working out the same answer again. Keep the finished answer in a **cache**, a fast store that holds its data in memory, such as Redis. Each answer has a key, the name we look it up by. Here the key is the city's name.

A load looks in the cache first. If the answer is there, that's the end of it. If it isn't, the server works it out and saves it for {{cache_ttl_s}}. Then the answer expires, and the next load works it out again.

{{figure: city-minute@repeated}}

{{figure: city-minute@shared}}

| Option | Verdict |
|---|---|
| Add copies of the database to share the reads | Works at a cost: one is enough today and a storm would need {{storm_copies}}, all repeating the same sums |
| Keep each finished answer for a minute | Our pick |

One database could carry an ordinary day, so the cache isn't rescuing us yet. It's a trade. We stop repeating work, and make room for the storm.

The price is a little freshness. An answer can be {{cache_ttl_s}} older than the newest reading. We were asked for {{promise_min}}, so that fits. An hour would not.

This helps people who ask for a city by name. But when Mira taps "my location", her phone doesn't send a name. It sends a point.

## Step 5: Share one answer between neighbours {#squares}

Mira's phone sends its point to five decimal places. Her neighbour, 200 m away, sends a different one. The weather is the same. Yet neither can use the other's saved answer, because the keys differ.

> Think first: Mira and her neighbour stand 200 m apart, and their phones send different points. How can they share one saved answer?

{{figure: neighbours@points}}

Weather belongs to a place, not to a person. So cut the country into squares, {{square_km}} on a side, and keep one answer for each square.

In maps and weather, such a square is called a **grid cell**. The phone counts how many squares east and how many north of the country's corner it stands. Those two numbers are the square's id.

{{figure: neighbours@squares}}

| Option | Verdict |
|---|---|
| Save an answer for each exact point | Breaks: two phones almost never send the same point, so almost nothing is shared |
| Use the nearest named town | Works at a cost: fine in a city, but in the hills the nearest town can be far off and much lower |
| One answer per square | Our pick |

Typed names join in. "Port Ansel" is looked up once, and the answer is the square at its centre. The phone keeps that square beside the name, so next time it asks for the square directly.

"Any location" was endless. Now it's a fixed list of {{squares}}. The rest of the design leans on that.

Stations stand about {{station_gap_km}} apart. So smaller squares would mostly repeat the same estimate. The exception is steep ground, which a deep dive at the end comes back to.

The cost is that everyone in a square sees one answer, worked out for its average height. A hiker above Tarn sees the village's temperature. And two people on either side of an edge ask for different squares. Their answers are nearly the same. In return, the phone no longer tells us exactly where it is.

Current conditions now work anywhere. The page still says nothing about tomorrow.

## Step 6: Refresh the forecast on a schedule {#forecast}

The page must also show the next 48 hours and the next 7 days. Making one takes the whole file from the weather centre, and a day of readings from every station. That's minutes of work, and no one waits minutes for a page.

> Think first: One forecast run takes about {{forecast_run_min}}. When should it run, and for which squares?

Work it out before anyone asks. Every hour, a forecast job reads the centre's newest file and our last day of readings. It compares the two. If the file has been two degrees too warm along the coast, it takes two degrees off the hours to come there.

Then the job saves a forecast row for every square, in our database.

This is a **batch job**: work done for everything at once, on a schedule, with nobody waiting for it.

| Option | Verdict |
|---|---|
| Work out a square's forecast when someone first asks | Breaks: the correction compares the whole file with every station, so that reader would wait minutes |
| Run one job for every square, each hour | Our pick |

A page load does none of this. When a server works out an answer for the cache, it also reads the square's forecast row. Both are saved together.

{{figure: forecast-hour}}

{{fig:forecast-hour}} shows two runs. People keep the old forecast while a run works, and move to the new one when it ends. So a forecast can be a little over an hour old, and we work out squares nobody opens. Forecasts change slowly, so that's a fair trade.

What if the centre's next file is late? The job uses the last file again, with newer readings. The forecast gets slightly worse, and nothing stops.

One thing is still loose. The job writes its squares one by one, over the old ones. It could stop halfway.

## Step 7: Switch to a new forecast all at once {#switch}

The 14:00 run dies halfway. Tarn now says rain at four o'clock. The next village still has the 13:00 forecast, which says dry. And nobody has been told.

> Think first: The 14:00 run stops halfway. What should readers see, and how do we make sure of it?

{{figure: half-run@over-the-old}}

Readers should see the last forecast that was complete. So never write over the one they are reading. Each run writes a new **snapshot**: one complete set of answers, for every square, under the run's own number. That number is the hour the run was due, so this one is 14:00 however late it ends.

{{figure: half-run@own-copy}}

One small record, "current run", says which snapshot to read. It moves only when every square is there and the values are possible ones, with no village at 80 degrees. Until then, everyone reads the last good run.

{{figure: half-run@switched}}

For now, the snapshots and the record are rows in our database. A server reads the record, then the square's row in that run. Answers already in the cache catch up within a minute.

| Option | Verdict |
|---|---|
| Run it again quickly, over the same rows | Breaks: until it finishes, half the country has one forecast and half another |
| Save every square in one database transaction | Works at a cost: readers see the old rows until it commits, but then the old run is gone |
| A snapshot for each run, and a record that says which is current | Our pick |

A transaction is a group of writes that all show at once or not at all, and it's a right answer here. We prefer snapshots because the last good run stays. If a forecast turns out to be nonsense, a person points the record back, in one small write.

Say the 14:00 run hangs, and finishes after the 15:00 run. It must not put an older forecast back, so a run may move the record only to a higher number. The check and the move are one step, so no other run can slip in between. The late run is refused.

The cost is space for two or three forecasts at a time. And silence needs a watcher: if no new run is in place by half past, the people on call are told.

That finishes the ordinary day. Then, at 18:00, the storm reaches Port Ansel.

## Step 8: Build every answer before it's asked for {#every-square}

The whole country looks up Port Ansel. Its square gets {{city_storm_loads}}. Say we add web servers until they can all get in. There is still one database behind them, and once a minute Port Ansel's saved answer expires.

Working it out again takes {{rebuild_ms}}. In that time {{miss_pile}} look in the cache, find nothing, and each goes to the database.

> Think first: Port Ansel's saved answer expires in the middle of the storm, and {{miss_pile}} go to the database together. How do we stop that from happening?

On a good day that pile does no harm. The database works on {{db_connections}} at the same time, and clears it in a moment. But suppose something slows the database, so that each answer takes {{slow_rebuild_s}}. Now {{slow_pile}} are waiting before the first answer is saved.

{{figure: pile}}

Clearing that pile takes {{pile_clear_s}}, and no reader waits that long. All of it is the same sum, and the first query already had the answer. Meanwhile, every other square that runs out waits in the same line, and so do the stations' new readings. Many requests missing the same saved answer at once is a **cache stampede**.

| Option | Verdict |
|---|---|
| Let one load rebuild the answer, while the rest wait | Works at a cost: one query, not hundreds, but the whole city waits on it |
| Serve the old answer while one load rebuilds it | Works at a cost: good for a busy square, but a quiet one may hand out an answer from hours ago |
| Copy every station's latest row to each web server, and blend there | Works at a cost: loads stay off the database, but servers can disagree for a minute. A deep dive compares it |
| Build every square each minute | Our pick |

So we handle current conditions just like the forecast. Once a minute, a small service called the builder reads the latest row of every station. It works out every square, and writes a new snapshot beside the last one. Then one record moves to it.

{{figure: each-minute}}

Both kinds of snapshot now live in the cache, the forecast's and this one. Each has its own current record there. The cache lets a run move a record only to a higher number, and does the check and the move in one step.

A builder's run is numbered by the minute it was due. Every run reads the time from the cache's clock, so a run on another machine counts the same way.

Nothing expires on a timer any more. Answers are replaced. An old snapshot goes only once a newer one has been in place for a few minutes, so a load that is halfway through it can finish.

Place names hardly ever change. So each web server holds that table in its own memory too. Now a page load works nothing out, and never touches the database. However many people come, the database sees one builder a minute, and one forecast job an hour.

This is cheap only because the list is short. {{squares}} is a few seconds of sums. One full set, forecasts included, is {{snapshot_bytes}}, and one machine's memory holds that a few times over.

The cost is that most of those squares are never opened. For a whole planet of small squares, we'd have to think again.

The database is safe. But every load still comes to our web servers.

## Step 9: Take the storm's surge of readers {#surge}

After the evening news, loads climb to {{storm_loads}} within two minutes. That needs {{storm_servers}}, and we run {{web_servers}}.

> Think first: Loads jump to {{storm_loads}} in two minutes. What can answer them without more work from us?

| Option | Verdict |
|---|---|
| Add web servers when the load climbs | Works at a cost: a new one takes {{server_start_min}} to start, and the surge is here in two |
| Keep enough servers for a storm all year | Works at a cost: simple, but nearly all of them sit idle on most days |
| Let servers near the readers answer repeated squares | Our pick |

Those servers are a **CDN**, a network of servers near readers that keep copies of answers. It suits us because an answer depends only on the square. Everyone who wants Port Ansel asks for the same address. So the CDN can hand out one copy for {{cdn_ttl_s}}.

{{figure: one-request}}

When a copy runs out, the CDN sends us one request and holds the others until it returns. Its servers are in many cities, and they don't each ask us. They ask one group of CDN servers in the middle, the shared layer, and only that layer asks us. Each copy says when it was made, so passing through both layers doesn't make it live past that minute.

So we see each square about once a minute. If somebody looks at every square in the country, that's {{origin_bound}}. Twice as many readers don't raise it.

Typed names have an address too, "the square of port ansel". The answer almost never changes, so the CDN keeps it for a day. Only a name nobody has typed that day reaches us, such as a tiny village or a new misspelling. If that's {{odd_name_share}} of the storm's loads, it's {{odd_names}}, answered from a web server's memory.

{{figure: surge-load}}

That part does grow with readers. Still, the two together are less than an ordinary busy hour sent us before, so the same {{web_servers}} are enough.

The cost is one more wait. Follow a change at a station to the page, and take every wait at its worst.

{{figure: freshness}}

The station's minute, a slow network, the builder and the CDN add up to {{freshness_s}}. We promised {{promise_min}}, which is {{promise_s}}. And we now depend on the CDN, which a deep dive takes away.

Readers are served. But what are we serving them? At 18:10, Harbour lost power.

## Step 10: Notice when a station goes silent {#silent}

Harbour's last reading was wind at 30 km/h, at 18:10. Ten minutes later its row still says so. Airport, further from the centre, reads 95. Blend the two, and Port Ansel's page says 43, in the worst wind of the year.

> Think first: Harbour lost power at 18:10, and its last reading says 30 km/h. It is 18:20. What should Port Ansel's page show?

{{figure: wind@both}}

Here is that sum, with just the two nearest stations. Harbour is 2 km from the centre and Airport is 8 km, so Harbour counts four times. (4 x 30 + 95) / 5 is 43.

The sum is right and the input is wrong. Harbour isn't calm, it's silent. The difference shows in the reading's age, so the builder now checks for **staleness**: how old a value is, and whether it may still be used.

When it takes the nearest {{blend_count}}, it skips any whose last reading is more than {{silent_after_min}} old. It takes the next nearest instead.

{{figure: wind@skipped}}

If no station within {{search_km}} is fresh, the square shows the forecast for this hour, and says that's what it is. Every answer carries the time of its oldest reading. And someone is told that Harbour is silent.

Why {{silent_after_min}}? Too short, and one lost message drops a good station. Too long, and the page shows calm in a storm. This is five missed readings in a row, more than a brief drop in the link.

Age needs one clock, and it's ours. A station's own clock may run slow, and then every reading looks old. So each message also carries the station's time as it's sent. The collector compares that with its own clock, and corrects the reading's time by the gap.

When the power returns, Harbour sends what it kept. Those rows go into the history at the time they were measured. Only its newest becomes the latest, by the rule from step 2.

The cost: for up to {{silent_after_min}}, the last reading still counts. After that the answer is rougher, since it rests on stations further away.

Stations can fail. So can our own machines, and in the same storm.

## Step 11: Keep answering when our own parts fail {#last-good}

At 18:30 the database's machine stops. The builder has nothing new to read, in the busiest hour of the year.

> Think first: At 18:30 the database stops. What do people in Port Ansel see at 18:31, and at 19:15 if its standby fails too?

No error, because the 18:29 answer is still sitting in several places.

{{figure: layers}}

- **The cache** holds the 18:29 snapshot, because only a newer one removes it. It covers every square.
- **The CDN** keeps to its one minute while our servers answer. If they don't, it may hand out an older copy, since that beats an error. It only has squares that somebody opened lately.
- **The phone** keeps what it saw last. If Mira has never opened a place, and nothing answers, the page says it can't reach us.
- **Files** hold the last few snapshots. The builder fills an empty cache from them.

So the page says "as of 18:29". A lesser answer that says so, in place of none, is called **graceful degradation**.

Meanwhile a **standby** takes over, a second copy of the database that is kept ready. A watcher on a separate machine sees that the first has stopped answering, and moves everyone to the second within {{takeover_s}}.

The watcher cuts the old one off from the network first. Otherwise the old one might wake up, and both would take writes. A few minutes later the page is current again.

No answered reading is lost in the move, because the collector now answers a station only once both databases have the row. At our rate, nobody notices the wait.

If the standby itself is down, we go on with one copy, and someone is told. When it comes back it has gaps, so the watcher won't move to it until it has every row again. Should the only copy die, the stations still hold their last few days. Older days come from the copy we save to files each night.

Everything else that worked alone gets a spare as well.

| What stops | What takes over |
|---|---|
| The load balancer | The other one of a pair, at the same address |
| The cache | A second cache. The builder and the forecast job write to both |
| The collector | A second one. A station that gets no answer tries the other address |
| The builder | A spare, which the watcher starts if no new snapshot appears for two minutes. Two at once do no harm: each writes its own set, and the record takes only one for each minute |
| The forecast job | The watcher starts it again. It keeps the hour's number, and writes a new set |

Now the bad evening: the standby fails too. Step 10 dropped readings after {{silent_after_min}}, because fresher stations were there to use. Here nothing is fresher, so the whole page stays up with its time on it.

After {{hide_after_min}} the phone hides the old conditions, and shows the forecast for this hour instead. By then a storm has often moved on, so the forecast is likely the better guess.

{{figure: outage}}

At 19:15, people in Port Ansel see that forecast, labelled as one. The cache still has it, from the last run before the outage.

The cost is a second copy of most parts, and older weather, clearly marked. Losing the whole data centre is a deep dive.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a reading on an ordinary morning.

{{figure: flow-reading}}

The builder writes each snapshot to both caches and to the files. If it dies between writing and switching, nobody is sent to the half-finished set.

The second is Mira opening the page. Most loads end at the CDN, and this is one that doesn't.

{{figure: flow-load}}

The third is the forecast, once an hour.

{{figure: flow-forecast}}

And here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on two ideas: one answer per square, and answers that are ready before the storm. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how current, how local, who makes the forecast, and what to show when things fail |
| 9 | Steps 1 to 3: one server, every reading kept, an estimate for a place with no station |
| 8 | Steps 4 and 5: saved answers, then one per square |
| 8 | Steps 6 and 7: the hourly forecast, and switching to it |
| 15 | Steps 8 to 11: the storm, in three parts |

Expect a push on one of these. Each has an answer on this page.

- What does a village with no station see?
- Why can't the surge reach the database?
- A forecast run dies halfway. Who notices?
- How do you know a station is silent, and not just calm?
- The CDN itself goes down in the storm. What then?

What each level should show:

{{levels}}

## Recap {#recap}

We built for an ordinary morning, then sent one storm through it.

1. One server showed the nearest station's reading.
2. Every reading is kept, on one database, because the writes are small.
3. A place with no station gets an estimate from those around it.
4. Finished answers are saved, and each square of the country has just one.
5. A forecast is made each hour, and shown only when it's complete.
6. In the storm, every answer is ready before it's asked for, and copies sit close to readers.
7. A silent station is left out, and when a part fails, its last good answer is shown with its time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Finding a place by name {#place-search}

The table of places has a name, a region and a square for each. It's small, and each web server holds it in memory, sorted by name. So finding every name that starts with "tar" is quick.

As someone types, suggest places, but only after three letters and a short pause. Many people type the same beginnings, so the CDN answers most of them.

Two villages may share a name. Show both, with their regions, and let the reader choose. The phone saves the chosen square, not the name.

Squares have a limit of one request each a minute. Names don't, since people can type anything. So we cut a name to a sensible length, and limit how many searches one address may send.

### A station that reports nonsense {#bad-readings}

A sensor sticks, and a station on the plain reports 60 degrees. It's fresh, so step 10 doesn't catch it.

{{figure: odd-station}}

Two checks do. Is the value possible here at this time of year? And does it fit its neighbours, moved to the same height? A reading that fails is flagged: it stays in the history, but the builder leaves it out.

Be careful with the second check. A storm front really can drop ten degrees in minutes, at one station first. So a sharp change is held back only until a neighbour shows it too. If none does within the hour, a person looks at the station.

A reading also has to come from a real station. Each station has its own secret key, and signs what it sends. The collector refuses a message whose signature is wrong.

A station's clock can run fast. Step 10's correction handles that. The row keeps the station's own time as part of its name, so a resend still matches, and holds the corrected time beside it. That corrected time decides which reading is newer.

### How big should a square be? {#square-size}

Squares of {{small_square_km}} would be finer. There would be {{small_squares}}, and one full set would take {{small_bytes}}.

{{figure: square-sizes}}

Memory can be bought, but time is harder. One builder would need {{small_build_s}} for a set, and it has a minute. So several builders would each take a part of the country, and the record would move when all of them finish.

Steep ground is where it matters. One square near Tarn holds the village and a ridge far above it. But the height correction is a small sum. So send the square's average height with the answer, and let the phone correct for its own height.

Cut the squares in kilometres, not in degrees. A degree of longitude gets narrower further north, so equal degrees make thin squares there.

### Keeping years of readings {#old-readings}

A year of readings is about {{year_bytes}}. One disk holds that. But only the recent days need to be quick to read.

Each day is its own table. At night it's copied to cheap files, and copied again if late readings come in. After a few weeks the file is checked against the table, and the table is dropped in one step.

Few questions about the past need every minute. So keep a summary for each station and hour, with the lowest, the highest and the average. "The coldest night in ten years" then reads far fewer rows.

### Refreshing faster in a storm {#storm-refresh}

An hour is a long time when a storm front is moving. So add a second, smaller job. Every ten minutes it makes a forecast for the next three hours, and only for the squares near the storm. That's far less work than the full run.

Its results form a small snapshot, with its own record. A web server looks there first for the next three hours, and takes the rest from the hourly one. If the small job stops, its snapshot is ignored after twenty minutes, and the hourly forecast shows again.

Stations near the storm can also report every ten seconds. If every station did, that would be six times the readings, which one database still takes.

### If the CDN goes away mid-storm {#no-cdn}

Then the whole {{storm_loads}} come to us. Our {{web_servers}} take {{site_loads}}, which is {{site_share}} of them.

{{figure: without-cdn}}

Turn the rest away at once, at the load balancer, before they cost us anything. A phone that's turned away shows its saved answer, with its time.

It then waits before it asks again. The wait is random, and doubles each time. If every phone retried after the same ten seconds, they'd all come back together.

Each web server also keeps the busiest squares in its own memory for a few seconds. Port Ansel is then answered without even asking the cache, so each server takes more loads. Meanwhile new servers start, which takes {{server_start_min}}.

Someone may also try to get past the CDN on purpose, by asking for squares that don't exist. Each one is a new address, so no copy helps. The id says which row and column it means, so we refuse one outside the country without looking anything up.

### Losing a whole data centre {#second-site}

Step 11 covers one machine. A flood or a power cut can take the whole building.

So run a second site in another part of the country, with its own database, builder, job and caches. Every station sends each reading to both sites. Each site builds its own snapshots from those, and keeps its own current records. So neither waits for the other.

The CDN asks the first site, and moves to the second when the first stops answering. Both are always working, so there is nothing to start up.

A site that was down for a day copies the missing rows from the other. The station and time still name each row, so nothing is stored twice.

### Other ways {#other-ways}

**A hundred times more readings.** That's {{busy_readings}}, more than one database takes. Now the log from step 2 earns its place, and the history is split by station over a few databases. The builder keeps the latest readings in memory, fed by the log. Nothing after it changes.

**Blend on the web servers.** The latest rows of all the stations are only {{latest_bytes}}. So each web server could copy them once a minute, and blend a square when someone asks for it. No load reaches the database, and no pile forms.

That's a good design too. We build ahead because the forecast needs full sets anyway, and one switch then serves both. Every server shows the same answer, and a new server finds it ready even while the database is down. On a planet of tiny squares, where most are never opened, blending on request wins.

**Push updates to open pages.** A page left open can ask again every minute, and the CDN answers it cheaply. A connection held open for each reader is a lot of work for news that changes once a minute.
