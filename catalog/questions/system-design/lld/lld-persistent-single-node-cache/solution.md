## The question {#question}

Ola runs a small recipe website on one server. It keeps parts of its pages in a cache: values kept close at hand, so the site doesn't build them on every visit.

A cache stores each value under a name called a key, such as home. What it keeps for one key is an entry. This cache keeps its entries in memory and on a disk, so a restart finds them again.

An entry whose time limit has run out must never come back. A crash can cut a write short, and that write must count as never made.

We follow one hour and four keys. home is the home page, versions v1 to v5, and menu is today's menu: soup, salad, then stew. deal is an offer, "half price", that lasts 30 minutes. code is a sign-in code, A7 and later B2, that lasts 5.

We design the classes behind PersistentCache, the one class a test calls. A key and a value are only strings to it: "home" and "v1" are what a test would pass.

One problem to keep in mind. The menu is put as stew at minute 50, for 60 minutes, so it runs out at 110. The server restarts at 60. Step 6 decides what the menu is after the restart, and how long it has left.

{{figure: server-cache}}

## What we're building {#scope}

This page writes names the Python way: put_with_ttl, where Java writes putWithTtl. Ask before you design:

| You ask | They say |
|---|---|
| What calls does the cache take, and in what order do their arguments come? | The eleven calls below, after the constructor. |
| What can a key and a value be? | Any non-empty string, compared exactly. An empty key or value is refused, as is a time limit below 1, and a put on a key that exists replaces it. |
| What happens to a call that can't be carried out? | Nothing throws (raises an error). Each call has its own empty answer (false, the empty string, -1 or 0), and nothing changes. |
| What unit is time in, and who says it? | Whole minutes, carried on each call, and calls come in time order. There is no clock: nothing runs out or gets cleaned by itself. |
| Is the disk real? | No. It is simulated inside the program, and two calls stand in for a restart and a crash. The tests call PersistentCache directly. |
| How big is it, and is anything random or shared? | A few thousand entries at most. Nothing random, one process, and one call at a time. |

The calls, with their arguments in order. A string is text, an int a whole number, and a long a large whole number. Values are written without quotes, and '' is the empty string.

| Call | Takes | Answers |
|---|---|---|
| PersistentCache | nothing | a new, empty cache |
| put | key: string, value: string, now: long | true, or false if refused |
| get | key: string, now: long | the value, a string, or '' |
| remove | key: string, now: long | true, or false if there is nothing to remove |
| size | now: long | how many live entries there are, an int |
| put_with_ttl (step 3) | key: string, value: string, ttl: long, now: long | true, or false if refused |
| ttl_left (step 3) | key: string, now: long | the minutes left, an int, or -1 |
| purge (step 4) | now: long | how many expired entries it dropped, an int |
| log_size (step 5) | nothing | how many changes the log holds, an int |
| restart (step 6) | now: long | how many entries are live after it, an int |
| tear_next_write (step 7) | nothing | nothing |
| compact (step 9) | now: long | how many changes the log holds after it, an int, or -1 |

The argument now is the minute the caller puts on the call, and ttl (time to live) is the time limit, in minutes. An entry is live until its time limit runs out; an entry with no limit is always live. Expired means no longer live.

The code on this page is the reference: the tested code, in Java and Python. A side run is a changed copy of the Python reference, run on the same calls. The reference has no clock, no real disk and no randomness. It has no lock either: a guard only one call can hold at a time. So every claim here holds for one call at a time.

The simulated disk is a list inside the program that restart leaves alone; from step 5, what it keeps is the log. If the program really exits, everything is gone.

So we build these:

- Store, read and remove string values by key, and refuse a bad request without changing anything.
- Give an entry a time limit, and never return it once its minute has come, even before anything cleans it up.
- Keep every change that answered true, in order, so a restart rebuilds the same live entries with the same limits.
- Treat a write cut short as never made, and until a restart give every call but restart and log_size its empty answer.
- Rewrite the log to one change per live entry, whole or not at all.

We leave out a real file, a limit on entries, a damaged record, a second process and two calls at once. Go deeper says what each changes.

## Step 1: Keep the entries in one map behind a thin front {#front}

Ola's site puts home as v1 at minute 0 and the menu as soup at 1. get(home, 2) must then answer v1. A second put of home must replace it with v2, and size must say 2.

