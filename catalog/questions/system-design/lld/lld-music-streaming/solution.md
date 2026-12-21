## The question {#question}

Nora uses a music streaming app. Its catalog offers four songs: tide and dusk by Mara on the album Harbor, glow by Jun on North, and echo by Mara on North. Each song is named by an id in lower case.

{{figure: nora}}

{{fig:nora}} lists them in the order they are added. Nora queues songs and plays them in order. She makes playlists, drags songs around the queue, shuffles it and sets it to repeat. Every song that starts must go in her history once.

Design the classes behind it. Your code is checked by a fixed set of tests. They call one class, MusicPlayer, one call at a time, and compare each answer.

One problem to keep in mind. Repeat one is on and tide is playing. tide ends on its own, then Nora presses next, then glow ends on its own. What starts each time, and what does the history gain? Step 10 answers it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is a song, and what if the same id comes twice? | An id, an artist and an album, all non-empty text, and capitals matter. A repeated id or an empty field is refused. |
| What does the queue hold, and what does next do? | Catalog songs, each as often as you like. Next starts the next one and returns its id, or at the end the empty string, changing nothing. Played songs stay in the queue. |
| When does a play go in the history? | When a song starts, once. Reading never records, and a song that starts twice is there twice. |
| How are songs found and grouped? | By album or by artist, in the order added. Playlists are named lists with no repeats, and queueing one copies it to the end of the queue. |
| What happens when a song leaves the catalog? | It leaves every playlist. The queue and the history keep it, and a queued copy still plays. The id may be added again. |
| How can the listener change what's coming? | Move, remove or shuffle the upcoming songs, the shuffle with a seed and a formula you are given. None of these touches the song playing. |
| What repeat modes are there? | off, one or all, in lower case, starting at off. We'll come to what each does. |
| How big is it, and is anything random, timed, saved or shared? | A few thousand songs and one listener. Nothing throws: a refused call returns false, the empty string, 0 or an empty list, and changes nothing. No clock, no chance, nothing saved. |

These are the calls the tests make, written the Python way; Java spells them addSong and so on. A call is written with its arguments in order, as add_song(tide, Mara, Harbor). Each is built in the step that needs it.

| Call | Takes, in this order | Returns; when refused |
|---|---|---|
| add_song | an id, an artist, an album | true; false |
| enqueue, remove_song | a song | true; false |
| play_next, song_finished, current | nothing | a song; the empty string |
| upcoming, history | nothing | a list of songs |
| album_songs, artist_songs | an album, or an artist | a list of songs |
| create_playlist | a playlist's name | true; false |
| add_to_playlist | a playlist's name, a song | true; false |
| playlist, enqueue_playlist | a playlist's name | its songs, or how many it queued |
| move_upcoming, remove_upcoming | from_pos and to_pos, or pos | true; false |
| shuffle_upcoming, set_repeat | a seed, or off, one or all | true; false |

"Nora presses next" means play_next, and "the song ends on its own" means song_finished.

The reference is our working solution, in Python and Java, which we ran to get every value. A side run is an extra run of it, with one method changed, and we say what changed.

The reference has no lock, no clock, no disk and no chance. So every claim below holds one call at a time, and a restart loses everything.

Done well, a refused call never throws and changes nothing, and the same calls give the same answers in both languages. And a new repeat mode should not mean rewriting what already works.

Not now: audio, song lengths, search, likes and accounts. A song ends when the caller says so. A sleep timer, a shuffle that spreads artists, skipping removed songs, a second listener and two presses at once come back in Go deeper.

## Step 1: Keep each song in a catalog under its id {#catalog}

Nora's app offers four songs. Before anything plays, something must say which songs exist, by which artist and on which album. A second tide, or a song with no artist, must change nothing.

> Know first: A class, such as Song, has its own data, its fields, and its own actions, its methods. A map is a lookup from a key to a value.

