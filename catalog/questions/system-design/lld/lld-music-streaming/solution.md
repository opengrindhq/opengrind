## The question {#question}

Nora uses a music streaming app. Its catalog offers four songs: tide and dusk by Mara on the album Harbor, glow by Jun on North, and echo by Mara on North. Each song is named by an id in lower case.

{{figure: nora}}

{{fig:nora}} lists them in the order they are added. Nora queues songs and plays them in order. She makes playlists, drags songs around the queue, shuffles it and sets it to repeat. Every song that starts must go in her history once.

Design the classes behind it. Fixed tests call one class, MusicPlayer, one call at a time, and compare each answer.

One problem to keep in mind. Repeat one is on and tide is playing. tide ends on its own, then Nora presses next, then glow ends on its own.

What starts each time, and what does the history gain? Step 10 answers it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is a song, and what if the same id comes twice? | An id, an artist and an album, all non-empty text, and capitals matter. A repeated id or an empty field is refused. |
| What does the queue hold? | Catalog songs, each as often as you like. Played songs stay in the queue. |
| What does next do? | It starts the next song and returns its id. At the end it returns the empty string and changes nothing. |
| When does a play go in the history? | When a song starts, once. Reading never records, and a song that starts twice is there twice. |
| How are songs found and grouped? | By album or by artist, in the order added. Playlists are named lists with no repeats, and queueing one copies it to the end of the queue. |
| What happens when a song leaves the catalog? | It leaves every playlist. The queue and the history keep it, and a queued copy still plays. The id may be added again. |
| How can the listener change what's coming? | Move, remove or shuffle the upcoming songs, the shuffle with a seed and a formula you are given. A seed below 0 is refused. None of these touches the song playing. |
| What repeat modes are there? | off, one or all, in lower case, starting at off. one: the song that ends starts again. all: after the last entry the queue starts over. off: stop at the end. |
| What if a call can't be done? | Nothing throws. It returns false, the empty string, 0 or an empty list, and changes nothing. |
| How big is it, and is anything random, timed or saved? | A few thousand songs and one listener. No clock, no chance, nothing saved. |

These are the calls the tests make, written the Python way; Java spells them addSong and so on. Arguments come in order, as add_song(tide, Mara, Harbor), and strings are written without quotes. A song in a call means its id.

| Call | Returns; when refused |
|---|---|
| add_song(song, artist, album) | true; false |
| enqueue(song) | true; false |
| remove_song(song) | true; false |
| play_next() | the song that starts; the empty string |
| song_finished() | the song that starts; the empty string |
| current() | the song playing; the empty string |
| upcoming() | the songs after it |
| history() | every song started, oldest first |
| album_songs(album) | its songs |
| artist_songs(artist) | their songs |
| create_playlist(name) | true; false |
| add_to_playlist(name, song) | true; false |
| playlist(name) | its songs |
| enqueue_playlist(name) | how many it queued |
| move_upcoming(from_pos, to_pos), two whole numbers | true; false |
| remove_upcoming(pos), a whole number | true; false |
| shuffle_upcoming(seed), a whole number | true; false |
| set_repeat(word), off, one or all | true; false |

"Nora presses next" means play_next, and "the song ends on its own" means song_finished. Inside, nothing is None (null in Java) or -1; the tests see the empty string or false.

The reference is our working solution, in Python and Java; we ran it for every value. A side run changes one method of it, and says which.

The reference has no lock, a guard that lets one caller in at a time, and no clock, disk or chance. So every claim below holds one call at a time, and a restart loses everything.

Done well, a new repeat mode doesn't mean rewriting what works.

Not now: audio, song lengths, search, likes and accounts; a song ends when the caller says so. Go deeper comes back to a sleep timer, a spread shuffle, skipping removed songs, a second listener and two presses at once.

## Step 1: Keep each song in a catalog under its id {#catalog}

Nora's app offers four songs. Before anything plays, something must say which songs exist, by which artist and on which album. A second tide, or a song with no artist, must change nothing.

> Know first: A class, such as Song, has its own data, its fields, and its own actions, its methods. A map is a lookup from a key to a value.

> Think first: Four songs come in, then tide again by Jun, then fog with no artist. What does each add_song answer, and what does the catalog hold?

A Song holds three texts: its id, its artist and its album. Once made, it never changes. That's a **value object**: a small object that is only its values, and that nobody edits after it is made.

{{code: Song}}

Catalog keeps a map from each id to its Song, in the order songs were added. Python's dict and Java's LinkedHashMap both remember that order; Java's plain HashMap does not.