> Think first: The cache is empty. put(home, v1, 0), put(menu, soup, 1) and put(home, v2, 3) come in that order. What does the cache keep, and what do get(home, 4) and size(4) answer?

Cache owns a map: a lookup from a key to a value, here from each key to its Entry. We call this map memory. For now an Entry holds only the value.

Cache's put stores a new Entry under the key, replacing any there. Its get answers the key's value, or the empty string. Cache's put and get gain lines in later steps; step 7 shows them whole.

PersistentCache exists because the tests call it. It holds one Cache and passes each call to it.

{{code: PersistentCache.get}}

That makes PersistentCache a **facade**: one small front that passes each call on and decides no rule itself.

put(home, v1, 0) and put(menu, soup, 1) answer true. put(home, v2, 3) replaces home's entry, so get(home, 4) answers v2. size(4) is 2: one entry per key.

{{figure: two-keys}}

| Option | Verdict |
|---|---|
| One class the tests call, holding a map and every rule | Works at a cost: the same answers now, but each later rule becomes another branch in the same few methods |
| A map from key straight to the value string | Works at a cost: the same answers now, but a time limit then needs a second map kept in step with the first |
| A thin front, and a Cache that owns a map of entries | Our pick |

{{figure: map@front}}

The cost is one Entry per key, a few thousand at most, and size walks the whole map. Next, someone puts an empty key, and nothing refuses it.

## Step 2: Refuse a bad request before anything changes {#checks}

At minute 5 someone puts an empty key, then the key note with an empty value. At 6 the menu is removed, and at 7 it is removed again. Both puts must answer false and store nothing, and the second remove must answer false.

> Think first: The cache holds home (v2) and the menu (soup). put('', x, 5), put(note, '', 5), remove(menu, 6) and remove(menu, 7) come in that order. What does each answer, and what does the cache hold after?

Cache's put checks the key and the value first, and answers false before it touches the map. Its remove answers false when the key has no entry.

Each check is a **guard clause**: a test at the top of a method that returns early, before anything changes. So a refused call leaves the map as it was.

put('', x, 5) and put(note, '', 5) answer false. remove(menu, 6) answers true, remove(menu, 7) false, and size(7) is 1. Then put(menu, salad, 8) answers true: a removed key is like any absent key.

{{figure: refused-calls}}

| Option | Verdict |
|---|---|
| Store first, then check, and undo if the check fails | Works at a cost: the same answers now, but every undo must reach everywhere the change went |
| Let PersistentCache check before it passes the call on | Works at a cost: the same answers, but the rules about requests then live in two classes |
| Every check at the top of Cache's method, before the map is touched | Our pick |

Storing the empty value breaks: a value must be non-empty, and get could not tell it from a missing key.

{{figure: map@checks}}

The cost is a check on every put and a lookup on every remove. Next, an offer goes up for 30 minutes, and nothing knows about time.

## Step 3: Give each entry the minute it expires {#expiry-minute}

At minute 10 the deal goes up for 30 minutes. At 39 it must still be there, and at 40 it must be gone. At 20, ttl_left must say 20 minutes are left, and -1 for home, which has no limit.

> Think first: home (v2) and the menu (salad) have no limit. put_with_ttl(deal, half price, 30, 10) comes at minute 10. What does the cache keep about the deal's limit, what does ttl_left(deal, 20) answer, and does get find the deal at 39 and at 40?

Entry gains expires_at: the minute it stops being live, worked out once as now plus the time limit. NEVER, which is -1, marks an entry with no limit. is_live is true when there is no limit, or when the minute asked is still below expires_at.

{{code: Entry}}

That is **absolute expiry**: keeping the minute a thing runs out, instead of how long it lasts. put_with_ttl refuses a limit below 1, then puts with now plus the limit. PersistentCache.put takes now, but gives Cache.put the expiry minute NEVER.

{{code: Cache.putWithTtl}}

A put replaces the whole entry, limit and all, so the newest put decides. ttl_left answers expires_at minus now for a live entry with a limit, else -1. get asks is_live first.

Three things are -1 on this page: NEVER, ttl_left's empty answer, and a compact cut short in step 10.

put_with_ttl(deal, half price, 30, 10) stores minute 40, so ttl_left(deal, 20) is 20. ttl_left(home, 20) is -1. put_with_ttl(home, v3, 20, 21) gives home minute 41, so ttl_left(home, 21) is 20. Then put(home, v3, 22) takes the limit away: ttl_left(home, 22) is -1. get(deal, 39) answers half price, and get(deal, 40) the empty string.