> Think first: Four songs come in, then tide again by Jun, then fog with no artist. What does each add_song answer, and what does the catalog hold?

A Song holds three texts: its id, its artist and its album. Once made, it never changes. That's a **value object**: a small object that is only its values, and that nobody edits after it is made.

{{code: Song}}

Catalog keeps a map from each id to its Song, in the order songs were added. Python's dict keeps that order, and so does Java's LinkedHashMap. add checks first. An empty field, or an id the map already holds, answers false and adds nothing. Capitals matter, so tide and Tide would be two songs.

{{code: Catalog.add}}

The tests call MusicPlayer. It hands add_song to Library, which holds the catalog, and later the playlists too.

{{code: Library.addSong}}

Each table of options, like this one, judges one option a row: it works at a cost, or it breaks. Our pick is the one we build.

| Option | Verdict |
|---|---|
| Album and Artist classes, each owning a list of its songs | Works at a cost: each song then lives in three places to keep in step, and an album here is only a name to match |
| A map from id to Song, in the order songs were added | Our pick |

So far: an empty catalog. add_song(tide, Mara, Harbor), add_song(glow, Jun, North), add_song(dusk, Mara, Harbor) and add_song(echo, Mara, North) answer true each. add_song(tide, Jun, North) answers false, and tide is still Mara's, on Harbor. fog, with an empty artist, answers false.

{{figure: song-cards}}

{{fig:song-cards}} runs the six calls. Look at the last two rows: the catalog doesn't change.

This picture is a class diagram: a box per class, a line where one class holds another. It grows with each step.

{{figure: map@catalog}}

The cost: one object for each of a few thousand songs, and nothing yet finds an album's songs without looking at every one. Next, Nora wants to hear tide, then glow, and nothing holds what she has asked for.

## Step 2: Keep the queue as a list and a place in it {#queue}

Nora queues tide and glow and presses next three times: tide, then glow, then nothing. The third press must change nothing. Then she queues dusk, and the next press must start it.

> Think first: Nora queues tide and glow, presses next three times, then queues dusk and presses next. What does each press return, and what is current after the third?

PlayQueue keeps a list of song ids, in the order added, and one whole number, the place. An index is a position in the list, counted from 0. The place is the index of the song playing, -1 before anything plays. current is the id there.

{{code: PlayQueue.current}}

upcoming is a copy of everything after the place. Before the first press, that is the whole queue.

{{code: PlayQueue.upcoming}}

Player is the class inside that does the work; MusicPlayer is the front the tests call. Player holds the queue and the library. enqueue asks the library whether the song is on offer, then adds its id at the end, as often as Nora likes.

{{code: Player.enqueue}}

play_next works out the next index, the place plus one, if that is inside the list. If it isn't, nothing changes. Otherwise the place moves there and the id comes back; step 3 shows how. Played songs stay, so dusk lands after them.

Player answers None, null in Java, when no song starts. MusicPlayer turns that into the empty string, and passes every other call on as it came.

{{code: MusicPlayer.orEmpty}}

That's the **Facade pattern**: one small front that the tests call, which passes each call on and holds no rule.

| Option | Verdict |
|---|---|
| Drop each song from the front as it starts, and keep the current one apart | Works at a cost: in a side run every answer of this step and the next came out the same, but nothing can ever go back to a played song |
| At the end, move the place past the last entry anyway | Breaks: in a side run the third press left current answering the empty string, not glow. Once dusk was queued, current read dusk, which never started, and the next press found nothing |
| A list that keeps every entry, and a place that moves only to a real entry | Our pick |

So far: four songs, nothing queued. current and play_next answer the empty string, and upcoming is empty. enqueue(tide) and enqueue(glow) answer true; enqueue(mist) answers false, since mist isn't in the catalog. upcoming is tide, glow.