add checks first. An empty field, or an id the map already holds, answers false and adds nothing. Capitals matter, so tide and Tide would be two songs.

{{code: Catalog.add}}

The tests call MusicPlayer, a thin front. It hands add_song to Library, which will hold the catalog and the playlists side by side, so step 6 can keep them in step.

{{code: Library.addSong}}

Each table of options judges one option a row. Our pick is the one we build.

| Option | Verdict |
|---|---|
| Album and Artist classes, each owning a list of its songs | Works at a cost: each song then lives in three places to keep in step, and an album here is only a name to match |
| A map from id to Song, in the order songs were added | Our pick |

So far: an empty catalog. add_song(tide, Mara, Harbor) and add_song(glow, Jun, North) answer true. So do add_song(dusk, Mara, Harbor) and add_song(echo, Mara, North).

add_song(tide, Jun, North) answers false, and tide is still Mara's, on Harbor. fog, with an empty artist, answers false.

{{figure: song-cards}}

{{fig:song-cards}} runs the six calls. Look at the last two rows: the catalog doesn't change.

This picture is a class diagram: a box per class, a line where one class holds another. It grows with each step.

{{figure: map@catalog}}

Look at the chain from MusicPlayer down to Song.

The cost: one object for each of a few thousand songs, and nothing yet finds an album's songs without looking at every one. Next, Nora wants to hear tide, then glow, and nothing holds what she has asked for.

## Step 2: Keep the queue as a list and a place in it {#queue}

Nora queues tide and glow and presses next three times: tide, then glow, then nothing. The third press must change nothing. Then she queues dusk, and the next press must start it.

> Think first: Nora queues tide and glow, presses next three times, then queues dusk and presses next. What does each press return, and what is current after the third?

PlayQueue keeps a list of song ids, in the order added, and one whole number, the place. An index counts along the list from 0. The place is the index of the song playing: after tide plays, the place is 0. Before anything plays it is -1.

The queue is the whole list, played songs included; upcoming is its tail after the place. current is the id at the place.

{{code: PlayQueue.current}}

upcoming returns a copy of that tail. Before the first press, that is the whole queue.

{{code: PlayQueue.upcoming}}

Player is the class inside that does the work. It holds the queue and the library. enqueue asks the library whether the song is on offer, then adds its id at the end, as often as Nora likes.

{{code: Player.enqueue}}

play_next works out the next index, the place plus one, if that is inside the list. If it isn't, nothing changes. Otherwise the place moves there and the id comes back; step 3 shows how. Played songs stay, so dusk lands after them.

Player answers None when no song starts, and MusicPlayer turns that into the empty string.

{{code: MusicPlayer.orEmpty}}

That's the **Facade pattern**: one small front that the tests call, which passes each call on and holds no rule.

| Option | Verdict |
|---|---|
| Drop each song from the front as it starts, and keep the current one apart | Works at a cost: the same answers in a side run, but played songs are gone for good |
| At the end, move the place past the last entry anyway | Breaks: in a side run the third press left current answering the empty string, not glow. Once dusk was queued, current read dusk before it started, and the next press found nothing |
| A list that keeps every entry, and a place that moves only to a real entry | Our pick |

So far: four songs, nothing queued. current and play_next answer the empty string, and upcoming is empty. enqueue(tide) and enqueue(glow) answer true. enqueue(mist) answers false, since mist isn't in the catalog.

play_next answers tide; the place is 0, and upcoming is glow. play_next answers glow; the place is 1. The third answers the empty string, and current is still glow.

enqueue(dusk) answers true, and play_next answers dusk; the place is 2.

{{figure: queue-strip}}

{{fig:queue-strip}} shows the list and the place after each call. Look at the last strip: dusk sits after the two played songs.

{{figure: map@queue}}

Look at the new boxes: Player, and PlayQueue under it.

The cost: the list never shrinks, and each upcoming() copies everything after the place. Next, Nora's app must show what she has heard, and nothing records a start yet.

## Step 3: Record each start once, where the song starts {#history}

After tide, glow and dusk, Nora's history must read tide, glow, dusk. She has looked at current and upcoming again and again, and one press found nothing. None of that may add a line.

> Think first: tide, glow and dusk have started, Nora has read current and upcoming, and one press found nothing. What does history hold, and which method may add to it?

History is a list that only grows. record adds an id at the end, and entries returns a copy.

{{code: History}}

