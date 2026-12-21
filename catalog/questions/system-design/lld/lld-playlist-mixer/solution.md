## The question {#question}

A music app builds playlists from two lists of songs. One, curated, is picked by people. The other, recommended, is a second list.

A playlist mixes the two, one from each in turn by default. The same song never comes twice. A user can ask for more of one source, and can block what they don't want to hear.

We follow one afternoon. To the mixer a song is its id, its genre and its language: en is English, es Spanish. Each source gets these, in this order; halo comes last, in step 10.

| Source | Songs: id (genre, language) |
|---|---|
| curated | dawn (pop, en), tide (folk, en), ember (rock, es), lumen (pop, en), rain (pop, en) |
| recommended | echo (rock, en), nova (pop, es), drift (pop, en), tide (folk, en), pulse (rock, en), halo (pop, en) |

Mia doesn't like rock. Leo blocks nothing. We design the classes behind PlaylistMixer, the one class a test calls.

One problem to keep in mind. With three curated songs for each recommended one, the playlist starts dawn, echo, tide, ember, lumen, nova. Echo comes second, not fourth. Step 6 says why.

{{figure: two-sources@ask}}

## What we're building {#scope}

This page writes names the Python way: build_for, where Java writes buildFor. Ask before you design: the table lists what a candidate should find out.

| You ask | They say |
|---|---|
| What calls does the mixer take, and in what order do their arguments come? | The eight in the table below. |
| Which sources are there, and what makes an add fail? | Two, curated and recommended, in lower case. An add fails for any other name, an empty id, or an id already in that source. |
| How are the two mixed? | One from each in turn, curated first, each in the order added. A different proportion comes later. |
| What if a source runs out, and can a song come twice? | The other source gives the song. The playlist stops at count, or when both are empty. A song id comes once. |
| Does building change anything? | No. Building only reads, so asking twice gives the same playlist. |
| How big is it, and is anything random, saved or shared? | A few thousand songs a source at most. Nothing random, nothing saved, and one call at a time. |

A string is text, an int a whole number, and '' the empty string. Names are written without quotes.

| Call | Takes | Answers |
|---|---|---|
| PlaylistMixer | nothing | a mixer with two empty sources |
| add_song | source: string, song: string, genre: string, language: string | true, or false if nothing changed |
| build | count: int | a playlist: a list of song ids |
| set_mix (step 5) | curated_parts: int, recommended_parts: int | true or false |
| block_genre (step 8) | user: string, genre: string | true or false |
| build_for (step 8) | user: string, count: int | a playlist for that user |
| block_language (step 9) | user: string, language: string | true or false |
| mute_song (step 10) | user: string, song: string | true or false |

A pick is one song going into the playlist. At each pick one source is due: the one whose turn it is.

The code on this page is the reference: the tested code, in Java and Python. Where a step says side run, we ran a changed copy of the Python reference and compared its answers.

Nothing in the reference is random: no shuffle, no seed, no clock and no disk. Recommended is a plain list, read in the order songs were added.

There is no thread, a second line of work running at once, and no lock, a guard only one call holds at a time. So every claim here holds for one call at a time.

So we build these:

- Two sources in the order added, refusing a bad add.
- Up to count songs, taking turns, curated first, changing neither source.
- The other source filling in, and no id twice.
- Any mix from 1 to 100 parts each, each pick to the source furthest behind.
- One user's blocks and mutes left out, the mix kept among what remains.

We leave out playing music, accounts, ranking, and removing songs. Nothing is saved, so a restart loses every song, block and mute, and the mix is back at 1 and 1. A third source, listening history, a genre spread, a mix for each user and two calls at once come in Go deeper.

## Step 1: Keep each source as a list of songs {#sources}

Dawn and tide go into curated; echo, nova and drift into recommended. An add for a source called trending must answer false and change nothing. So must a song with an empty id, and dawn again in curated.