play_next answers tide, the place 0, and upcoming is glow. play_next answers glow, the place 1. The third answers the empty string, and current is still glow. enqueue(dusk) answers true, and play_next answers dusk, the place 2.

{{figure: queue-strip}}

{{fig:queue-strip}} shows the list and the place after each call. Look at the last strip: dusk sits after the two played songs.

The diagram adds Player and PlayQueue.

{{figure: map@queue}}

The cost: the list never shrinks, and each upcoming() copies everything after the place. Next, Nora's app must show what she has heard, each start once, and nothing records a start yet.

## Step 3: Record each start once, where the song starts {#history}

After tide, glow and dusk, Nora's history must read tide, glow, dusk. She has looked at current and upcoming again and again, and one press found nothing. None of that may add a line.

> Think first: tide, glow and dusk have started, Nora has read current and upcoming, and one press found nothing. What does history hold, and which method may add to it?

History is a list that only grows. record adds an id at the end, and entries returns a copy.

{{code: History}}

Player starts songs in one private method, play. It works out the next index, stops if there is none, moves the place, records the song and returns it. play_next calls it.

{{code: Player.play}}

{{code: Player.playNext}}

play's first line asks the player's mode for the next index. So far that answers the place plus one, or none; step 9 says what a mode is. The ended flag belongs to step 10, so ignore it now.

Nothing else calls record, and current, upcoming and history only read. So the history holds exactly one line for each start. That's an **invariant**: a fact that holds after every call, whatever the calls were. A song that starts twice is there twice.

| Option | Verdict |
|---|---|
| Record when current is read | Breaks: in a side run the history already read tide, tide, glow, glow, dusk, since each current() Nora called in step 2 added a line |
| Read the history off the queue: the list up to the place | Works at a cost: right while the place only moves forward; the first mode that sends the place back, in step 9, makes it wrong |
| One method moves the place and records | Our pick |

So far: tide, glow and dusk have started. history answers tide, glow, dusk. current answers dusk and upcoming is empty, and history again answers tide, glow, dusk. play_next answers the empty string, and history is still tide, glow, dusk.

{{figure: two-lists}}

{{fig:two-lists}} sets the queue beside the history. Look at the side run's strip: each read added a line.

The diagram adds History. That finishes songs and the play queue.

{{figure: map@history}}

The cost: one line per start, never trimmed, and each history() copies all of it. Next, Nora opens the album Harbor, then everything by Mara, and the catalog finds a song only by its id.

## Step 4: Find an album's songs by looking through the catalog {#albums}

Nora opens the album Harbor, then the artist Mara. She must see tide, dusk, and then tide, dusk, echo: the order the songs came into the catalog, not sorted.

> Think first: In what order does album_songs(Harbor) list its songs, and what does album_songs(harbor) give?

Album and artist are texts on each Song, not classes of their own. Catalog's inAlbum walks the songs in the order they were added and keeps the ids whose album matches exactly, capitals included. byArtist does the same with the artist. A name nobody has gives an empty list.

{{code: Catalog.inAlbum}}

The order comes free from step 1's map, which keeps the order songs came in. A plain HashMap in Java promises no order at all.

| Option | Verdict |
|---|---|
| A plain HashMap in Java | Breaks: in a side run in Java, album_songs(North) gave echo, glow, where glow came first |
| A second map from each album to its ids, kept as songs come and go | Works at a cost: no look through every song, but two more maps that add_song and every removal must keep in step |
| Look through the ordered catalog on each call | Our pick |

So far: album_songs(Harbor) answers tide, dusk, and album_songs(North) glow, echo. artist_songs(Mara) answers tide, dusk, echo, and artist_songs(Jun) glow. album_songs(harbor) is empty, since capitals matter. So is artist_songs(Ivo), an artist nobody has.

{{figure: catalog-scan}}

{{fig:catalog-scan}} walks the catalog for Harbor. Look at the order of what is kept: the order the songs came in.

In the diagram, Catalog now finds songs by album and by artist.