Player starts songs in one private method, play. It works out the next index, stops if there is none, moves the place, records the song and returns it. play_next calls it.

{{code: Player.play}}

{{code: Player.playNext}}

play's first line asks a small helper, the mode, for the next index. For now it only ever answers the place plus one, or none.

Nothing else calls record, and current, upcoming and history only read. So the history holds exactly one line for each start. That's an **invariant**: a fact that holds after every call, whatever the calls were. A song that starts twice is there twice.

| Option | Verdict |
|---|---|
| Record when current is read, as well as in play | Breaks: in a side run the history already read tide, glow, glow, dusk, since the current() after the third press added a second glow |
| Read the history off the queue: the list up to the place | Works at a cost: the queue could then never drop a played song, and once repeat all (step 9) sends the place back to the start, it is wrong |
| One method moves the place and records | Our pick |

So far: tide, glow and dusk have started, and history answers tide, glow, dusk. current answers dusk, and upcoming is empty. play_next answers the empty string. history still answers tide, glow, dusk.

{{figure: two-lists}}

{{fig:two-lists}} sets the queue beside the history. Look at the strip headed side run: the current() after the third press added a glow.

{{figure: map@history}}

Look at the new box, History, under Player.

The cost: one line per start, never trimmed, and each history() copies all of it. Next, Nora opens the album Harbor, then everything by Mara, and the catalog finds a song only by its id.

## Step 4: Find an album's songs by looking through the catalog {#albums}

Nora opens the album Harbor, then the artist Mara. She must see tide, dusk, and then tide, dusk, echo: the order the songs came into the catalog, not sorted.

> Think first: In what order does album_songs(Harbor) list its songs, and what does album_songs(harbor) give?

Album and artist are texts on each Song, not classes of their own. Catalog's inAlbum walks the songs in the order they were added and keeps the ids whose album matches exactly, capitals included. byArtist does the same with the artist. A name nobody has gives an empty list.

{{code: Catalog.inAlbum}}

The order comes free from step 1's ordered map.

| Option | Verdict |
|---|---|
| A plain HashMap in Java | Breaks: in a side run in Java, album_songs(North) gave echo, glow, where glow came first |
| A second map from each album to its ids, kept as songs come and go | Works at a cost: no look through every song, but two more maps that add_song and every removal must keep in step |
| Look through the ordered catalog on each call | Our pick |

So far: album_songs(Harbor) answers tide, dusk, and album_songs(North) glow, echo. artist_songs(Mara) answers tide, dusk, echo, and artist_songs(Jun) glow. album_songs(harbor) is empty, since capitals matter. So is artist_songs(Ivo), an artist nobody has.

{{figure: catalog-scan}}

{{fig:catalog-scan}} walks the catalog for Harbor. Look at the order of what is kept: the order the songs came in.

{{figure: map@albums}}

Look at Catalog's note: it now finds songs by album and by artist.

The cost: every lookup looks at every song. One pass over a few thousand entries in memory is quick, so a second map isn't worth keeping in step. Next, Nora wants a list of her own, road, that she can fill and queue in one go.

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
| Hand out the stored list itself | Breaks: in a side run in Python, a caller appended mist to what playlist(road) returned. road then held mist, which is not in the catalog, and enqueue_playlist(road) queued it |
| Let Playlists ask the catalog itself | Works at a cost: the same answers, but the playlists then know the catalog, which Library already holds beside them |
| Library checks the catalog, Playlists keeps the lists, and reads get a copy | Our pick |

Still from step 3: dusk plays, and the place is 2. Nothing is upcoming. create_playlist(road) answers true; again, false; the empty name, false.

add_to_playlist(road, echo), then glow, then tide answer true each. echo again on road answers false. So do mist on road, and tide on gym, which was never made.

playlist(road) answers echo, glow, tide, and playlist(gym) is empty. enqueue_playlist(road) answers 3, and upcoming is echo, glow, tide. road is unchanged, and enqueue_playlist(gym) answers 0.

{{figure: road-lists}}

{{fig:road-lists}} shows road as stored, handed out, and queued. Look at the side run's strip: mist got in.

{{figure: map@playlists}}

Look at the new box, Playlists, beside Catalog under Library.

The cost: a repeat check looks through the playlist, and every playlist() builds a new list as long as it. Next, glow is removed from the catalog. It is on road, and a copy of it waits in Nora's queue.

## Step 6: Take a removed song off every playlist {#removal}