> Think first: Both sources start empty. add_song puts dawn and tide in curated, then echo, nova and drift in recommended. What do add_song(trending, glow, pop, en), add_song(curated, '', pop, en) and add_song(curated, dawn, rock, en) answer, and why may tide later go in both?

A Song holds three strings: its id, its genre and its language. Neither language lets one be changed once made.

{{code: Song}}

A ListSource keeps its songs in a list, a row of items kept in order. Beside it is a set of the ids it holds. A set answers "is this in?" at once, and keeps no order.

{{code: ListSource.add}}

Studio is the class that owns all state: sources, mix and users. It holds the two sources in a map, a lookup by name. An unknown name finds nothing, so the add is refused.

{{code: Studio.addSong}}

A source checks only its own ids, so tide may sit in both. PlaylistMixer is a **facade**: one small front that passes each call on and decides no rule itself.

So add_song answers true for dawn, tide, echo, nova and drift. It answers false for trending, the empty id, and dawn again, though that dawn says rock: the id alone decides.

{{figure: two-shelves}}

| Option | Verdict |
|---|---|
| One list of every song, each marked with its source | Works at a cost: the same answers, but every read of one source walks past the other's songs |
| One list class, two of them, in a map by name | Our pick |

Refusing an id the other source already has breaks: we were told the same id may be in both. In a side run, adding tide to recommended later answers false, and six of the reference's 39 tests fail. Matching the name without case breaks too: add_song(Curated, ...) must answer false.

{{figure: map@sources}}

The cost: each id is kept twice, once in the list and once in the set. Next, Mia asks for four songs. Nothing reads a source yet, and reading must not change it.

## Step 2: Read each source through a cursor {#cursor}

build(4) must take one from each in turn, curated first, each in the order added: dawn, echo, tide, nova. And building only reads. Asking again must start at dawn again.

> Think first: Curated holds dawn, tide; recommended holds echo, nova, drift. What does build(4) give, and what must a second build(4) give?

ListSource's songs answers its list.

{{code: ListSource.songs}}

PlaylistMixer is only the front; Mixer does the mixing. For each build it makes a Cursor for each source: a reader that keeps its own position in that source's list, for this one build.

{{code: Cursor.Cursor}}

Java types the source as SongSource, an interface with one method, songs(). An interface is a promise of methods a class keeps. Python passes any object with songs().

In its first form, take answers the song at the position and moves on, or nothing at the end. Here is mix's first form.

Curated is the first source, a, and recommended the second, b. taken_a and taken_b, each source's taken, count what it has put in this playlist. Taken (1, 0) means curated has given one and recommended none.

```java
List<String> mix(SongSource first, SongSource second, int count) {
    List<String> playlist = new ArrayList<>();
    Cursor a = new Cursor(first);
    Cursor b = new Cursor(second);
    int takenA = 0;
    int takenB = 0;
    while (playlist.size() < count) {
        boolean preferA = takenA <= takenB;
        Song song = preferA ? a.take() : b.take();
        if (song == null) {
            break;
        }
        playlist.add(song.id);
        if (preferA) {
            takenA++;
        } else {
            takenB++;
        }
    }
    return playlist;
}
```

```python
def mix(self, first, second, count):
    playlist = []
    a, b = Cursor(first), Cursor(second)
    taken_a = taken_b = 0
    while len(playlist) < count:
        prefer_a = taken_a <= taken_b
        song = (a if prefer_a else b).take()
        if song is None:
            break
        playlist.append(song.id)
        if prefer_a:
            taken_a += 1
        else:
            taken_b += 1
    return playlist
```

A cursor is an **iterator**: a reader that walks a collection in order without changing it. The next build makes new cursors, so it starts at the front again. What a cursor buys is a source left as it was; its position only saves rereading, as step 4 shows.

Curated goes when it has given no more than recommended. At taken (0, 0), curated: dawn. At (1, 0), recommended: echo. Then tide and nova, and the sources still hold all five songs.

{{figure: two-cursors}}