{{figure: map@albums}}

The cost: every lookup looks at every song. That is one pass over a few thousand entries per call, in memory, with no waiting, which is why a second map isn't worth keeping in step. Next, Nora wants a list of her own, road, that she can fill and queue in one go.

## Step 5: Keep playlists as lists of ids, and hand out copies {#playlists}

Nora makes road with echo, glow and tide, and queues it. A second echo, a song not in the catalog, or a playlist that doesn't exist must be refused. Queueing road must leave road as it was.

> Think first: Nora queues road. What does enqueue_playlist return, what does upcoming show, and what does road hold after?

Playlists keeps a map from each name to a list of ids. create refuses an empty name, or one already taken. add refuses a playlist that doesn't exist, or a song already on it.

{{code: Playlists.add}}

Library now holds both parts and makes the one check that needs both: add_to_playlist asks the catalog first.

{{code: Library.addToPlaylist}}

playlist(name) returns a copy, so a caller who changes it changes nothing inside. That's a **defensive copy**: a copy handed out so nobody outside can edit what is stored.

{{code: Playlists.songs}}

enqueue_playlist takes that copy, adds each id to the end of the queue, and returns how many.

{{code: Player.enqueuePlaylist}}

| Option | Verdict |
|---|---|
| Hand out the stored list itself | Breaks: in a side run in Python, a caller appended mist to what playlist(road) returned. road then read echo, glow, tide, mist, though mist is not in the catalog, and enqueue_playlist(road) queued it |
| Let Playlists ask the catalog itself | Works at a cost: the same answers, but the playlists then know the catalog, which Library already holds beside them |
| Library checks the catalog, Playlists keeps the lists, and reads get a copy | Our pick |

So far: dusk plays at the place 2, and nothing is upcoming. create_playlist(road) answers true; again, false; the empty name, false. add_to_playlist(road, echo), then glow, then tide answer true each. echo again on road, mist on road, and tide on gym, which was never made, answer false each.

playlist(road) answers echo, glow, tide, and playlist(gym) is empty. enqueue_playlist(road) answers 3, and upcoming is echo, glow, tide. road is unchanged, and enqueue_playlist(gym) answers 0.

{{figure: road-copy}}

{{fig:road-copy}} shows road as stored, handed out, and queued. Look at the side run's strip: mist got in.

The diagram adds Playlists, under Library.

{{figure: map@playlists}}

The cost: a repeat check looks through the playlist, and every playlist() builds a new list as long as it. Next, glow is withdrawn from the catalog. It is on road, and a copy of it waits in Nora's queue.

## Step 6: Take a removed song off every playlist {#removal}

glow is withdrawn. It is on road and on calm, a second playlist, and both must lose it and keep the rest in order. But Nora queued glow before. That entry must still play, and her history must still say glow.

> Think first: glow is withdrawn while it is on road, on calm and waiting in Nora's queue. What do road, calm and upcoming show after?

Library's remove_song removes the id from the catalog. Only if it was there, it asks Playlists to forget it in every playlist, and each list keeps the order of the rest.

{{code: Library.removeSong}}

{{code: Playlists.forget}}

The queue and the history are not told: they hold ids, and a queued song still plays. An id may be added again. It is then a new Song, last in the catalog, and on no playlist.

So removing one thing also removes what hangs on it, here its line on every playlist. That's a **cascading delete**. Library is the one class that holds both the catalog and the playlists, so one call keeps them in step.

| Option | Verdict |
|---|---|
| Also take it out of the upcoming songs | Breaks: in a side run upcoming became echo, tide, but glow was queued and must still play |
| Leave playlists alone, and drop ids not in the catalog when one is read | Breaks: in a side run, once glow was added again, road read echo, glow, tide; it must stay echo, tide |
| Forget it in every playlist when it is removed | Our pick |

