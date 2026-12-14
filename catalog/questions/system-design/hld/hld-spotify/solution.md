## The question {#question}

Design a music streaming service. People search a large catalog, play songs at once, build playlists, and pick up where they left off on another device. Millions listen at the same time, often on slow mobile networks.

Show how a song reaches a phone without stalling, and how the next song is chosen. Show how playlists stay the same on every device, and how play counts stay exact enough to pay rights holders, the labels and artists paid for each play.

{{figure: question}}

We'll follow one listener, Maya, through one evening. She rides the train home in Portugal on a weak signal, plays a song and hears the next. At 18:00 she presses play on a new album, with millions of others. At home she picks up on her laptop, and edits a playlist on two devices at once.

Here's one problem to keep in mind. On the train, Maya's phone gets {{slow_net_bytes_s}}. The song needs {{audio_bytes_per_s}} at the normal rate, the bytes of audio we send for each second of sound.

So the audio arrives slower than it plays, as {{fig:slow-link}} shows. How can it play without stopping? Step 4 answers it.

{{figure: slow-link@normal}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people listen, and how much? | About {{concurrent}} at the same moment at peak. On an ordinary day {{daily_active}} listen, and each starts about {{plays_per_listener}}. The catalog holds {{catalog_tracks}}. |
| Which devices and networks? | Phones, laptops and speakers. A mobile link can be as slow as {{slow_net_bytes_s}}, below the rate we normally send. |
| How fast should a song start? | Sound within {{first_sound_s}} of the tap, even on that slow link. |
| Can a track be blocked somewhere? | Yes. A track may be blocked in some countries, and it must never play there. |
| How exact must play counts be? | Exact enough to pay rights holders. A play counts after {{count_s}} heard. Retries and replays must not count twice. |
| Can a listener move between devices? | Yes. They pick up at the same song and place on another device. |
| How do playlists behave? | Some are private, and some are shared with friends, who may read them or also edit them. An edit shows on every device within a few seconds, and no edit is lost without a word. |
| What plays next? | The listener's queue first, then an autoplay list worked out ahead of time. A simple rule is fine; ranking it well is another question. |
| How should search order its matches? | Most played first. Fixing typos can wait. |
| What happens when a big album comes out? | Millions press play in its first minute. You decide how the system copes. |

So we're building five things around one catalog:

- Search: find a track by title, artist or album as you type, most played first.
- Playback: sound within {{first_sound_s}} of a tap, no stalls even on a slow link, and never where the track is blocked.
- What plays next: the next song with no gap, from the queue and then an autoplay list.
- Counts: each play heard for {{count_s}} or more, counted exactly once, for rights holders. The counts the app shows may lag by seconds.
- Sync: resume on another device, and each playlist the same on every device within seconds, edited only by those allowed.

We're not building a good autoplay ranking, or typo fixing. Uploads, payments, plans, offline downloads, podcasts, video and lyrics can wait.

## Step 1: Find a song in the catalog {#search}

Maya types "lant" on the train. Matching songs, artists and albums should show before she types the next letter.

> Think first: The catalog holds {{catalog_tracks}}. How does "lant" find its songs before Maya types the next letter?

Start with a catalog database: one row per track, with its title, artist, album, and the countries where it may play.

Asking it for titles that hold "lant" fails. An ordinary database index keeps whole titles in order. It finds titles that start with some letters, not ones that hold them in the middle, like "Paper Lanterns". So each keystroke reads all {{catalog_tracks}}.

Instead, a search service keeps an **inverted index**: a list from each word to the tracks that hold it. The word "lantern" leads straight to Lantern Street.

But "lant" isn't a word yet. So the index keeps its words sorted, like a dictionary. Search jumps to the first word that starts with "lant", and reads on until the words stop matching, as {{fig:word-lists}} shows.

{{figure: word-lists}}

Search answers with track ids, the short names the rest of the system uses for tracks, with the most played first, by counts that step 7 builds. A job adds each new track as it lands, so the cost is a short delay: a new track shows in search seconds late.

Maya has Lantern Street's id. Now it has to play.

## Step 2: Play a song {#play-from-servers}

Maya taps Lantern Street. It must start at once. And a track blocked in Portugal must never play there.

> Think first: What's the least that makes Lantern Street play, and never in a country where it's blocked?

A playback service takes the tap. It looks up the track's row in the catalog, and refuses a track blocked in Maya's country. Otherwise it reads the audio file and sends it to the phone, which plays as soon as the first part arrives.

The files live in **object storage**: a store of large files, each kept by its name, and cheap for a catalog this big.

{{figure: country-check}}

{{fig:country-check}} checks two tracks against Portugal. Lantern Street may play there. Night Ferry is blocked, so playback refuses it, and no audio leaves.

Hiding a blocked track from search wouldn't be enough: a friend's shared link still reaches it. So the check sits where the audio is handed out. If the phone read files from storage itself, nothing would check, and anyone with the file names could take the whole catalog.

This works, with the country checked in one place, on every play. But every byte of audio now passes through our playback servers. How much is that at the evening peak?

## Step 3: Send the audio from near the listener {#edge}

At the evening peak, {{concurrent}} people are listening, each to their own stream.

> Think first: {{concurrent}} people listen at the evening peak. How much audio leaves each second, and which machines should send it?

At the normal rate, a fair average, that's {{egress}} of audio. One of our servers sends about {{origin_node_bytes_s}}. {{fig:egress-bars}} draws the two to scale.

{{figure: egress-bars}}

More playback servers would work, but it takes {{server_count}} machines just to send audio. That plans each one at half load, half of what it can do, to leave room for bursts. It adds one spare in case a machine fails. And they'd sit in one place, far from most listeners.

So send the audio from a **CDN**: many edge sites near listeners, each keeping copies of the files people fetch. An edge site is a room of servers in a city, such as Lisbon. {{edge_sites}} carry the peak, at half load with one spare.

Playback still checks the country on every play. But it answers with a signed link instead of the audio: an address on the CDN, valid for a few minutes. Its signature is a short code made from the address, the expiry time and a secret key that only we and the CDN hold. Nobody else can make a valid link, or change one.

{{figure: signed-link}}

The nearest edge site checks the signature, then looks for its copy, kept by the file's path without the signature, so every listener shares one copy. A site that lacks the file has a miss: it fetches the file from object storage, keeps a copy, and answers.

When a link expires, after a long pause, the phone asks playback again, so the country is checked again.

The cost: we pay the CDN for every byte. The sites answer about {{edge_hit_pct}} of asks from their copies, so misses still pull {{edge_miss_bytes}} from object storage at peak. And a copied link works anywhere for a few minutes, for one track.

The edge is near Maya now. But on the train, her link still gets less than the song needs.

## Step 4: Keep playing on a slow link {#three-rates}

Maya's phone gets {{slow_net_bytes_s}} on the train. Lantern Street at the normal rate needs {{audio_bytes_per_s}}. It arrives slower than it plays.

> Think first: Maya's phone gets {{slow_net_bytes_s}} and the song needs {{audio_bytes_per_s}}. What can the player do?

The phone keeps a buffer: audio that has arrived but not yet played. When audio arrives slower than it plays, the buffer shrinks, whatever its size. A bigger one only delays the stall.

So send less audio a second. Cut every track into pieces of {{chunk_s}}, and keep each piece at three rates: low, normal and high. All three are cut at the same moments, so the player can switch rate between any two pieces.

Here's the problem from the start, worked through. A normal piece is {{chunk_bytes}}, and on Maya's link it takes {{normal_fetch_s}} to arrive. It plays for only {{chunk_s}}, so each piece leaves the buffer shorter, until the music stops. A low piece takes {{low_fetch_s}}, so each one adds a few seconds to the buffer, as {{fig:slow-link}} shows.

{{figure: slow-link@low}}

Playback now answers a tap with a manifest, a small file that tells the player where every piece is. It holds one signature that covers the track's whole folder, and a pattern that names each piece at each rate. {{fig:pieces}} shows Lantern Street's pieces.

{{figure: pieces}}

The player picks the rate piece by piece. This is **adaptive bitrate**: the player sets each piece's rate by how fast the last ones arrived. It starts low, and climbs only when recent pieces arrived well inside the time they play. It drops as soon as one comes slow, and the seconds it holds ahead cover that one.

{{figure: train-ride}}

In {{fig:train-ride}}, the player stays low through the tunnel, then a few fast pieces let it climb to normal.

The first sound needs one more change. Even a low piece takes {{low_fetch_s}}, too long after a tap. So each track's first piece is short, and at the low rate it arrives in {{short_start_s}}.

A short piece also ends fast, though. If a full piece came next, it would still be on its way, and Maya would hear a stall.

So the opening pieces grow. The first two are {{short_chunk_s}} each, then come {{third_piece_s}}, {{fourth_piece_s}} and {{fifth_piece_s}}, and every piece after is {{chunk_s}}. A low piece arrives faster than it plays, so each lands while the one before it plays.

With its small manifest first, Lantern Street starts within {{first_sound_s}} of Maya's tap, and doesn't stop.

The cost: three copies of every track, {{storage}} for the catalog. And on the train, Maya hears the low rate. When the song ends, the next one's first piece still has to cross her slow link.

## Step 5: Start the next song without a gap {#next-track}

Lantern Street ends, and Low Orbit is next in Maya's queue. Say the player only asks for it now. Its short first piece takes {{short_start_s}} to arrive, and Maya hears silence between the songs.

> Think first: Low Orbit's first pieces take seconds to arrive on the train. How does Maya hear no gap?

First, where the next song comes from. A library service keeps what belongs to each listener: for now, their queue, the songs they chose to hear next, and an autoplay list for when it runs out.

A nightly job builds the autoplay list with a simple rule: the tracks people most often play right after the ones Maya plays. It reads the record of plays that step 7 builds.

{{figure: up-next}}

Then close the gap with a **prefetch**: fetching the next song's first pieces before it's asked for. The player keeps up to {{prefetch_s}} of audio ahead, and a song's end doesn't stop it. Once Lantern Street's last piece is in, it asks playback for Low Orbit. After the usual country check, it gets the manifest and fetches on into the same buffer.

{{figure: song-end@after}}

{{fig:song-end}} shows both ways. Fetched at the end, Low Orbit starts after a silence. Fetched early, it starts the moment Lantern Street stops. If playback refuses the next song because it's blocked in Portugal, the player skips to the one after.

Fetching the whole next song would work too, at a cost. A skip wastes all of it, and on a slow link it steals time from the song that's playing.

Even {{prefetch_s}} ahead sends some audio for nothing. About {{prefetch_waste_pct}} of next songs are skipped before they play, each wasting what was fetched for it.

Against songs of {{track_s}}, that comes to about {{waste_share}} more audio in all. Skipping the song that's playing also throws away what's buffered, up to {{prefetch_s}}.

And a buffer only helps when it holds something. If it's nearly empty when a song ends, the next one stalls at its start.

So far, every fetch found its piece at the edge, or caused one miss. At 18:00, nobody has Kestrel yet.

## Step 6: Survive a big release {#release}

At 18:00, Ilse Marrow's new album, Kestrel, comes out. {{release_fans}} press play in its first minute, Maya among them. No edge site has a single piece of it.

> Think first: {{release_fans}} press play on Kestrel in its first minute, and no edge site has it. What reaches object storage?

That's {{first_chunk_rps}} for Kestrel's short first piece. An edge site keeps a copy after its first miss. But that fetch takes a moment, and every ask that comes meanwhile misses too. Every site is cold at once, holding none of the album, so all those asks reach object storage.

{{figure: release-bars}}

They need {{release_load}} for one piece, all from the storage node, the one machine of object storage, that holds it. We plan that node to send {{node_plan_bytes_s}}, half of what it can, as {{fig:release-bars}} shows.

That's past our plan, though not past what the node can send, and only while the first fetches are out. But a node past its plan answers slowly. So those fetches take longer, more asks miss while they wait, and the load feeds on itself. Every later piece meets the same wave, a few seconds behind.

The fix is **request collapsing**: many asks for one missing file, answered by one fetch. Inside an edge site, a load balancer, the machine that hands each ask to a server, sends every ask for one path to the same server. That server asks object storage once, and holds every other ask for that piece until the answer comes. Then it answers them all from its new copy.

{{figure: release-crowd@after}}

In {{fig:release-crowd}}, five fans at the Lisbon edge site press play within a moment. The first ask misses and goes to object storage. The next four find a fetch already under way, and wait. One read, five answers, and every later fan is a hit.

However many fans press play, object storage now sees about one ask per edge site for each piece and rate: {{edge_sites}} in all.

| Option | Verdict |
|---|---|
| More copies of each piece in object storage | Works at a cost: it spreads the asks, but the misses still grow while the first fetch is slow |
| Put the album's first pieces on every edge site before 18:00 | Works at a cost: the release must be known ahead, and a song that spreads by surprise gets no warning |
| One ask per piece from each site, the rest held | Our pick |

The cost is a short wait for the first fans at each site. If storage is slow, the server asks again while the held asks wait. After a second or two they give up, and each player retries after its own random delay, so the retries spread out.

Playback meets the same crowd: every tap reads Kestrel's catalog row, {{first_chunk_rps}} for one row. So playback keeps rows in memory, each for a minute at most, with a version raised when its countries change. A notice from the catalog names the new version, and playback drops any older copy, even one it was loading just then. If a notice is lost, the copy still expires within the minute.

The audio is handled. But nothing yet counts a play, and that's what rights holders are paid on.

## Step 7: Count a play once it's been heard {#play-events}

Rights holders are paid per play, and a play counts once {{count_s}} of it has been heard. The simplest count adds one when a song is asked for. Then Maya's skip of Copper, two seconds in, is paid as a play.

> Think first: Maya skips Copper after two seconds. Who knows that, and how does it reach the count?

Only the phone knows what was heard. Playback saw a request, and the edge sites saw pieces fetched. But a fetched piece isn't a heard one: the next song is fetched early, and sometimes skipped.

So the phone reports it. As a song plays, the phone writes the play to its own storage: the account, the device, the track and the seconds heard. When the play ends, it sends this as a play event, a short record of something that happened. It keeps the event until it gets an answer, so an app that dies mid-song sends it on its next start.

A collector service takes the events, and stamps each with the time it arrived. It appends each to a **log**, such as Kafka: a list of events kept in order, that each reader goes through at its own pace. The log keeps every event on several machines, and the collector answers the phone only once they all hold it.

A counter reads the log, and adds each play of {{count_s}} or more to its track's total in a counts store, a database of totals. An archiver reads the same log, and writes every event to daily files in object storage, which we keep.

{{figure: plays-counted@events}}

In {{fig:plays-counted}}, Maya's evening is counted both ways. Per request, Copper is paid. From events, it isn't.

The collector could add to the totals itself. That costs a database write before every answer, and leaves no raw record to count again from if a total goes wrong.

The database would also take every burst. At peak, {{peak_play_qps}} events arrive, one per play. At 18:00, plays of Kestrel's first song alone end at {{hit_row_writes}}, all on one row, and one store node takes about {{kv_node_writes}}.

The log soaks up those bursts, at the cost of a lag: totals trail it by seconds. The files grow by {{event_log_day}} a day.

One problem remains. A phone that never hears the answer sends its event again.

## Step 8: Count each play only once {#count-once}

In a tunnel, Maya's phone sends Lantern Street's event. The collector writes it to the log, but the answer is lost. The phone sends it again, and the counter adds Lantern Street twice.

> Think first: Maya's phone sends the same event twice because an answer was lost. What makes the second one count for nothing?

Track, time and listener can't tell a resend from a new play: Maya may play Lantern Street twice in a row, and that's two plays.

So the phone gives each play an id when it starts, and every resend carries the same id. An id like this, which lets a resend count only once, is an **idempotency key**.

{{figure: plays-counted@resent}}

The check sits where the totals are written, not in the collector. A counter that crashes restarts from the last position it saved in the log. So it reads some events twice, long after the collector let them through.

The log is split into partitions by play id: slices that each counter reads one of. A hash of the id, a number worked out from it, picks the partition. So every copy of a play reaches the same counter.

Each partition keeps its own rows in the counts store, all on one store node. They hold the ids it saw in the last day, its own total per track, and its position in the log. A track's total is the sum over partitions, so at 18:00 Kestrel's song isn't one busy row.

The counter reads events in batches, and skips any id it has seen. It writes a batch's new ids, totals and position in one transaction, a group of writes that lands whole or not at all. {{fig:counter-crash}} shows why.

{{figure: counter-crash@together}}

Say the counter saved them apart. It reads positions 41 to 50, saves the new totals, and crashes before saving the ids and the position. It restarts at 41, and the whole batch counts twice. Saved together, either all of the batch is in, or none of it.

A counter can also stall, be replaced, then wake and try to save an old batch. So the transaction lands only if the saved position is still where its batch began.

The cost is memory: {{dedupe_bytes}} of ids, kept for a day. A resend more than a day late counts again. And a counter's bug lands straight in the totals rights holders are paid on.

## Step 9: Settle the counts for payment {#recount}

Maya's tablet plays Low Orbit, sends its event, and loses the answer. Then its battery dies. Three days later she charges it, and it sends the event again. The counter forgot that id after a day, so the play counts twice.

> Think first: A resend arrives three days late, after the counter forgot its id. How do rights holders still get paid right?

{{figure: late-play}}

The counters could keep ids longer, but {{recount_days}} of ids is {{month_ids_bytes}} in the counts store. And a counter's bug would still have nothing to be checked against.

Instead, pay from a recount. Each night a job counts one day's files again, from scratch, and applies the {{count_s}} rule again. It keeps one event per play id, checked against the ids of the last {{recount_days}}. Those ids sit in files of its own, cheap to hold and read once a night.

It files each play on the day the collector stamped, since a phone's clock can be wrong or set by hand. And it starts on a day only once the archiver has written that day's last event. The log keeps events for a few days, so a slow archiver catches up without losing any.

Its totals are what rights holders are paid. It also compares them with the live totals, and a gap means a bug to chase. This is **reconciliation**: counting again from the raw records, and checking the live count against it.

{{figure: two-counts}}

The cost is time. Paid counts come a day late, as {{fig:two-counts}} shows, and the app's counts may be a little off until then. And "exactly once" has an edge: a resend more than {{recount_days}} late is still paid twice.

Maya gets home. Her laptop should start Tidewater where the phone left it.

## Step 10: Pick up on another device {#resume}

Maya pauses Tidewater on her phone at the station. At home, her laptop should start it at the same place.

> Think first: How often should the phone save Maya's place, and which save wins?

The library keeps one small row per listener: the track, the seconds in, and the device. The phone saves its place on pause, on a seek (a jump to another point in the song), on a change of song, and once a minute while playing. The laptop reads the row when it opens.

Each save replaces the one before. This is **last write wins**: the latest save decides. It suits a place, since only the newest one matters.

Saving every second would lose less. But that's {{concurrent}} writes a second, one per listener, on {{each_second_nodes}} at half load. All it buys is a fresher place after a crash, a second back instead of up to a minute.

{{figure: place-bars}}

Saving on each change and once a minute is {{position_qps}} at peak, on {{position_nodes}} with one spare, as {{fig:place-bars}} shows.

But which save is the latest? Device clocks disagree, so a save can't carry its own time. Arrival order fails too.

In a tunnel, the phone's last save waits on the phone, and goes out after the laptop has taken over. Arriving last, it would set Maya back to the station.

So the row also holds a session number. Pressing play on a device takes the next one, in one write to the row. The device numbers its saves within that session, and each save carries both numbers.

The store takes a save only if its pair is higher than the row's: a newer session, or the same one with a later save. It checks and writes in one step. That refuses the old phone's late save, and a retried save that lands after a newer one.

{{figure: place-saves}}

In {{fig:place-saves}}, the laptop presses play and takes a new session. The phone's late save carries the old one, so it's refused, and Maya's place stays where the laptop put it.

The cost: if the phone dies mid-song, the laptop starts up to a minute back. A place can simply be replaced. A playlist edited on two devices can't.

## Step 11: Edit one playlist on two devices {#playlist-edits}

On the phone, Maya removes Copper from her playlist Train Home. At the same moment, on the laptop, she moves Low Orbit to the top. Say each device saves the whole playlist, and the last save wins.

> Think first: Maya edits Train Home on the phone and the laptop at the same moment. How is neither edit lost?

{{figure: lost-edit@laptop}}

Both devices started from the same list. The phone's save lands first, without Copper. Then the laptop's lands, with Low Orbit on top and Copper still in it. Copper is back, and nobody was told, as {{fig:lost-edit}} shows.

A place is one value, but a playlist holds two edits, and the later save erases the earlier.

A lock would work: a device locks the playlist while it edits. But a phone that loses signal mid-edit holds the lock, and the laptop waits with it.

Instead, send each change, not the whole list: add, remove or move one entry. Each entry has its own id, and a sort key that places it between its neighbours. So an add or a move just names the entry it goes after.

Each change carries an id of its own, and the version of the playlist the device saw. The version is a number the library raises by one with every change.

The library first looks up the edit's id, and answers "done" to one it has already applied. Otherwise it writes the change, the edit's id and the next version in one conditional write, which lands only if the version still matches. This is **optimistic concurrency**: each edit carries the version it saw, and is written only if that version is still current.

If the version has moved on, the library reads the newer playlist, applies the edit there if its entry still exists, and tries again. An edit to a removed entry is dropped, and the device told.

{{figure: two-edits@phone}}

{{fig:two-edits}} works it through. Both devices saw version 7. The laptop's move lands first, and makes version 8.

The phone's removal says 7, so it doesn't match. Copper is still there, so the library removes it and makes version 9: Low Orbit on top, no Copper.

The library store answers only once a second machine holds the write, so one failure loses no answered edit. Then the library sends a change notice with the new version. It goes to every open device of everyone who may read the playlist, over a connection each one holds open.

A device that holds version 7 and hears of 9 fetches the edits it missed. The library keeps a day of edits per playlist, and a device away longer fetches the whole list. Before any write, it also checks the playlist's owner and the friends allowed to read or edit it.

The cost: an edit to an entry that's gone is dropped, and the device says so. An add after a removed entry goes at the end.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a song, from search to sound, on a normal evening.

{{figure: flow-play}}

1. Maya types "lant". Search answers with Lantern Street's id.
2. She taps it. Playback checks the song may play in Portugal, and answers with its manifest.
3. The phone fetches the short first piece, at the low rate, from the nearest edge site. A site that lacks it asks object storage once, and holds the other asks.
4. The player times each piece, and climbs a rate when the link keeps up.
5. The phone asks the library what plays next: Low Orbit, from her queue.
6. Once Lantern Street's last piece is in, it gets Low Orbit's manifest and fetches on, up to {{prefetch_s}} ahead.

The second is a play, from the phone to the payment.

{{figure: flow-count}}

1. Lantern Street ends. The phone sends a play event with the play's id, the track and the seconds heard, and keeps it until answered.
2. The collector appends the event to the log, and answers once the log holds it on several machines.
3. The counter for that play id's partition checks the id is new, and that the play reached {{count_s}}.
4. It writes the id, its partition's new total and its position in the log in one transaction.
5. The archiver writes the event to the day's files.
6. That night the recount counts the day's files again, and its totals are what rights holders are paid.

The third is a playlist edit, then a resume.

{{figure: flow-home}}

1. On the laptop, Maya adds Tidewater to Train Home, with the version she saw.
2. The library writes the entry and the next version in one conditional write.
3. It sends a change notice to her phone, which shows the new song within seconds.
4. She pauses on the laptop, and it saves her place with its session and save numbers.
5. Later her phone opens, and reads the place, to the second.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the audio's size, the slow link, and counting plays once. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many listen, slow links, blocked countries, how exact counts must be |
| 5 | Steps 1 and 2: search, and playback with the country check |
| 12 | Steps 3 to 6: the edge, three rates, the next song, a big release |
| 13 | Steps 7 to 9: play events, ids, and the nightly recount |
| 10 | Steps 10 and 11: the place, and playlist edits |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something. Here, that's the audio at peak against one server, a piece against Maya's link, a release against one storage node, and the place writes.

Expect a push on one of these. Each is answered under Go deeper.

- Why pieces of this length, and not shorter or longer?
- What if an edge site goes down?
- How is the autoplay list built?
- Two devices move the same song at once. What does each show?
- How would you catch fake plays?

What each level should show:

{{levels}}

## Recap {#recap}

Each moment of Maya's evening broke something simpler, and each fix is on the final map.

1. A word index, kept sorted, finds songs as she types.
2. Playback checks the country, and hands out signed links to edge sites near her.
3. Three rates, short opening pieces and a player that picks per piece keep a slow link playing.
4. The next song's pieces come into the same buffer before the last one ends.
5. On a big release, each edge site asks object storage once per piece.
6. Plays are events from the phone, on a log, counted once by id, and recounted each night for payment.
7. The place is one row with a session number, and playlist edits carry the version they saw.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Choosing the piece length {#piece-length}

Shorter pieces start faster, and longer ones mean fewer requests. {{fig:piece-length}} puts three lengths side by side.

{{figure: piece-length}}

At peak, pieces of {{chunk_s}} make {{chunk_rps}} to the edge sites. Short pieces would make {{short_chunk_rps}}, each with its own headers and lookups.

Long pieces make fewer, {{long_chunk_rps}}. But Maya's first long piece, at the low rate, would take {{long_start_s}} to arrive.

So only the opening pieces are short. They add a few requests per song, and the rest stay at {{chunk_s}}, which still lets the player change rate often enough for a train.

### A cache between the edge sites and the store {#middle-cache}

With {{edge_sites}} each missing on its own, object storage sees each piece's first ask once per site.

Put a shared layer of cache servers in the middle, an **origin shield**: every edge site's misses go to it first. Each piece is routed by its path to one server in the layer, so that server reads it once. The layer answers about half the misses, so object storage sends {{origin_egress}} instead of {{edge_miss_bytes}}.

{{figure: layers}}

On a release, each site sends one ask, and the shield's server holds them all behind one read. Object storage then sees one ask per piece, not one per site. The cost is one more hop on every miss, and the layer needs its own spare.

### An edge site fails {#edge-down}

The Lisbon edge site goes dark at the peak. The CDN stops sending listeners there, and their phones fetch from other nearby sites, such as Madrid.

{{figure: edge-down}}

The others run at half load, so Lisbon's listeners fit once they're spread over several sites; all of them on Madrid alone could fill it. A phone's fetch fails once and it tries the new site, while its buffer covers the gap.

Popular files are mostly there already. Files only Lisbon had miss at first, each costing object storage one fetch per site.

### What plays next {#what-plays-next}

The autoplay list comes from a nightly job. It reads the day's play files, and for each track, counts which tracks people played right after it. For Maya, it takes the tracks most often played after her recent plays, drops ones she skipped, and saves the list in the library.

A list built last night is good enough: nobody needs it to change by the minute. Ranking it well, by taste or mood, is a question of its own.

### Two moves of one entry, and a lost reply {#same-entry}

The phone moves Copper to the top while the laptop moves it to the bottom. The library applies them in the order they reach the store. If the laptop's lands second, Copper ends at the bottom, and the change notices tell both devices.

The phone shows Copper at the top for a moment, then the bottom. Nothing is lost: a move only says where one song goes, and the later move decides.

Now the phone's reply is lost, and it sends its move again. The library finds the edit's id among the ones it kept, and answers "done" without applying it twice.

### Fake plays {#fake-plays}

Some accounts play songs only to raise their counts. The collector takes events only from a logged-in app, so each carries a real account. The recount drops a play of a track playback never handed that account.

Before anything is paid, a separate pass reads the raw files. It looks for accounts and devices with too many plays, plays at exactly {{count_s}} in a row, or many accounts on one device. Flagged plays are held back until checked, off the play path.

### Offline downloads and other regions {#more-places}

Downloads reuse the same pieces, with a right to play them that runs out, so a blocked track or a lapsed plan stops playing. Offline plays are kept on the phone with their ids, and sent as events once it's back online.

Several regions each run their own edge sites, collectors and log. Their daily files meet for one recount, for the whole world.

### What breaks first {#breaks-first}

Watch these, in about this order.

- Object storage, on a cold edge site or a big release. Watch the edge's miss rate and the store's time to answer.
- A hot catalog row on a release. Watch playback's hits on its in-memory rows.
- The place writes, as listeners grow. Watch the library store's write time.
- The counter falling behind, while events wait in the log and the app's counts lag. Watch how far behind its position is.
- A shared playlist many edit at once. Watch how often conditional writes retry.