{{figure: deal-line}}

| Option | Verdict |
|---|---|
| Keep the time limit, 30, on the entry | Breaks: ttl_left(deal, 20) needs the minute the 30 began, and the entry doesn't say |
| Keep the put minute and the limit, and add them on each read | Works at a cost: the same answers, but two fields and a sum on every read, for one number |
| Keep the minute it expires, worked out once | Our pick |

Live up to and including minute 40 breaks: in a side run, get(deal, 40) answers half price and size(40) answers 3. A put that keeps a live entry's old limit breaks: in a side run ttl_left(home, 22) answers 19, not -1.

{{figure: map@expiry-minute}}

The cost is one more number per entry. And the deal still sits in memory after 40, so every call must treat it as gone. Next, size, remove and ttl_left meet it.

## Step 4: Hide an expired entry until purge drops it {#hide-expired}

At minute 40 the deal has expired but is still in the map. size(40) must not count it, and remove(deal, 41) must answer false. A purge at 50 must say how many expired entries it dropped, the same whether or not anyone read them.

> Think first: Memory holds home (v3, no limit), the menu (salad, no limit) and the deal (expiry minute 40), and get(deal, 40) has just read the deal. At 41 the code A7 goes in for 5 minutes. What does purge(50) answer?

An expired entry stays in the map, but every call hides it: size skips it, and remove refuses it. Only purge drops it, and it answers how many it dropped.

So a read changes nothing. That is **lazy expiry**: deciding an entry has run out when a call looks at it, not with a timer. Many caches also drop the entry then; this one only hides it.

size(40) is 2, and remove(deal, 41) answers false. put_with_ttl(code, A7, 5, 41) stores minute 46. purge(50) answers 2, the deal and the code, and a second purge(50) answers 0.

{{figure: purge-count}}

| Option | Verdict |
|---|---|
| Drop an expired entry when get finds it | Breaks: in a side run get(deal, 40) drops the deal, so purge(50) answers 1 where it must answer 2 |
| Drop an expired entry when remove finds it | Breaks: in a side run remove(deal, 41) drops it, so purge(50) answers 1 |
| Hide it on every call, and drop it only in purge | Our pick |

Letting size count everything in the map breaks: size(40) answers 3, counting the deal.

{{figure: map@hide-expired}}

The cost: expired entries, up to a few thousand, fill memory until someone calls purge, and nothing calls it by itself. Next, the server restarts, and memory is gone.

## Step 5: Write each change to a log before the map {#log-first}

A restart forgets memory, so everything so far is lost. Every put, put_with_ttl and remove that answers true must be kept somewhere memory isn't, in order, before it answers. A restart must bring each entry back with its expiry minute. Refused calls and purge keep nothing.

> Think first: Since minute 0, nine puts (with or without a limit) and removes answered true, five calls were refused, and purge ran twice. At 50 the menu is put as stew for 60 minutes. In what order should the cache keep it and change the map, and how many changes are kept after?

A Change is one put or remove: the key, the value and the expiry minute. It never changes once made.

{{code: Change}}

The log is an ordered list of Changes, kept where a restart can't erase it. Cache's commit appends a change to the log, then applies it, which means it changes the map. commit is shown whole in step 7.

{{code: Cache.apply}}

LogStore is the class that keeps the log, as a list on the simulated disk.

{{code: LogStore.append}}

That is a **write-ahead log**: a log every change is written to before it is made. On a real disk, an append that fails leaves memory as it was, and no later read finds a value the log lacks. No test can see this order: a cut-short write stops before either step (step 7).

By minute 50, nine calls had answered true, so the log holds nine changes. The deal's and the code's stay, though purge dropped them from memory. put_with_ttl(menu, stew, 60, 50) stores the menu as stew with expiry minute 110; we write that "stew to 110". It is the tenth change.

log_size answers how many changes the log holds: 9 before the menu's put, and 10 after.

{{code: Cache.logSize}}

{{code: LogStore.length}}

{{figure: put-order}}

{{figure: ten-changes}}