So far: road is echo, glow, tide, and so is upcoming. Nora makes calm with glow and dusk: true each. remove_song(glow) answers true. road is echo, tide, and calm is dusk. upcoming is still echo, glow, tide, and album_songs(North) is echo.

remove_song(glow) again answers false, and so does enqueue(glow). add_song(glow, Jun, North) answers true. album_songs(North) is now echo, glow, but road is still echo, tide.

{{figure: glow-leaves}}

{{fig:glow-leaves}} follows glow out and back. Look at upcoming after the removal: glow is still there.

In the diagram, Library now keeps the two in step. That finishes albums, artists and playlists.

{{figure: map@removal}}

The cost: a removal looks through every playlist, each as long as it is. Next, Nora wants tide next, before echo and glow, and to drop echo. Nothing yet changes what's coming except adding at the end.

## Step 7: Count positions from the song after the one playing {#reorder}

dusk is playing, and echo, glow and tide come next. Nora drags tide to the top, then drops echo. Neither may touch dusk, and the next press must start whatever is first.

> Think first: dusk is playing and upcoming is echo, glow, tide. What does move_upcoming(2, 0) leave in upcoming, and what is current?

Positions count from 0 along upcoming: position 0 is the song right after the place. PlayQueue turns a position into an index of its list by adding the place plus one.

move_upcoming(from_pos, to_pos) first checks that both are inside upcoming, and answers false if not. Then it takes the song out and puts it back so it sits at to_pos, and the others keep their order. Moving a song to where it is answers true.

{{code: PlayQueue.move}}

remove_upcoming(pos) makes the same check and takes the song out. Neither moves the place, so current stays.

{{code: PlayQueue.removeUpcoming}}

| Option | Verdict |
|---|---|
| Count positions along the whole list | Breaks: in a side run, move_upcoming(2, 0) moved dusk, the song playing, to the front, and current became glow |
| Swap the two songs | Breaks: in a side run, upcoming read tide, glow, echo; echo and glow must keep their order, as tide, echo, glow |
| Take it out and put it back, counting from after the place | Our pick |

So far: dusk plays at the place 2, and upcoming is echo, glow, tide. move_upcoming(2, 0) answers true: upcoming is tide, echo, glow, and current is dusk. move_upcoming(1, 1) answers true, and nothing moves. move_upcoming(0, 3) answers false, since only three are upcoming.

remove_upcoming(1) answers true, and upcoming is tide, glow. remove_upcoming(2) answers false. current is still dusk, and history still tide, glow, dusk.

{{figure: positions}}

{{fig:positions}} shows upcoming after the move and the removal. Look at the first cell of each strip: dusk never moves.

In the diagram, PlayQueue now counts positions from the place.

{{figure: map@reorder}}

The cost: each move or removal shifts the part of the list behind it, at most the whole queue. Next, Nora wants the rest mixed up, but the same mix for the same seed, so a test can check it.

## Step 8: Shuffle what's left with a seed and a fixed formula {#shuffle}

shuffle_upcoming(seed) must put the upcoming songs in one order that the seed decides. It must be the same on every run and in both languages. dusk keeps playing, and the played songs stay where they are.

> Think first: upcoming is tide, glow, echo, dusk and the seed is 1. Which swaps happen, and what is upcoming after?

The seed is a whole number the caller picks, where the shuffle's arithmetic starts. Shuffler gets a list of ids and a seed and returns a new list; it touches nothing else.

{{code: Shuffler.shuffle}}

It walks from the last position down to 1, and swaps each with a position at or before it. That's a **Fisher-Yates shuffle**. The requirement gives the formula for which position. The state becomes state times 1103515245, plus 12345, mod 2147483648, and j is the state mod one more than i.

Player refuses a seed below 0, takes upcoming from the queue, and puts the shuffled list back after the place.

{{code: Player.shuffleUpcoming}}

{{code: PlayQueue.replaceUpcoming}}