glow is removed from the catalog. It is on road and on calm, a second playlist, and both must lose it and keep the rest in order. But Nora queued glow before. That entry must still play, and her history must still say glow.

> Think first: glow is removed while it is on road, on calm and waiting in Nora's queue. What do road, calm and upcoming show after?

Library's remove_song removes the id from the catalog. Only if it was there, it asks Playlists to forget it in every playlist, and each list keeps the order of the rest.

{{code: Library.removeSong}}

{{code: Playlists.forget}}

The queue and the history are not told: they hold ids, and a queued song still plays. An id may be added again. It is then a new Song, last in the catalog, and on no playlist.

So removing one thing also removes what hangs on it, here its line on every playlist. That's a **cascading delete**. Library is the one class that holds both, so one call keeps them in step.

| Option | Verdict |
|---|---|
| Also take it out of the upcoming songs | Breaks: in a side run upcoming became echo, tide, but glow was queued and must still play |
| Leave playlists alone, and drop ids not in the catalog when one is read | Breaks: in a side run, once glow was added again, road read echo, glow, tide; it must stay echo, tide |
| Forget it in every playlist when it is removed | Our pick |

Still from step 5: road is echo, glow, tide, and so is upcoming. Nora makes calm with glow and dusk: true each.

remove_song(glow) answers true. road is echo, tide, and calm is dusk. upcoming is still echo, glow, tide: the queued copy of glow stays. album_songs(North) is echo.

remove_song(glow) again answers false, and so does enqueue(glow). add_song(glow, Jun, North) answers true. album_songs(North) is now echo, glow, but road is still echo, tide.

{{figure: glow-twice}}

{{fig:glow-twice}} follows glow out and back. Look at upcoming after the removal: glow is still there.

{{figure: map@removal}}

Look at Library's note: it now keeps the two in step.

The cost: a removal looks through every playlist. Next, Nora wants tide before echo and glow, and to drop echo. Nothing yet changes what's coming except adding at the end.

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
| Swap the two songs | Breaks: in a side run, upcoming read tide, glow, echo; echo and glow must keep their order |
| Take it out and put it back, counting from after the place | Our pick |

Still from step 6: the whole list is tide, glow, dusk, echo, glow, tide. dusk plays, the place is 2, and upcoming is echo, glow, tide.

move_upcoming(2, 0) answers true. upcoming is tide, echo, glow, and current is dusk.

move_upcoming(1, 1) answers true, and nothing moves. move_upcoming(0, 3) answers false, since only three are upcoming. remove_upcoming(1) answers true, and upcoming is tide, glow. remove_upcoming(2) answers false.

{{figure: positions}}

{{fig:positions}} shows upcoming after the move and the removal. Look at the first cell of each strip: dusk never moves.

{{figure: map@reorder}}

Look at PlayQueue's note: it now counts from the place.

The cost: each move or removal shifts the part of the list behind it, at most the whole queue. Next, Nora wants the rest mixed up, but the same mix for the same seed, so a test can check it.

## Step 8: Shuffle what's left with a seed and a fixed formula {#shuffle}

shuffle_upcoming(seed) must put the upcoming songs in one order that the seed decides. It must be the same on every run and in both languages. dusk keeps playing, and the played songs stay where they are.

> Think first: upcoming is tide, glow, echo, dusk and the seed is 1. dusk, the song playing, is also queued again at the end, as a second copy. Which swaps happen, and what is upcoming after?

The seed is a whole number the caller picks. Shuffler gets a list of ids and a seed and returns a new list; it touches nothing else.

{{code: Shuffler.shuffle}}

It walks i from the last position down to 1, and swaps position i with a position j at or before it. That's a **Fisher-Yates shuffle**. The requirement gives the formula for j.

The state starts as the seed, and mod means the remainder after dividing. In a four-song list, i starts at 3. At each i, `state = (state * 1103515245 + 12345) mod 2147483648`, then `j = state mod (i + 1)`, then positions i and j swap.

A list of one song has no swaps, so it comes back as it was. Player refuses a seed below 0, takes upcoming from the queue, and puts the shuffled list back after the place.

{{code: Player.shuffleUpcoming}}

{{code: PlayQueue.replaceUpcoming}}

| Option | Verdict |
|---|---|
| The language's own shuffle, seeded | Breaks: in a side run, seed 1 gave dusk, tide, echo, glow in Python and dusk, tide, glow, echo in Java |
| Shuffle the whole list | Breaks: in a side run, current became echo while dusk was playing |
| Shuffle only upcoming, with the given formula | Our pick |