| Option | Verdict |
|---|---|
| Take songs off the front of each source's list | Breaks: in a side run build(4) removes four songs, so the next build(10) answers only drift |
| Copy both lists at the start of each build | Works at a cost: the same answers, but every build copies every song first |
| A cursor for each source, made fresh for each build | Our pick |

Storing the position on the source breaks the same way.

{{figure: map@cursor}}

The cost: two small objects a build. A cursor reads the live list, which is safe while one call runs at a time. Next, Mia asks for ten, and curated has only two songs.

## Step 3: Let the other source fill in when one runs out {#run-short}

build(10), with curated dawn, tide and recommended echo, nova, drift. After four songs curated is due and has nothing. The playlist must go on with drift, then stop at five, though ten were asked for.

> Think first: Curated holds dawn, tide; recommended holds echo, nova, drift. After dawn, echo, tide and nova, curated is due. What does build(10) give, where does it stop, and what does build(0) give?

Each pick asks the cursor of the source that is due. If it has nothing, the mixer asks the other source's cursor instead. If that has nothing too, the build stops.

A flag, from_a, says which source gave the song, and that source's taken rises. Step 7 shows the whole loop.

The loop also stops at count songs, so a count of 0 or less gives the empty list. PlaylistMixer's build passes the call to Studio, which hands both sources to the mixer.

Picks 1 to 4 give dawn, echo, tide, nova. At pick 5 curated has nothing, so recommended gives drift. At pick 6 neither has a song: five songs, and the same five again on a second build(10).

{{figure: short-list}}

| Option | Verdict |
|---|---|
| Stop when the source due has nothing | Breaks: in a side run build(10) gives dawn, echo, tide, nova, and drift is never played |
| Start again from the front of the short source | Breaks: dawn would come twice, and a song comes once |
| Ask the other source, and stop only when both are empty | Our pick |

Throwing an error when count is more than the songs breaks: build(10) must give five. Padding the playlist with the last song breaks too: drift would come twice.

{{figure: map@run-short}}

The cost: a source that has run out is still asked first when due, and answers nothing at once. Next, tide goes into recommended too. The next build would reach tide twice.

## Step 4: Pass over a song that is already in {#repeats}

Tide is added to recommended after drift. Then ember, lumen and rain go into curated, and pulse into recommended. In build(10), recommended reaches its tide after curated gave it. Tide must not come twice, and recommended must still give a song for that pick.

> Think first: Curated holds dawn, tide, ember, lumen, rain; recommended holds echo, nova, drift, tide, pulse. The mix is one each in turn. What does recommended give for the pick where it reaches tide, and how many songs does build(10) give?

The mixer keeps used, a set of the ids in this playlist. It starts empty for each build, goes to every take, and gets each id the mixer puts in.

take walks forward from its position and answers the first song whose id is not in used.

```java
Song take(Set<String> used) {
    while (position < songs.size()) {
        Song song = songs.get(position++);
        if (!used.contains(song.id)) {
            return song;
        }
    }
    return null;
}
```

```python
def take(self, used):
    while self.position < len(self.songs):
        song = self.songs[self.position]
        self.position += 1
        if song.id not in used:
            return song
    return None
```

A song passed over stays behind the cursor, which is safe: an id in the playlist stays in it for the rest of the build. And it does not use up the source's pick: the source gives its next song instead.

The picks give dawn, echo, tide, nova, ember, drift, lumen. Pick 8 is recommended's: its cursor passes over tide and gives pulse.

Pick 9 is curated's: rain. Then neither has a song. Nine songs, tide once.

{{figure: second-tide}}

| Option | Verdict |
|---|---|
| A used set for each source | Breaks: in a side run build(10) gives tide twice, once from each source |
| Read from the front on every pick, passing over what is used | Works at a cost: the same answers in every test and the afternoon's calls, but each pick rereads the list |
| One set of ids for the whole playlist, checked as the cursor walks | Our pick |

The reread gives the same answers: a song passed over is never wanted later in the same build. The position is speed, not correctness.

Letting the passed-over tide use up recommended's pick, counted as its song, breaks. In a side run build(10) ends lumen, rain, pulse, where pulse must come before rain, and three tests fail.