| Option | Verdict |
|---|---|
| The language's own shuffle, seeded | Breaks: in a side run, seed 1 gave dusk, tide, echo, glow in Python and dusk, tide, glow, echo in Java; the formula gives glow, dusk, tide, echo |
| Shuffle the whole list | Breaks: in a side run, current became echo while dusk was playing |
| Shuffle only upcoming, with the given formula | Our pick |

So far: upcoming is tide, glow. Nora queues echo and dusk, true each, so upcoming is tide, glow, echo, dusk. She calls shuffle_upcoming(1).

At i 3 the state is 1103527590 and j is 2: tide, glow, dusk, echo. At i 2 the state is 377401575 and j is 0: dusk, glow, tide, echo. At i 1 the state is 662824084 and j is 0: glow, dusk, tide, echo.

So shuffle_upcoming(1) answers true, and upcoming is glow, dusk, tide, echo. current is still dusk, and the history is unchanged. shuffle_upcoming(-1) answers false, and nothing moves.

{{figure: three-swaps}}

{{fig:three-swaps}} lays out the three swaps. Look at the state column: each row's state comes from the one above.

The diagram adds Shuffler. That finishes reorder and shuffle.

{{figure: map@shuffle}}

The cost: a new list each shuffle, as long as upcoming. And the formula is weak in its last bits. For these four songs, seeds 0, 4 and 12 give one order, and seed 42 gives the order back unchanged. The tests fix the formula, so we keep it. Next, Nora wants the queue to start again from the top when it ends, and play knows one way to move on.

## Step 9: Make the way playback moves on a swappable rule {#modes}

A rule, here, is an object that answers one question: which index starts next. Nora sets repeat all, so when echo, the last entry, is playing, the next press must go back to the first entry, tide. With repeat off it must stop, so play would need an if for each mode.

> Think first: Repeat all is on and echo, the last entry, is playing. What does the next press start, and what does upcoming show after?

Each rule has one method, next(position, size, ended). It answers an index, or -1 for none, and changes nothing. Linear answers the place plus one, or -1 after the last entry.

{{code: Linear.next}}

RepeatAll answers 0 after the last entry, and -1 for an empty queue.

{{code: RepeatAll.next}}

Player keeps a map from the words off, one and all to their rules, and the rule in use. set_repeat swaps it. A word not in the map answers false and keeps the old one.

{{code: Player.setRepeat}}

play's first line, from step 3, asks the rule in use. That's the **strategy pattern**: one rule behind one method, swapped without touching its caller. The third argument, ended, is step 10's; these two rules never read it.

In Java the rules share PlaybackMode. Python needs no such class: any object with next will do, and Player's constructor fills the map. RepeatOne is step 10's.

```java
// An interface: a list of methods a class promises to have.
interface PlaybackMode {
    /** The queue index to start next, or -1 if nothing should start. */
    int next(int position, int size, boolean ended);
}
```

```python
off = Linear()
self.modes = {"off": off, "one": RepeatOne(off), "all": RepeatAll()}
self.mode = off
```

| Option | Verdict |
|---|---|
| An if on the mode's name inside play | Works at a cost: the same answers, but each new mode edits play, the method that records |
| Give PlayQueue the repeat rules | Works at a cost: the list and its place would also own how to move on, beside the moves and the shuffle |
| A rule object that Player asks | Our pick |

So far: the mode is off, dusk plays at the place 2, and upcoming is glow, dusk, tide, echo. set_repeat(All) answers false, and set_repeat(all) true. Four presses answer glow, dusk, tide and echo, leaving the place at 6, the last.

The next play_next answers tide, the place 0. upcoming is glow, dusk, glow, dusk, tide, echo, the played songs too. The history is tide, glow, dusk, glow, dusk, tide, echo, tide.

{{figure: wrap}}

{{fig:wrap}} shows the press at the end under each rule. Look at the last strip: the place is back on the first entry.