Still from step 7: upcoming is tide, glow. Nora queues echo and dusk, true each, so upcoming is tide, glow, echo, dusk. She calls shuffle_upcoming(1).

At i 3 the state is 1103527590 and j is 2: tide, glow, dusk, echo. At i 2 the state is 377401575 and j is 0: dusk, glow, tide, echo. At i 1 the state is 662824084 and j is 0: glow, dusk, tide, echo.

So shuffle_upcoming(1) answers true, and upcoming is glow, dusk, tide, echo. current is still dusk, and the history is unchanged. shuffle_upcoming(-1) answers false, and nothing moves.

{{figure: shuffle-rows}}

{{fig:shuffle-rows}} lays out the three swaps. Look at the state column: each row's state comes from the one above.

{{figure: map@shuffle}}

Look at the new box, Shuffler, under Player.

The cost: a new list each shuffle, as long as upcoming. And the formula is weak: the last bits of its state repeat in a short pattern.

On four songs only 12 of the 24 orders can ever come out, and seeds 0, 4 and 12 give one order. The tests fix the formula, so we keep it.

Next, Nora wants repeat all. Today play can only move forward.

## Step 9: Make the way playback moves on a swappable rule {#modes}

Nora sets repeat all. The queue now holds tide, glow, dusk, glow, dusk, tide, echo, and echo, the last entry, plays at the place 6. The next press must go back to the first entry, tide. With repeat off it must stop, so play would need an if for each mode.

> Think first: Repeat all is on, the queue holds those seven entries, and echo, the last, is playing. What does the next press start, and what does upcoming show after?

A rule, here, is an object that answers one question: which index starts next. Each rule has one method, next. It is given the place (position in the code), the queue's size and a flag, ended, that step 10 uses; ignore it until then. next answers an index, or -1 for none, and changes nothing.

Linear answers the place plus one, or -1 after the last entry.

{{code: Linear.next}}

RepeatAll answers 0 after the last entry, and -1 for an empty queue.

{{code: RepeatAll.next}}

Player keeps a map that looks up each word, off, one or all, and gives its rule. It also keeps the rule in use, which set_repeat swaps. A word not in the map answers false and keeps the old one.

{{code: Player.setRepeat}}

play's first line, from step 3, asks the rule in use. That's the **strategy pattern**: one rule behind one method, swapped without touching its caller.

In Java the rules share PlaybackMode, an interface: a list of methods a class promises to have. Python lets any object with a next method stand in. Player's constructor, the code that builds the object, fills the map. RepeatOne is step 10's.