| Option | Verdict |
|---|---|
| Save the whole map when the program shuts down | Breaks: a crash never reaches the shutdown step, so every change since the last save is gone |
| Change the map first, then append | Works at a cost: the same answers in every test, which can't see the order. But an append that fails while the program runs, on a full disk, leaves memory holding a value the log lacks |
| Purge writes a remove for each entry it drops | Breaks: in a side run log_size() at 50 answers 11 where it must answer 9, and purge must keep nothing |
| Append the change, then apply it, through one commit | Our pick |

{{figure: map@log-first}}

The cost: the log only grows, keeping every change ever made, not only the live entries. home's four puts are four changes. Next, the server restarts at 60, and the ten changes are all that is left.

## Step 6: Rebuild memory by replaying the log in order {#replay}

At minute 60 the server restarts. home must come back as v3, and the menu as stew with 50 minutes left: it was put at minute 50 with a 60-minute limit. The deal, expired at 40, must not come back.

> Think first: Memory is empty after the restart at 60. The log holds the ten changes of step 5, oldest first. What comes back, with what expiry minutes, and what does restart(60) answer?

restart does four things, in order:

1. It empties the map.
2. It asks LogStore to load every change, oldest first.
3. It applies each with the same apply that commit uses, so the last change to a key wins.
4. It drops the expired, as purge does, and answers how many entries are live.

That is **replay**: rebuilding state by applying a log's changes again, oldest first. An entry comes back with its expiry minute, because the change holds the minute. The log is left as it was. The code is in step 7.

restart(60) applies ten changes, leaving home v3, the menu stew to 110, the deal to 40 and the code to 46. The deal and the code are dropped, so it answers 2. get(menu, 60) is stew, ttl_left(menu, 60) is 50, get(deal, 60) is '', and log_size() is still 10.

{{figure: ten-then-memory}}

| Option | Verdict |
|---|---|
| The change keeps the time limit, counted again from the restart | Breaks: in a side run restart(60) answers 4, the menu has 60 minutes left, and get(deal, 60) answers half price |
| Replay newest first, applying each change in turn | Breaks: in a side run home comes back as v1 and the menu as soup |
| Skip each expired change while replaying | Breaks: an older live value comes back from under a newer expired one. In a side run of put(k, old, 0) and put_with_ttl(k, new, 5, 1), restart(10) answers 1 and get(k, 10) old, where they must answer 0 and '' |
| Apply every change in order, then drop the expired | Our pick |

Loading the expired entries and letting lazy expiry hide them breaks: restart(60) answers 4, not how many are live. Saving a copy of the map beside the log works at a cost: two things to write on every change, which must agree.

{{figure: map@replay}}

The cost: a restart reads the whole log, every change ever made. A rebuild gives the same answers as the memory it replaced, so no test can tell them apart. Next, at 61 a write dies halfway.

## Step 7: Treat a write cut short as never made {#torn-write}

At minute 61 the next write is set to die halfway. The put of home as v4 must answer false, and home must still be v3 after the restart at 63. After a crash the cache gives its empty answer to every call except restart and log_size, until restart.

> Think first: The cache holds home (v3, no limit) and the menu (stew to 110), and the log holds ten changes. tear_next_write() comes, then put(nope, '', 61), then put(home, v4, 61). Which call is cut short, and what do get(home, 62), size(62) and put(lamp, on, 62) answer before restart(63)?

tear_next_write arms one tear: a mark that cuts the next real write short. The next put, put_with_ttl or remove that passes its checks uses it; a refused call doesn't. Arming twice is arming once.

commit looks for the tear first. If one is armed, commit uses it up, marks the cache down, asks LogStore to append a torn change, and answers false. Down is that state after a crash.

{{code: Cache.commit}}

{{code: Cache.tearNextWrite}}

That is a **torn write**: a write cut off partway by a crash, to be read back as if never made. In the reference, append_torn stores nothing; a real log would hold half a change there.

{{code: LogStore.appendTorn}}

Each Cache method checks down at its top: here are put and get.

{{code: Cache.put}}

{{code: Cache.get}}

restart drops the armed tear, clears down, then does step 6's four things.

{{code: Cache.restart}}

put(nope, '', 61) is refused and leaves the tear. put(home, v4, 61) answers false, and the cache is down: get(home, 62) is '', size(62) 0, put(lamp, on, 62) false. log_size() is still 10. restart(63) answers 2, and get(home, 63) is v3.

{{figure: cut-short}}