{{figure: map@repeats}}

The cost: one set entry for each song in the playlist, made again for each build. Next, users want more curated than recommended. Nothing holds a proportion.

## Step 5: Hold the mix as two whole numbers of parts {#parts}

A user asks for 3 parts curated to 1 recommended: three curated songs for each recommended one. This page writes that mix "3 and 1". set_mix(0, 2) and set_mix(101, 1) must answer false and leave 3 and 1 in place. Until anyone sets it, the mix is 1 and 1.

> Think first: The mix is 1 and 1. set_mix(3, 1) comes, then set_mix(0, 2), then set_mix(101, 1). What does each answer, and what is the mix after the three?

Ratio holds two whole numbers: first, curated's parts, and second, recommended's.

{{code: Ratio.Ratio}}

A Ratio is a **value object**: a small object whose fields are fixed, so it is replaced, never edited. Java makes the fields final. Python's Ratio doesn't stop an edit, and no code makes one.

set_mix checks both parts are from 1 to 100 before anything changes, then puts a new Ratio in place of the old one.

{{code: Studio.setMix}}

Studio starts with Ratio(1, 1) and hands its ratio to the mixer on each build. So set_mix(3, 1) answers true, the two refused calls false, and the mix stays 3 and 1.

{{figure: three-mixes}}

| Option | Verdict |
|---|---|
| A percentage for curated, such as 75 | Breaks: 1 and 2 has no exact percentage. In a side run 33 gives the fourth song to recommended, where 1 and 2 gives it to curated |
| Check only that both parts are at least 1, store them, then check the 100 limit | Breaks: in a side run set_mix(101, 1) answers false but leaves 101 and 1 in place. No test catches it |
| Two whole numbers, checked, then a new Ratio | Our pick |

Allowing 0 parts breaks: we were told parts run from 1, and in a side run set_mix(0, 2) answers true. Reducing 2 and 2 to 1 and 1 works at a cost: the same playlists once the mix is used, but code that changes no answer.

{{figure: two-sources}}

{{figure: map@parts}}

The cost: a new Ratio each time the mix is set. Next, we need to know which source is due at each pick of a 3 and 1 mix. Taking turns no longer says.

## Step 6: Give the pick to the source furthest behind {#due}

With 3 and 1, build(10) must start dawn, echo, tide, ember, lumen, nova. That is curated, recommended, then curated three times, then recommended. Three curated in a row first would put echo fourth.

> Think first: Curated holds dawn, tide, ember, lumen, rain; recommended holds echo, nova, drift, tide, pulse. The mix is 3 and 1. Which source gives each of the first six songs, and why is the fifth curated's?

Curated is due when its taken divided by its parts is no more than recommended's taken divided by recommended's parts. It is no further ahead of its share.

To avoid fractions, multiply across. Curated's taken times recommended's parts is set against recommended's taken times curated's parts. That is **cross-multiplication**: comparing two fractions by multiplying each top by the other's bottom.

{{code: Ratio.firstIsDue}}

A tie goes to curated, which is why curated starts. Java multiplies in long, a larger whole number, so no product overflows. Mixer.mix changes one line:

```java
boolean preferA = ratio.firstIsDue(takenA, takenB);
```

```python
prefer_a = ratio.first_is_due(taken_a, taken_b)
```

Taken (0, 0) is a tie: dawn. At (1, 0), 1 times 1 against 0 times 3: recommended, echo. At (1, 1), 1 against 3: tide, then ember.

At (3, 1), 3 against 3 is a tie: lumen. Then nova, rain, and from recommended drift and, past tide, pulse.

{{figure: share-race}}

| Option | Verdict |
|---|---|
| A fixed pattern: curated three times, then recommended once | Breaks: in a side run build(10) gives dawn, tide, ember, echo, where echo must be second |
| Divide taken by parts in floating point | Works at a cost: the same answers here, but whole numbers need no argument about rounding |
| Cross-multiply, and give a tie to curated | Our pick |