The diagram adds PlaybackMode, Linear and RepeatAll.

{{figure: map@modes}}

The cost: a new mode is a class and a line in Player's map, as long as the place, the size and whether the song ended are all it needs. A sleep timer or a skip of removed songs needs more; Go deeper says what. Next, Nora sets repeat one.

## Step 10: Tell a song that ended from a press of next {#finished}

Repeat one is on and tide is playing. When tide ends on its own it must start again. When Nora presses next, glow must start, not tide. Both calls go through play and ask the same rule.

> Think first: Repeat one is on and tide is playing. tide ends on its own, Nora presses next, then glow ends on its own. What starts each time?

play_next calls play with ended false. song_finished calls it with ended true, and play hands ended to the rule.

{{code: Player.songFinished}}

RepeatOne answers the same place when the song ended and something has started. Otherwise it asks the rule it holds, Linear, and answers what that says.

{{code: RepeatOne}}

So RepeatOne adds one behaviour to another rule, through the same method. That's the **decorator pattern**: an object that wraps another of the same kind and adds one thing. Before anything has started, song_finished acts like play_next. play_next never repeats, and in off and all, ended changes nothing.

| Option | Verdict |
|---|---|
| A second method on every rule, for a song that ended | Works at a cost: every rule writes it, and Linear's and RepeatAll's would be copies of their next |
| RepeatOne copies Linear's code | Works at a cost: two copies of the place plus one, which must change together |
| RepeatOne holds Linear and hands it every other call | Our pick |

So far: tide plays at the place 0. set_repeat(one) answers true. song_finished answers tide again, the place still 0. play_next answers glow, the place 1. song_finished answers glow again. The history ends tide, tide, glow, glow: eleven starts in all.

{{figure: ended-or-next}}

{{fig:ended-or-next}} sends the two calls to RepeatOne. Look at where they part: only a song that ended stops at RepeatOne.

The diagram adds RepeatOne, holding Linear. That finishes the repeat modes, and the design.

{{figure: map@finished}}

The cost: in mode one, next on the last entry answers the empty string, as the repeat-all requirement says. A side run that built RepeatOne on RepeatAll wrapped round to the first entry there instead.

## The final design {#final}

{{figure: map}}

This is the class diagram, whole. MusicPlayer passes every call on and turns no song into the empty string. Library holds the catalog and the playlists, and keeps them in step on a removal.

Player holds the queue, the history, the shuffler and the rule in use, and starts every song in play. PlayQueue trusts play to hand moveTo a real index; nothing else calls it.

{{figure: dusk-starts}}

{{fig:dusk-starts}} follows an ordinary press from step 2: glow playing, dusk just queued, repeat off. Look at message 3: Linear decides, and play does the rest.

{{figure: tide-again}}

{{fig:tide-again}} follows tide ending on its own with repeat one, as in step 10. Look at message 3: RepeatOne answers without asking Linear.

## In the interview {#interview}

One way to use 53 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: songs, the queue, what is refused |
| 10 | Steps 1 and 2: the catalog and the queue |
| 5 | Step 3: the history |
| 10 | Steps 4 to 6: albums, playlists, a removed song |
| 9 | Steps 7 and 8: reorder and shuffle |
| 9 | Steps 9 and 10: the repeat modes |
| 5 | A change from Go deeper, or two presses at once |

Write play, PlayQueue.move and RepeatOne in full. If time runs short, speak the playlists, but keep the place, the one method that records, and the rule.

What each level should show:

{{levels}}

## Recap {#recap}

Each thing Nora did moved a rule into its home.

1. Four songs: a map from id to a Song that never changes.
2. tide, glow, then nothing: a list that keeps played songs, and a place.
3. What she heard: one method moves the place and records.
4. Harbor and Mara: a look through the catalog in the order added.
5. road: lists of ids, handed out as copies.
6. glow withdrawn: every playlist forgets it, and the queue keeps it.
7. tide to the top: positions count from after the place.
8. A shuffle: only upcoming, with the given formula.
9. Repeat all: the next index comes from a swappable rule.
10. Repeat one: a rule told whether the song ended, holding Linear.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for.