| Option | Verdict |
|---|---|
| Store the change anyway, since most of it was written | Breaks: in a side run get(home, 63) answers v4, a value the caller was told failed |
| Answer false but keep the cache up | Breaks: in a side run put(lamp, on, 62) answers true after the crash, and restart(63) answers 3 |
| Store nothing, go down, and replay only whole changes | Our pick |

Letting the empty put use the tear breaks: a call its checks refuse must not use it, yet it would take the cache down.

{{figure: map@torn-write}}

The cost: after a crash nothing works until someone restarts. And a real log needs each change's length and a check of its bytes to find a half one (Go deeper). Next, Ola may want the log kept somewhere else.

## Step 8: Hand the cache a store it can't see inside {#store-seam}

Ola may one day keep the log in an embedded database, a database that runs inside the program. Cache now asks LogStore for four things: append, append a torn change, load, and length, which log_size reads. A database must answer the same four, and Cache must not change for it.

> Think first: Cache calls LogStore from commit, restart and log_size, and LogStore keeps a list. Which classes change for a database, and which don't?

Store is an **interface**: a list of calls a class promises to answer, with no code of its own. It has the four calls; step 9 adds a fifth. LogStore keeps the promise with a list, and its load answers a copy of it.

{{code: LogStore.load}}

Cache is handed a store when it is made, and calls only those methods. PersistentCache's constructor is the one place that names LogStore.

In Java, LogStore implements Store. Python has no Store class: Cache takes any object with the methods, which is called duck typing. The class map below draws Store as Java has it.

{{figure: four-calls}}

No answer changes: after the restart at 63, LogStore's list still holds the ten changes.

| Option | Verdict |
|---|---|
| Cache opens the file and writes the record format itself | Works at a cost: the same answers, but a database backend means opening Cache and its tests |
| A store that decides what a change means, and keeps its own map | Works at a cost: the same answers, but two maps to keep in step, and the store and the cache now need each other |
| A small store interface handed to Cache, which keeps the rules | Our pick |

A subclass of Cache per backend works at a cost: every rule is inherited into every backend. Passing a file name to Cache breaks the ask: Cache still knows it is a file.

{{figure: map@store-seam}}

The cost: one more class, and in Java an interface. No interface can promise what load gives back after a crash; each store must. Next, by 64 the log holds eleven changes.

## Step 9: Rewrite the log to hold only the live entries {#compact}

At minute 64 a new code, B2, goes in for 5 minutes. At 70 the log holds 11 changes for 2 live entries: home's four puts, the menu's four changes, the expired deal and two expired codes. Every restart replays all 11.

> Think first: At 70 memory holds home (v3, no limit), the menu (stew to 110) and the code B2 (expiry minute 69). The log holds 11 changes. What should a rewrite leave in the log, and what does compact(70) answer?

compact drops the expired from memory first, as purge does. Then it builds one put per live entry, with its value and expiry minute, and hands the store that list to replace the old. It answers how many changes the log holds now. Its code is in step 10.

That is **compaction**: rewriting a log so it keeps only what it takes to rebuild the state. A restart after it brings back the same live entries.

put_with_ttl(code, B2, 5, 64) stores minute 69, and log_size() is 11. compact(70) drops B2 and answers 2: put home v3 with no limit, and put menu stew to 110. restart(71) answers 2, and ttl_left(menu, 71) is 39.

{{figure: before-after}}

| Option | Verdict |
|---|---|
| Keep the expired entries in the new log | Breaks: in a side run compact(70) answers 3, and the expired B2 stays on |
| Write each live entry with no limit | Breaks: in a side run ttl_left(menu, 71) answers -1, so the menu never expires |
| Drop the expired, then one put per live entry, limit kept | Our pick |

Answering how many changes were dropped breaks: compact(70) answers 9, and it must answer how many the log holds now.

{{figure: map@compact}}

The cost: a pass over every entry and a whole new log, a few thousand puts at most. Nothing calls compact by itself; a real cache would when the log reaches a few times the live entries. Next, a rewrite dies halfway.

## Step 10: Swap the new log in whole, or not at all {#swap}

At minute 72 home becomes v5, so the log holds 3 changes. At 73 a compaction is cut short. After the restart, home must still be v5, and the log must still hold all 3.