Giving a tie to recommended breaks: we were told a tie goes to curated, and in a side run the 3 and 1 build starts echo, dawn. Multiplying each source's taken by its own parts breaks too: 3 and 1 gives the 1 and 3 playlist, dawn, echo, nova, drift.

{{figure: map@due}}

The cost: two products and a comparison on every pick. Next, we must say which songs count as taken: a song passed over, or the song the other source gives.

## Step 7: Count only the songs that go in {#counts}

Count a passed-over copy for its source and the order goes wrong. No call of the afternoon shows it, so take a new mixer. Curated holds opal, reed, bay; recommended holds opal, sky, fern, moss; the mix is 1 and 1. build(7) must give opal, sky, reed, fern, bay, moss.

> Think first: A new mixer. Curated holds opal, reed, bay; recommended holds opal, sky, fern, moss. The mix is 1 and 1. What does build(7) give, and what is each source's taken after sky?

taken rises only when a song is put in the playlist, and for the source that gave it. A song passed over counts for nobody, though the pick goes on to the next song.

Here is Mixer.mix whole. Its rule is the filter of step 8, passed to every take; for build it lets every song through.

{{code: Mixer.mix}}

Opal comes first, from curated: taken (1, 0). Recommended is due, passes over its opal, and gives sky: (1, 1). Then reed, fern, bay and moss, one each in turn. Then neither has a song: six.

{{figure: who-counts}}

When the source due has nothing, the other gives the song, and it counts for the other. That rule changes no playlist today. A song passed over can never be wanted later in the same build, so a source that runs dry stays dry. It is a rule for later, for go deeper's genre spread.

| Option | Verdict |
|---|---|
| Count the passed-over opal for recommended, and still give sky | Breaks: in a side run build(7) gives opal, sky, reed, bay, fern, moss. No test catches it |
| Count the other source's song for the source that was due | Works at a cost: the same answers in every test and the afternoon's calls, but the counts no longer say who gave what |
| Count each song for the source that gave it, when it goes in | Our pick |

The side run counts opal, so after sky taken is (1, 2), and curated gives reed and then bay before fern.

Resetting the counts when a source runs dry works at a cost: the same answers, since a dry source stays dry. But the counts stop saying what is in the playlist. Keeping the counts across builds breaks: building changes nothing, so a second build(10) must equal the first.

{{figure: map@counts}}

The cost: the counts live for one build, and are made again for the next. Next, Mia doesn't want rock. Every build so far gives her echo, ember and pulse.

## Step 8: Ask a filter about each song {#filter}

Mia blocks rock. Blocking it again, a block for an empty user and one of an empty genre must answer false. build_for(mia, 10) must leave out echo, ember and pulse. A blocked song doesn't count for its source, so the mix holds among the rest.

> Think first: The mix is back at 1 and 1, with the same ten songs as step 6. Mia blocks rock. What does build_for(mia, 10) give, and what does recommended give for the pick where its cursor meets echo?

A filter answers one question: allows(song). In Java, Filter is an interface. In Python a filter is any object with allows, as AllowAll and Blocklist are.

```java
interface Filter {
    boolean allows(Song song);
}
```

```python
class AllowAll:
    def allows(self, song):
        return True
```

AllowAll refuses nothing. A Blocklist is a filter made of a set of values and the one thing it reads from a song, its trait. Mia's reads the genre.

{{code: Blocklist.add}}

{{code: Blocklist.allows}}

A Profile is one user's saved blocks: what that person asked not to hear. Studio keeps one, by name, for each user who blocks something. For now its genre list is its filter. The trait is a lambda: a small function written in place, here from a song to its genre.

```java
class Profile {
    final Blocklist genres = new Blocklist(song -> song.genre);
    final Filter filter = genres;
}
```

```python
class Profile:
    def __init__(self):
        self.genres = Blocklist(lambda song: song.genre)
        self.filter = self.genres
```

{{code: Studio.blockGenre}}

{{code: Studio.profileOf}}