### Stop after a number of songs {#sleep-timer}

"Playback should stop after a number of songs the listener picks. Where does that go?"

It is not a rule as the reference swaps them. A side run set a wrapper rule that allowed two more starts. Then set_repeat(all) threw it away, and songs played on.

{{figure: twist-sleep}}

So Player keeps a count of starts left, checks it at the top of play, and lowers it when play records. MusicPlayer gains a call to set the count. In a side run with a count of 2, glow started, set_repeat(all) answered true, dusk started, and the next press answered the empty string. The queue, the history and the rules stay.

### A shuffle that keeps an artist's songs apart {#spread-shuffle}

"Shuffle should avoid two songs by one artist side by side when it can. How would you add it?"

Today Shuffler sees ids only, and Player builds it itself, so nothing can choose another. A second kind needs a shared shuffle method, an interface in Java, and a way to pick one. It also needs the artists, looked up in the catalog through Library.

{{figure: twist-spread}}

It can't always succeed. Mara made three of Nora's four songs, so two of hers must touch in any order. The queue and the place stay.

### Two listeners, one catalog {#two-listeners}

"Two listeners share the catalog, each with their own queue, history and mode. What changes?"

The catalog is shared; the queue, the history and the mode belong to a listener. Player already takes the Library it uses, so one Player per listener works. MusicPlayer changes: it builds its own Library, and no call names a listener. So either each call gains a listener, or each listener gets a MusicPlayer handed one shared Library. Whose playlists are whose is a choice to say aloud.

### Skip a removed song when its turn comes {#gone-songs}

"A song removed from the catalog should be skipped when its turn comes. How would you do that?"

The rule never sees the catalog, so the check goes in Player.play. While the chosen entry is not in the catalog, play asks the rule again from that entry, with ended false, at most once per entry in the queue.

{{figure: twist-gone}}

A side run from the start of step 7 removed echo, and the press started glow; only glow was recorded. Without the bound, a queue of removed songs on repeat all never returns: a side run was still looping after 1,001 tries.

### Two presses of next at once {#two-taps}

"Nora taps next twice at the same moment, from two threads. What can go wrong?"

A thread is a line of work that runs at the same time as others. The reference has no lock, a guard that lets one caller in at a time, since the tests make one call at a time. Without one, both presses can ask the rule before either moves the place.

{{figure: race}}

A side run from the start of step 9 ran the halves of play in that order, with dusk playing and repeat off. Both presses got index 3, so glow was recorded twice, where the second press should have started dusk.

The fix is one lock in MusicPlayer that every call takes, reads too. A plain lock is enough, since no MusicPlayer method calls another. It also covers remove_song racing add_to_playlist: in a side run the add checked the catalog, the removal ran, and gym was left holding glow.

### In a machine coding round {#coding-round}

In this round you write working code that runs. In Java, write a file for each class. Python groups them by job: models.py, library.py, playqueue.py, modes.py, shuffler.py, player.py and solution.py.

{{timeplan}}

Get the queue, the place and the one method that records right first, then the library and the reorders. The modes come last, and take minutes if play already asks a rule. Keep time for a demo of Nora's run. The reviewer asks where a start is recorded, what position 0 means, and what a fourth mode touches.

### In an implementation round {#stage-by-stage}

The work comes in four parts, each tested before the next: steps 1 to 3, 4 to 6, 7 and 8, then 9 and 10.

The tests that catch people: a press at the end, a read that records, a song queued after the end, and a re-added song. Then a removed song still queued, positions along the whole list, a shuffle of one song, and repeat one before anything plays. No test presses next on the last entry in mode one, so trace that case yourself.