> Think first: The log holds put home v3, put menu stew to 110 and put home v5, and the cache is up. tear_next_write() comes, then compact(73). What does compact answer, what does the log hold, and what is home after restart(75)?

The new list is built whole, beside the old one, and the store swaps it in with one replace. A crash before the swap leaves the old log, and after it the new one, never a mix.

That is an **atomic swap**: a change that happens whole or not at all. In the reference, replace is one assignment in Python and a clear, then an add of every change, in Java. A tear can cut neither.

{{code: LogStore.replace}}

compact checks down first, then drops the expired. If a tear is armed, compact uses it: it goes down and answers -1 before the store is touched, so the new list is never built.

{{code: Cache.compact}}

put(home, v5, 72) makes the log 3. After tear_next_write(), compact(73) answers -1, and get(home, 74) is ''. restart(75) answers 2, get(home, 75) is v5, and log_size() is still 3.

{{figure: two-logs}}

| Option | Verdict |
|---|---|
| Empty the log, then append the live puts one by one | Breaks: in a side run cut short halfway, log_size() answers 1 and restart(75) answers 1, so the menu is lost |
| Answer -1 but keep the cache up | Breaks: in a side run get(home, 74) answers v5 after the crash |
| Build the new list whole, then swap it in with one replace | Our pick |

A lock around compact breaks the ask: a crash ignores locks, so in a side run a rewrite cut short halfway still loses the menu.

{{figure: map@swap}}

The cost: for a moment there are two logs, so twice the space. The reference's swap can't really be cut, so the tests check that a torn compact leaves the old log and takes the cache down. This is the final design.

## The final design {#final}

{{figure: map}}

PersistentCache passes each call on. Cache owns the map and runs every check. Puts and removes reach the map only through commit and apply; purge and restart are the only other code that changes it. Store is the promise Cache relies on, and LogStore keeps it with a list.

Here is PersistentCache whole: every method is one line.

{{code: PersistentCache}}

Here is the menu becoming stew at 50, through every class.

{{figure: put-flow}}

And the restart at 60.

{{figure: restart-flow}}

## In the interview {#interview}

Talk the design through, and write the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the calls, the empty answers, time in minutes, the simulated disk |
| 10 | Steps 1 to 4: the map, the checks, the expiry minute and purge |
| 15 | Steps 5 to 7: the log first, the restart, a write cut short |
| 5 | Step 8: the store's promise |
| 5 | Steps 9 and 10: the rewrite, whole or not at all |
| 5 | A twist, or two calls at once |

Say early that a refused call gives its empty answer and changes nothing, and that every change goes through commit. Write Entry.is_live, Cache.commit, Cache.restart and Cache.compact in full. If time runs short, speak ttl_left.

What mid, senior and staff each show:

{{levels}}

## Recap {#recap}

We let one hour of Ola's site break each design.

1. home put twice: a thin front, and a Cache that owns a map of entries.
2. An empty key and a menu removed twice: every check before anything changes.
3. The deal at 40: each entry keeps the minute it expires.
4. The deal still in memory: hidden on every call, and dropped only by purge.
5. A restart ahead: each change goes to a log before the map.
6. The restart at 60: apply every change in order, then drop the expired.
7. The put of v4 cut short: store nothing, go down, and wait for restart.
8. A database one day: a small store promise that Cache relies on.
9. Eleven changes for two entries: one put per live entry.
10. The rewrite cut short: build it whole, and swap it in with one replace.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first five are changes an interviewer may ask for, and none is free.

### What a real file adds {#real-disk}

The reference's log is a list, so it outlives restart but not the program. A file needs three more things.

First, a flush: making the computer put the bytes on the disk itself, not just in memory. Each change is flushed before commit answers true, so every write waits on the disk, far longer than the map change takes.

Second, each record gets its length and a check of its bytes, so load stops at the torn tail. The reference's append_torn only sets a flag, torn_tail, that nothing reads. Cut that tail off before the next append, or the next record lands after it and can't be read.

Third, compaction writes a new file beside the old one, flushes it, then renames it over the old. A rename on one disk is a single step, so a crash leaves one file or the other.

{{figure: file-steps}}

```java
void replaceFile(Path log, List<String> records) throws IOException {
    Path next = log.resolveSibling(log.getFileName() + ".new");
    try (FileChannel out = FileChannel.open(next, CREATE, WRITE, TRUNCATE_EXISTING)) {
        for (String record : records) {
            out.write(ByteBuffer.wrap(record.getBytes(UTF_8)));
        }
        out.force(true);
    }
    Files.move(next, log, ATOMIC_MOVE, REPLACE_EXISTING);
}
```