profile_of makes a profile the first time a name blocks anything. So a refused block for a new name, such as block_genre(zoe, ''), leaves an empty profile behind, which changes no answer.

Cursor.take now asks the filter about each song. It passes over a refused song as it passes over a used one: without counting.

{{code: Cursor.take}}

build_for gives an empty user the empty list, and a name with no profile AllowAll. Studio.mix hands the rule, the ratio and both sources to the mixer; Python names it _mix.

{{code: Studio.playlistFor}}

{{code: Studio.mix}}

{{code: PlaylistMixer.buildFor}}

That is the **strategy pattern**: the rule is an object handed in, so the cursor never knows which rule it asks.

build_for(mia, 10) starts with dawn. Recommended passes over echo and gives nova. Then tide and drift.

Curated passes over ember and gives lumen. Recommended passes over tide, already used, and pulse, a rock song, so curated gives rain.

{{figure: mia-rock}}

| Option | Verdict |
|---|---|
| Take the blocked songs out of the sources | Breaks: build and every other user lose echo, ember and pulse, and build(10) must still have them |
| An if for genre inside the cursor | Works at a cost: the same answers, but each new kind of block edits the cursor |
| A filter object the cursor asks about each song | Our pick |

Counting a blocked song for its source breaks: in a side run build_for(mia, 10) gives dawn, nova, tide, lumen, drift, rain. Matching the genre without case breaks: values match exactly, capitals included. Blocking the id breaks: a block hides only the copy whose genre matches, not every copy of that id.

{{figure: map@filter}}

The cost: a set lookup for each song read. Next, Mia blocks Spanish too, and the cursor can still ask only one filter.

## Step 9: Chain one user's filters, and let everyone else through {#chain}

Mia blocks Spanish as well, so nova goes too. Her playlist must satisfy both blocklists, while the cursor still asks one filter. build must ignore her blocks. Leo has blocked nothing and must get the same as build, and an empty name gets nothing.

> Think first: The mix is 1 and 1, and Mia blocks rock. Now block_language(mia, es) comes. What do build_for(mia, 10), build(10), build_for(leo, 10) and build_for('', 10) give?

FilterChain is a filter made of filters. It allows a song only if every filter in it does.

{{code: FilterChain.allows}}

That is the **composite pattern**: a group that answers the same question as each of its parts. A Profile now holds a genre list, a language list and one chain of both, so the cursor still asks one filter.

```java
class Profile {
    final Blocklist genres = new Blocklist(song -> song.genre);
    final Blocklist languages = new Blocklist(song -> song.language);
    final Filter filter = new FilterChain(List.of(genres, languages));
}
```

```python
class Profile:
    def __init__(self):
        self.genres = Blocklist(lambda song: song.genre)
        self.languages = Blocklist(lambda song: song.language)
        self.filter = FilterChain([self.genres, self.languages])
```

{{code: Studio.blockLanguage}}

The chain holds the lists themselves, not copies, so blocks are read when the playlist is built. build hands the mixer AllowAll.

{{code: Studio.playlist}}

block_language(mia, es) answers true. build_for(mia, 10) gives dawn. Recommended passes over echo and nova and gives drift. Then tide.

Recommended passes over tide and pulse, so curated passes over ember and gives lumen. Then rain.

build(10) and build_for(leo, 10) give the nine songs of step 4, and build_for('', 10) the empty list.

{{figure: two-lists}}

| Option | Verdict |
|---|---|
| Hand the cursor a list of filters and loop over it | Works at a cost: the same answers, but the cursor now knows filters come in lists |
| Copy the blocks into the filter at the first build | Breaks: in a side run the Spanish block after Mia's first build is ignored, and nova comes back. No test catches it |
| One chain per profile, and AllowAll for everyone else | Our pick |

Making a profile for Leo when he asks works at a cost: the same answers, but every name ever asked for keeps an empty profile. Letting an empty name build breaks: in a side run build_for('', 10) gives nine songs.

{{figure: map@chain}}