```java
interface PlaybackMode {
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

Still from step 8: the mode is off, dusk plays at the place 2, and upcoming is glow, dusk, tide, echo. set_repeat(All) answers false, and set_repeat(all) true.

Four presses answer glow, dusk, tide and echo. The place is now 6, the last.

The next play_next answers tide, and the place is 0. upcoming is glow, dusk, glow, dusk, tide, echo, the played songs too. The history is tide, glow, dusk, glow, dusk, tide, echo, tide.

{{figure: end-of-list}}

{{fig:end-of-list}} shows the press at the end under each rule. Look at the last strip: the place is back on the first entry.

{{figure: map@modes}}

Look at the new boxes: PlaybackMode, with Linear and RepeatAll under it.

The cost: a new mode is a class and a line in Player's map, as long as the place, the size and whether the song ended are all it needs. A sleep timer or a skip of removed songs needs more; Go deeper says what. Next, Nora sets repeat one.

## Step 10: Tell a song that ended from a press of next {#finished}

Repeat one is on and tide is playing. When tide ends on its own it must start again. When Nora presses next, glow must start, not tide. Both calls go through play and ask the same rule.

> Think first: Repeat one is on and tide is playing. tide ends on its own, Nora presses next, then glow ends on its own. What starts each time?

play_next calls play with ended false. song_finished calls it with ended true, and play hands ended to the rule.

{{code: Player.songFinished}}

RepeatOne answers the same place when the song ended and the place is not -1, so something has started. Otherwise it asks the rule it holds, Linear, and answers what that says.

{{code: RepeatOne}}

So RepeatOne adds one behaviour to another rule, through the same method. That's the **decorator pattern**: an object that wraps another of the same kind and adds one thing. Before anything has started, song_finished acts like play_next. play_next never repeats, and in off and all, ended changes nothing.

| Option | Verdict |
|---|---|
| A second method on every rule, for a song that ended | Works at a cost: every rule writes it, and Linear's and RepeatAll's would be copies of their next |
| RepeatOne copies Linear's code | Works at a cost: two copies of the place plus one, which must change together |
| RepeatOne holds Linear and hands it every other call | Our pick |

Carry on from step 9's queue, with the history at eight lines. tide plays at the place 0, and set_repeat(one) answers true.

song_finished answers tide again, and the place is still 0. play_next answers glow, and the place is 1. song_finished answers glow again.

The history ends tide, tide, glow, glow. After these three calls it has eleven lines.

{{figure: two-calls}}

{{fig:two-calls}} sends the two calls to RepeatOne. Look at where they part: only a song that ended stops at RepeatOne.

{{figure: map@finished}}

Look at the new box, RepeatOne, holding Linear.

The cost: in mode one, a press of next on the last entry answers the empty string, because RepeatOne hands that call to Linear. A side run that built RepeatOne on RepeatAll instead wrapped to the first entry.

## The final design {#final}

{{figure: map}}

MusicPlayer passes every call on and turns a missing song into the empty string. Library holds the catalog and the playlists, and keeps them in step on a removal.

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
6. glow removed: every playlist forgets it, and the queue keeps it.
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

A rule around the mode that allows two more starts fails: in a side run, set_repeat(all) threw it away, and songs played on.

{{figure: twist-sleep}}

So Player keeps a count of starts left, checks it at the top of play, and lowers it when play records. MusicPlayer gains a call to set it. A side run set 2 from tide playing at the start of the queue: glow started, set_repeat(all) answered true, dusk started, and the next press answered the empty string.

### A shuffle that keeps an artist's songs apart {#spread-shuffle}

"Shuffle should avoid two songs by one artist side by side when it can. How would you add it?"

Today Shuffler sees ids only, and Player builds it itself. A second kind needs a shared shuffle method (an interface in Java), a way to pick one, and the artists, looked up through Library.

{{figure: twist-spread}}

It can't always succeed. Mara made three of Nora's four songs, so if all four are upcoming, two of hers must touch.

### Two listeners, one catalog {#two-listeners}

"Two listeners share the catalog, each with their own queue, history and mode. What changes?"

The catalog is shared, and the playlists too, or not: say which. The queue, the history and the mode belong to a listener. Player already takes the Library it uses, so one Player per listener works.

MusicPlayer changes: it builds its own Library, and no call names a listener. So each call gains a listener, or each listener gets a MusicPlayer handed one shared Library.

### Skip a removed song when its turn comes {#gone-songs}

"A song removed from the catalog should be skipped when its turn comes. How would you do that?"

The rule never sees the catalog, so the check goes in Player.play. While the chosen entry is not in the catalog, play asks the rule again from that entry, with ended false, at most once per entry in the queue.

{{figure: twist-gone}}

From the start of step 7, a side run removed echo; the press started glow and recorded only glow. With every queued song removed and repeat all on, the press answers the empty string, records nothing and moves the place nowhere. Without the bound it never returns: a side run was still looping after 1,001 tries.

### Two presses of next at once {#two-taps}

"Nora taps next twice at the same moment, from two threads. What can go wrong?"

A thread is a line of work that runs beside others. Without a lock, both presses can ask the rule before either moves the place.

{{figure: race}}

A side run from the start of step 9, with dusk playing and repeat off, ran the halves of play in that order. Both presses got index 3, so glow was recorded twice and dusk never started.

The fix is one lock in MusicPlayer that every call takes, reads too. A plain lock is enough, since no MusicPlayer method calls another. It also stops remove_song racing add_to_playlist, which in a side run left gym holding glow.

### In a machine coding round {#coding-round}

In Java, write a file for each class. Python groups them by job into seven files, such as playqueue.py and modes.py.

{{timeplan}}

Get the queue, the place and the one method that records right first, then the library and the reorders. The modes come last, and take minutes if play already asks a rule. The reviewer asks where a start is recorded, what position 0 means, and what a fourth mode touches.

### In an implementation round {#stage-by-stage}

The work comes in four parts, each tested before the next: steps 1 to 3, 4 to 6, 7 and 8, then 9 and 10.

The tests catch a press at the end, a read that records, a song queued after the end and a removed song still queued. They catch positions along the whole list, a shuffle of one song, and repeat one before anything plays.

Some faults pass every test, so trace them yourself. The re-add tests check only the catalog's order: no test reads a playlist after its song is added again. Handing out the stored playlist passes too, and no test presses next on the last entry in mode one.