```python
def replace_file(log, records):
    new = log + ".new"
    with open(new, "w") as out:
        for record in records:
            out.write(record)
        out.flush()
        os.fsync(out.fileno())
    os.replace(new, log)
```

Cache's rules stay as they are.

### An embedded database instead of a log {#new-backend}

"We want to keep entries in an embedded database instead of a log file. What changes?"

{{figure: twist-backend}}

A new class keeps Store's promise: append, append_torn, load, replace and length. PersistentCache's constructor changes one line, to make it. Cache doesn't change, as long as the database can answer those five calls.

The new class owns what a crash leaves behind: its load must give back only whole changes. A database does that with a transaction, a group of writes kept whole or not at all.

### At most 1000 entries, the least recently used out {#capacity}

"Memory is limited. Keep at most 1000 entries and drop the least recently used one. Where does that go?"

{{figure: twist-capacity}}

The least recently used entry is the one untouched for longest.

An order of keys sits beside the map, and a key moves to its end on every get or put. When a put would make 1001 entries, the key at the front is dropped. A Python OrderedDict, or a Java LinkedHashMap kept in access order, does both.

A read now changes the cache, so step 4's rule goes. The dropped entry must go through commit as a remove, or a restart brings it back. Reads are not logged, so a restart loses the order of use. Ask whether an expired entry counts toward the 1000.

### A damaged change in the middle of the log {#damaged-middle}

"A record in the middle of the log is damaged, not only the last one. What do you do?"

The reference can't see one: it has no check on a change. With a check on each record, load finds the bad one. Stop there and lose every later change, or skip it and perhaps replay a put without the remove that followed it. Either way, restart must tell the caller what was lost.

### A second process opens the same log {#two-processes}

"A second process on the same machine opens the same files. What breaks?"

Each process has its own map, so the two drift apart, and two writers can mix their records in one file. This is a single-node design with one writer: the first process locks the file, and a second is refused.

### Two calls at once {#two-callers}

Suppose two puts on home arrive on two threads: two lines of work running at the same time. put(home, v6, 1) is on thread A and put(home, v7, 1) on thread B. A appends v6, B appends v7, B applies v7, A applies v6. A side run does this after put(home, v3, 0), calling LogStore.append and Cache's apply directly.

{{figure: race}}

The log ends with v7, but memory holds v6, applied last. get(home, 1) answers v6; then restart(2) answers 1, and get(home, 2) answers v7.

So take one lock in Cache, held from the checks through the append and the apply. Every method PersistentCache calls takes it, reads, restart and compact too, so no read sees memory and the log out of step.

```java
synchronized boolean put(String key, String value, long expiresAt) {
    // the same body as before
}
```

```python
def put(self, key, value, expires_at):
    with self.lock:  # threading.RLock(), made in __init__
        ...  # the same body as before
```

put_with_ttl calls put, and restart and compact call purge, so a call may take the lock it holds. Java's synchronized allows that; in Python use an RLock, which the same caller may take again.

{{figure: one-at-a-time}}

With the lock, v7's call waits, so memory and the log both end with v7. The reference has no lock because the runner makes one call at a time, and nothing waits.

### In a machine coding round {#coding-round}

A machine coding round is an interview format where you write working code that runs against tests. Write a file for each class: Entry, Change, Store, LogStore, Cache and PersistentCache. Python keeps Entry and Change in `models.py`, and may leave Store out.

{{timeplan}}

Store and read first, with the checks; then the expiry minute; then the log, the restart and the tear; the rewrite last. Keep time for a demo of the hour's calls.

### In an implementation round {#stage-by-stage}

An implementation round is an interview format where the work comes in four parts, each tested before the next.

**Store and read** is steps 1 and 2.

**Time limits** is steps 3 and 4: get the deal gone at exactly its minute, and reads that clean nothing.

**Survive a restart** is steps 5 to 7: the expiry minute kept through a restart, and a torn write that stores nothing. Two traps the tests miss: a newer expired put over an older live one, and a refused call that must leave the tear armed.

**Compaction** is steps 9 and 10: a torn compact leaves the old log.