The cost: each song read is asked of every filter in the chain until one refuses. Next, Mia never wants tide again, from either source, nor halo, which no source has yet.

## Step 10: Mute one song as one more blocklist {#mute}

A block hides every song of a genre or language; a mute hides one song, by its id. Mia mutes tide, which is in both sources, and halo, which no source has yet. Muting tide again must answer false. Once halo is added to recommended, Mia must never get it, and Leo must.

> Think first: Mia blocks rock and Spanish, and the mix is 1 and 1. mute_song(mia, tide), mute_song(mia, tide) again and mute_song(mia, halo) come, then add_song(recommended, halo, pop, en). What does build_for(mia, 10) give, and what does build_for(leo, 10) give?

A muted song is one more Blocklist, one that reads the song's id instead of its genre. Profile keeps it as a third list in the same chain. Here is Profile whole.

{{code: Profile}}

{{code: Studio.muteSong}}

{{code: PlaylistMixer.muteSong}}

The id is the same in both sources, so both copies of tide are passed over. Muting stores only the id, so a song may be muted before it exists. Profile gains a line and a place in the chain, and Studio and PlaylistMixer a method each; the mixer and the cursor don't change.

The three mutes answer true, false and true. build_for(mia, 10) gives dawn, then drift. Curated passes over tide and ember and gives lumen.

Recommended passes over tide, pulse and halo, so curated gives rain. build_for(leo, 10) gives all ten, halo last.

{{figure: tide-muted}}

| Option | Verdict |
|---|---|
| Take the song out of both sources | Breaks: Leo loses tide too, and halo isn't there to take out |
| A muted set the mixer checks before each pick | Works at a cost: the same answers, but the mixer changes for a rule about one song |
| A third Blocklist, on the id, in the same chain | Our pick |

Refusing to mute a song no source has breaks: the id need not exist yet, so mute_song(mia, halo) must answer true. Keeping mutes in the genre list breaks: in a side run Mia gets tide and halo back.

{{figure: map@mute}}

The cost: the muted set grows with every song a user mutes, and nothing takes one out. This is the final design.

## The final design {#final}

{{figure: map}}

PlaylistMixer passes each call on. Studio owns the two sources, the ratio, the AllowAll filter and each user's profile.

Mixer fills one playlist through a cursor for each source, asking the ratio which is due. A profile chains three blocklists: genres, languages and muted ids. Here is Mia's playlist after she blocks Spanish, through all of it.

{{figure: build-flow}}

And the 3 and 1 build, through the mixer and the ratio.

{{figure: mix-flow}}

## In the interview {#interview}

Write the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the calls, the sources, what is refused |
| 12 | Steps 1 to 4: lists, cursors, the fill-in and used |
| 10 | Steps 5 to 7: parts, who is due, what counts |
| 10 | Steps 8 and 9: filters and the chain |
| 3 | Step 10: muting |
| 5 | A twist, or two callers at once |

Say early that building only reads, and that a song passed over counts for nobody. Write Cursor.take, Mixer.mix and Ratio.first_is_due in full. If time runs short, speak the set_mix checks.

What mid, senior and staff each show:

{{levels}}

## Recap {#recap}

1. The first adds: two lists in a map by name, each with a set of its ids, behind a thin front.
2. build(4) twice: a fresh cursor for each source in each build, so reading changes nothing.
3. Asked for ten: the other source fills in, and the build stops when both have nothing.
4. Tide in both: one used set, and a passed-over song doesn't use up the pick.
5. 3 and 1: two whole numbers in a Ratio, checked before it is replaced.
6. The order of 3 and 1: the source furthest behind its share, by cross-multiplying, a tie to curated.
7. Opal in both: taken rises only for a song that goes in, for the source that gave it.
8. Mia's rock: a filter object the cursor asks, AllowAll for everyone else.
9. Mia's Spanish: one chain of her lists, read at each build.
10. Tide and halo: one more blocklist, on the id.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A third source, trending {#third-source}

"A third source arrives, trending songs, with its own share of the mix. What changes?"

{{figure: twist-trending}}

More than a class. Mixer.mix holds exactly two cursors and two counts, Ratio two parts, and Studio names curated and recommended. All three change to lists: a source and its parts each.

The source due is the one with the smallest taken per part, a tie to the earlier. No fractions are needed: compare two sources at a time by cross-multiplying, as first_is_due does. If the due source has nothing, ask the next smallest.

Take a side run with curated 2, recommended 1 and trending 1 parts, in that order. Each source has four songs: c1 to c4, r1 to r4 and t1 to t4. It starts c1, r1, t1, c2, c3, r2, t2, c4, and on two sources it matches the reference. ListSource, Cursor and the filters don't change.

### Songs heard in the last week {#history}

"Songs a user heard in the last week should not come back. How would you add that?"

{{figure: twist-history}}

This is one more filter about one song. It asks a record, kept outside the mixer, of what this user heard and when. The time comes in on the call, as build_for(user, count, now). The filter is made for each build and joins the chain.

### No more than two of one genre in a row {#genre-spread}

"No more than two songs of one genre should come in a row. Where does that go?"

{{figure: twist-spread}}

This is not a rule about one song. It needs the playlist so far, which allows(song) never sees, so the take must be handed the playlist too.

And today's cursor leaves behind what it passes over. In a side run at 1 and 1, curated holds dawn and lumen, pop, then ember, rock; recommended holds nova and drift, pop, then echo, rock. With today's cursor lumen is lost. Keeping refused songs for a later pick brings it back.

Here a source can have a song again later, so the cursor's place and the fill-in count, which change no answer today, start to matter.

### A mix for each user {#per-user-mix}

"Each user should get their own proportion. What changes?"

{{figure: twist-user-mix}}

The ratio moves into the profile, and Studio hands the mixer the user's ratio or the shared one. Mixer.mix already takes the ratio as an argument, so it doesn't change. A new call sets one user's mix with the same 1 to 100 check.

### Two callers at once {#two-callers}

Suppose an add and a build arrive on two threads at once. A side run plays them by hand: curated dawn, tide and recommended echo, nova, with glow added to curated between two picks.

{{figure: race}}

A cursor reads the live list, not a copy. So glow lands in the build being made: dawn, echo, tide, nova, glow, where the build before it gave four.

Take a lock. Every song and profile lives in one Studio, so one lock there covers it. Every Studio method takes it, the builds too, so no build sees half an add.

```java
synchronized List<String> playlist(int count) {
    return mix(everyone, count);
}
```

```python
def playlist(self, count):
    with self.lock:
        return self._mix(self.everyone, count)
```

Python makes the lock in its constructor as threading.Lock(). No locked method calls another locked method, so a lock is never taken twice. The tests make one call at a time, so the reference leaves it out.

{{figure: race-lock}}

### What each call costs {#costs}

add_song is a set lookup and an append; a block or a mute is a map lookup and a set add. A build reads each source once, asking used and the filters about each song: a few thousand checks. Rereading from the front would cost a pass for every pick.

### In a machine coding round {#coding-round}

A machine coding round is an interview where you write working code that runs against tests. Write a file for each class: Song, ListSource, Cursor, Mixer, Ratio, the filters, Profile, Studio and PlaylistMixer. Python keeps the filters together in `filters.py`.

{{timeplan}}

Get the sources and the loop right first, then the ratio, the filters, and mute last. Keep time for a demo of Mia's afternoon.

### In an implementation round {#stage-by-stage}

An implementation round is an interview where the work comes in parts, each tested before the next.

**Mix two sources** is steps 1 to 4, **a different proportion** steps 5 to 7, **preferences** steps 8 and 9, and **muting** step 10. Tests that catch people: a tie, a passed-over copy that uses up the pick, a blocked song counted, and a mute of both copies.

No test catches a passed-over copy that counts for its source while the pick goes on, or builds after a refused mix over 100. None blocks a language in capitals or for an empty user, or adds a block after a build that already used one. Check those yourself.
