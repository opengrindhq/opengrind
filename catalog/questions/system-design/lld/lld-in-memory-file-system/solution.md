## The question {#question}

Design a file system that lives in memory. A small program makes folders and files, reads them back, and lists what a folder holds. Later it moves and removes whole folders, with everything in them. It names each one by a path, such as `/work/plan.txt`.

Our program keeps Meera's notes.

{{figure: notes}}

Every path starts at the root, the top folder. Meera has a folder `/work`. It holds her plan, a file with the text "buy milk", and an empty folder called `done`. Next to it is `/work-old`, with an older plan that says "paint".

Here's one problem to keep in mind. Meera has finished with `/work`. Her program moves it into the folder for finished things, from `/work` to `/work/done/work`.

But `done` is inside `/work`. {{fig:vanished}} shows what a simple move does.

{{figure: vanished}}

The call returned true, there was no error, and her plan is gone. What should the call do, and how could our code know? Step 9 answers it.

## What we're building {#scope}

Ask before you design. Each answer here decides something later.

| You ask | They say |
|---|---|
| What does a path look like? What about double slashes and dots? | It starts at the root, with a slash. Empty parts and single dots are skipped. A double dot steps back one part, and never above the root. |
| Does making a folder make the missing ones above it? Does writing a file? | `mkdir`, the call that makes a folder, makes every missing one on the way. If something is already at the path, it returns false. Writing a file never makes a folder. |
| Can a file and a folder share a name? | Not in the same folder. Case matters, so `A` and `a` are two names. |
| What does listing show, and in what order? | A folder's own entries, sorted by character, with a slash after each folder's name. For a file, just its name. |
| Does removing a folder need it to be empty? | No. Everything inside goes with it. Only the root can't be removed. |
| In a move, is the target the folder to move into, or the new path? | The new path itself. So one move can change the folder and the name. |
| What happens when a call can't be done? | Nothing throws and nothing changes. It returns false, an empty text or an empty list, and size returns -1. |
| How big is the tree, and do calls come at once? | A few thousand entries, not very deep. Design for one call at a time, then say what breaks with two. |

An entry is a file or a folder. A tree is what they make together: one root, with entries that hang below it and never join up again.

So we build four things.

- Make folders and files by path, read a file back, and list a folder.
- Remove a file, or a folder with everything in it.
- Move a file or a folder to a new path.
- Say how big a folder is, and find entries by name below it.

We also make two promises. However a path is written, it leads to the same place. And a refused call leaves the tree exactly as it was.

We leave out a current folder, owners and rights, and links from one entry to another. Nothing is kept on disk either. When the program stops, the tree is gone.

## Step 1: Start with a map from path to text {#text-by-path}

The program writes "buy milk" to `/work/plan.txt`. A moment later it wants the text back, and nothing remembers it yet.

> Think first: What's the least you need so that a file written at `/work/plan.txt` can be read back?

It's tempting to draw a class for everything we heard: Folder, File, Name, Root. So far nothing says which of them we need.

Start with the least that works: one map. A map finds a value by its key. Here the key is the whole path, and the value is the file's text.

```java
Map<String, String> texts = new HashMap<>();
```

```python
texts = {}
```

One class holds the map, and the program calls it. That's FileSystem. Writing puts a text under a path, and reading looks the path up.

{{figure: keys}}

Meera's two plans are two keys, as {{fig:keys}} shows. There are no folders at all. `/work` is only the first letters of a key.

Many people start here, and for writing and reading it's right. But the key is the exact text, and the same file can be written in more than one way.

## Step 2: Read every path in one place {#one-spelling}

The plan was written to `/work/plan.txt`. Another part of the program joins two pieces of text, and asks for `/work//plan.txt`. It gets nothing back.

{{figure: spellings@asked}}

To us, all four are the same file. To the map, three of them are keys it has never seen.

> Think first: `/work//plan.txt` and `/work/done/../plan.txt` are the same file. Where in the code should that be decided?

Replacing double slashes with one would fix the second line of {{fig:spellings}}. It does nothing for the dots.

So stop treating the path as one text. Cut it at its slashes, and keep the list of names.

- Skip an empty part, and skip a single dot.
- For a double dot, take the last name off the list, if there is one.
- Keep anything else.

{{figure: cut}}

In {{fig:cut}}, `done` goes onto the list, and the double dot takes it off again. Two names are left, `work` and `plan.txt`. `/../work/plan.txt` ends the same way: its double dot finds nothing to take off, so it does nothing.

Each method could do this cutting itself. Then eight methods would carry the same rules, and one that forgot a rule would see a different file. So put it in a small class of its own, Path, and let every method get its names from there.

{{code: Path.parse}}

A text with no slash at the front gives no path at all. And if no names are left, the path is the root.

Nothing changes a Path once it's made, and two paths with the same names mean the same place. An object like that is called a **value object**: it never changes, and only its contents matter. Our code never asks whether two are equal, so Path has no method for that.

{{figure: spellings}}

The rule reads only the text. It never looks at what exists. So `/nope/../work/plan.txt` works, even though there is no `/nope`. Say that aloud, since some real systems refuse it.

The names are clean now. But the map can still hold only files, and the program has just asked for an empty folder.

## Step 3: Let each folder hold its own names {#own-names}

The program makes `/work/done`, to hold finished things later. Our map has nowhere to put it.

{{figure: hang@flat}}

A key needs a file's text, and `done` has no file in it yet. Listing `/work` is awkward too: it reads every key in the map to find the few under `/work`.

> Think first: The program makes `/work/done` and puts nothing in it. Where does that folder live in your design?

| Option | Verdict |
|---|---|
| Keep the one map, and add a key such as `/work/done/` for an empty folder | Works at a cost: listing still reads every key, and moving a folder rewrites the key of everything below it |
| One map, plus a list of children for each folder | Works at a cost: listing is quick, but each name is kept in two places, and every change must fix both |
| Each folder holds only its own names | Our pick |

So make a folder a real thing, a Directory. It has a small map of its own, from a name to the thing with that name. Only the things directly in it are there, and only by name, never by path.

{{figure: hang}}

Read the lower half from the root. The root holds two names, `work` and `work-old`. The folder `work` holds `done` and `plan.txt`. And `done` holds nothing, which is fine for a folder.

A file becomes a class too, File, with its name and its text. A folder needs two short methods for now, one to look a name up and one to put an entry in.

{{code: Directory.child}}

{{code: Directory.add}}

Listing `/work` now opens one folder and reads two names. And a name can be there only once, since it's a key.

The price is in reading. It was one lookup, and now it's one for each name in the path. With a few thousand entries both are fast enough. We pick this one because a whole branch, a folder and everything below it, now hangs from one name.

One thing is still open. The map inside a folder must hold two kinds of thing, a File and a Directory. What type is its value?

## Step 4: Give files and folders one shared type {#one-shelf}

Listing `/work` must show `done/` and then `plan.txt`. That's one sorted list, with a slash after the folder. But the two come from different classes, and they must never share a name in one folder.

> Think first: A folder holds files and folders under one set of names. What type should its map hold, and who adds the slash?

{{figure: shelf@tries}}

Both designs in {{fig:shelf}} can be made to work. With two maps, every lookup tries both, and only care stops a name from being in both. With a flag, every method must read the flag first, and a file carries a map it should never use.

Look at it from the folder's side. Whatever it holds is a thing with a name. So give File and Directory one parent type, Entry, and let the map hold entries.

{{figure: shelf}}

Where the two kinds differ, each answers for itself. Ask an entry for its label, and a file gives its name. A folder gives its name with a slash.

{{code: Directory.label}}

Ask it for its listing, and a file gives a list with only its own name.

{{code: File.listing}}

A folder gives the label of each thing it holds. `names` is a short helper that returns the folder's names in sorted order.

{{code: Directory.listing}}

{{figure: labels}}

In {{fig:labels}}, the folder never asks "which kind are you?". It asks for a label and uses what comes back. The slash is added after the sort, so it never changes the order.

A Directory is an Entry too, so a folder can hold a folder, to any depth. This shape has a name, the **composite pattern**: one thing and a group of things answer the same calls.

The cost is one more class. And each new question we ask an entry is written twice, once for each kind.

Files and folders hang together now. But a caller still gives us a text such as `/work/plan.txt`, and nothing leads from that to the file.

## Step 5: Walk the path, a name at a time {#walk}

The program asks for `/work/plan.txt`. Path gives two names. The file hangs somewhere below the root, and no entry knows its own path.

> Think first: You hold the root folder and the names `work` and `plan.txt`. How do you get to the file, and what can stop you?

Here's the idea the whole design rests on. A path isn't the name of a file. It's directions.

Start at the root and ask it for `work`. You get a folder. Ask that folder for `plan.txt`, and you get the file. There are no names left, so this is the entry.

{{figure: directions}}

{{fig:directions}} also shows a walk that fails. `plan.txt` is a file, and a file holds no names, so the walk stops there. A name that isn't there stops one too. Both give nothing, and the caller turns that into its own empty answer.

The walk needs an owner that holds the root. That's a new class, FileTree. Its method `resolve` takes a Path and returns the entry it leads to, or nothing.

{{code: FileTree.resolve}}

To step down, the walk needs to know whether it's standing in a folder. So it asks the entry: are you a folder? A Directory says yes by handing back itself. A File hands back nothing, the answer it inherits from Entry.

{{code: Directory.asDirectory}}

`asFile` asks the same about a file: a File hands back itself, and a Directory hands back nothing. With those two, reading a file is short.

{{code: FileTree.readFile}}

Listing has the same shape: walk to the entry, and ask for its listing. One more helper, `folderAt`, does the walk and then returns the entry only if it's a folder. We'll use it to write, remove and move.

FileSystem keeps no data any more. It's the thin class that callers use, and it passes each call to the tree.

We can now walk to anything that's there. Writing a file and making a folder change the tree, and those calls can be refused.

## Step 6: Find every refusal before the first change {#look-first}

By mistake, the program calls `mkdir` with `/work/plan.txt/may`. Our first `mkdir` walks down and makes a folder wherever it doesn't find a folder. It finds a file called `plan.txt`, puts a new folder in its place, and returns true.

{{figure: in-the-way@blind}}

"buy milk" is gone, and nobody was told.

> Think first: `mkdir` is called with `/work/plan.txt/may`, and `plan.txt` is a file. What must be true of the tree when it returns?

The fault is that `mkdir` calls `add` without looking. Putting an entry under a name that's taken replaces what was there. So look first, and add only under a name that's free.

{{figure: in-the-way}}

`mkdir` refuses a bad path, and a path where something already is. Then it walks. It goes into a folder, and makes one where the name is missing. A file on the way is a refusal.

{{code: FileTree.mkdir}}

The last `return false` looks dangerous, since it comes after the folders are made. Could `mkdir` make two folders, and then meet a file? No. Everything below a new folder is new, so a file can only turn up before the first new one.

Writing a file takes two looks: the parent folder must be there, and the name must be free or held by a file. Two short helpers find them: `parent` gives a path without its last name, and `name` gives that last name.

{{code: FileTree.writeFile}}

{{figure: path-life}}

{{fig:path-life}} shows what can be at one path, and what the two calls do. The words in red are refusals: either call where a folder is, and `mkdir` where a file is.

A write to `/home/list.txt` is refused, because there is no `/home`. A write that made the folder would turn a misspelt path into a new folder.

This is the rule for every call that changes the tree: find every reason to refuse, then change. The cost here is that `mkdir` walks the path twice.

So far the tree only grows. Nothing can be taken out of it.

## Step 7: Remove a whole branch with one cut {#one-cut}

The program also keeps scratch files in `/tmp/run`, called `log.txt` and `err.txt`. It's done with them, and removes `/tmp`. That's four entries, and they must all go, or none.

{{figure: cut-branch@hangs}}

> Think first: `/tmp` holds a folder with two files in it. How many links must change to remove all four entries?

You could visit and delete everything below. But if that stops halfway, the branch is half gone.

Look at how `/tmp` hangs in {{fig:cut-branch}}. The root holds the name `tmp`, and that's the only link to it. Every walk starts at the root. Take that one name out, and no path leads to `/tmp` or to anything below it.

{{figure: cut-branch}}

It's one cut, however much hangs there, so it can't be half done.

An entry doesn't know which folder holds it. So `remove` walks to the parent, and asks it to drop the last name.

{{code: FileTree.remove}}

{{code: Directory.remove}}

The folder's `remove` gives back the entry it dropped, or nothing if the name wasn't there. So removing `/tmp` again returns false. The root hangs from nothing, so there's no link to cut, and it's refused.

The four entries stay in memory until Java or Python clears what nobody can reach. In a language that doesn't do that, we'd have to visit each one and free it.

We can cut a branch off. Meera wants hers somewhere else, not gone.

## Step 8: Move: look, then cut and tie {#cut-and-tie}

Meera files `/work` away as `/home/may`, but there is no `/home`. Our first move cuts `work` from the root, and only then looks for `/home`.

{{figure: lost-branch}}

It returns false. But in {{fig:lost-branch}}, `/work` now hangs from nothing. The call was refused, and her plan is gone all the same.

> Think first: Moving `/work` to `/home/may`, with no `/home`. In what order do you look, cut and tie, so that a refusal costs nothing?

A move is one cut and one tie. Nothing inside the branch changes, because no entry knows its own path. The mistake was to change something before looking.

So look for everything first.

1. Both paths are good, and neither is the root.
2. The entry is there, in its old folder.
3. The new folder is there.
4. The new name is free.

Only then make three changes: take the name out of the old folder, rename the entry, and put it in the new folder. In code, that's three lines.

```java
origin.remove(source.name());
entry.name = target.name();
destination.add(entry);
```

```python
origin.remove(source.name())
entry.name = target.name()
destination.add(entry)
```

`origin` is the old folder, and `destination` is the new one. None of the three lines can be refused, since we've looked at everything that could stop them.

{{figure: cut-tie}}

{{fig:cut-tie}} moves `/work` to `/work-old/may`. Afterwards the root lists only `work-old/`, and `/work-old/may/plan.txt` still says "buy milk".

A caller sees all of the move, or none of it. The word for that is **atomic**. Here it holds for one caller at a time; *Two calls at once*, in Go deeper, is about the other case.

You could also cut first, and put the branch back on a refusal. But then each reason to refuse needs its own undo.

One cost stays. A name is kept twice, as the key in the folder and in the entry itself, so a move must change both.

Every check now passes for one move that must not happen, the one from the start.

## Step 9: Refuse to move a folder into itself {#tied-to-itself}

Move `/work` to `/work/done/work`. Both paths are good. The entry is there, the folder `done` is there, and it has nothing called `work`. Every check says yes.

> Think first: Every check we have says yes to this move. What goes wrong, and what can tell you before the cut?

Say we go ahead. We cut `work` from the root, and tie it inside `done`.

{{figure: loop}}

Now `work` holds `done`, and `done` holds `work`. That's a **cycle**: follow the links, and you come back to where you began. The root holds neither of them, so no path leads in. Nothing was deleted, and all of it is lost.

You can see the fault before the cut, in the two paths alone. The target is inside the source. So compare them name by name. If the target begins with all of the source's names, refuse.

{{figure: inside}}

{{fig:inside}} tries two targets. `/work/done/work` begins with `work`, so it's refused. `/work-old/may` begins with another name, so it may go on.

It's easy to compare the texts instead, and get this wrong. The letters `/work` do begin `/work-old/may`. That check would refuse a good move.

{{code: Path.within}}

With this one added, here's the whole move.

{{code: FileTree.move}}

The first `if` needs only the two paths. Then the two walks find the folders, and the last check looks at the two names. Nothing changes before `origin.remove`.

The new check costs one short comparison. It also refuses a move onto the same path, which the check for a free name would refuse anyway.

Next, Meera asks a question about a whole branch.

## Step 10: Let a folder add up what it holds {#ask-the-folder}

Meera moves her folder back to `/work`, and asks how much she has written in all. The answer must count every file, at any depth. Our listing sees only what's directly in a folder.

> Think first: How big is the root, when its files are at different depths? Who adds up what?

Ask the entry, as we did for the label. A file's size is the number of characters in its text.

{{code: File.size}}

A folder's size is the sum of the sizes of what it holds.

{{code: Directory.size}}

One of those may be a folder, and it answers the same way. That's **recursion**: a method that calls itself on a smaller piece.

{{figure: sizes}}

In {{fig:sizes}}, the root asks `work` and `work-old`. `work` asks `done`, which is empty and says 0, and `plan.txt`, which says 8.

So `work` says 8, `work-old` says 5, and the root says 13.

It ends because every branch ends, in a file or an empty folder. With a cycle in the branch, it wouldn't.

`FileTree.size` walks to the entry and asks it. If nothing is there, it returns -1. That keeps a missing folder apart from an empty one, whose size is 0.

| Option | Verdict |
|---|---|
| Keep a total on each folder, and fix it on every change | Works at a cost: the answer is ready, but every write, remove and move must fix the total of each folder above it |
| Add it up when someone asks | Our pick: there's nothing to keep right, and a few thousand entries are quick to visit |

Here's the whole of Entry. It's every question we ask of a file or a folder without knowing which it is. Its last method, `collect`, is for the next step.

{{code: Entry}}

There's one limit. Each level of folders puts more calls inside each other, and Python allows about a thousand. Its `size` takes two a level, one for the folder and one for the loop in its `sum`. So it fails at about 500 levels, and the next step's search at about 1,000.

Java gets deeper, but has a limit too. A tree that deep needs a loop, with its own list of folders still to visit.

A folder's size is the same, whichever entry answers first. Search is next, and there the order matters.

## Step 11: Find by name, then sort once {#find-by-name}

Meera looks for every `plan.txt`. We visit the folders in name order, `work` and then `work-old`, and return the paths in that order. But the answer should be sorted by character, and sorted that way they come the other way round.

{{figure: search@visit}}

> Think first: An entry doesn't know its own path. How does a search return full paths, and in the right order?

Going down is like size, with two differences.

First, the search carries the path with it. Each folder is told the path so far, and adds each name to it. Second, the answers go into one list, which is handed down as well.

{{code: Directory.collect}}

A name that matches goes on the list. The search still goes into that entry, since a folder called `plan.txt` could hold another one. A file has nothing below it, so its `collect` does nothing.

Then sort the finished list, once. Visiting the names in order isn't enough, as the next picture shows.

{{figure: search}}

Of the two names, `work` is shorter, so it comes first. In the full paths, `work` is followed by a slash. `work-old` has a hyphen there, and a hyphen comes before a slash.

{{code: FileTree.find}}

A search from `/work` finds only `/work/plan.txt`. A search from a file finds nothing. And the folder you start from never counts, so looking for `work` from `/work` finds nothing too.

Every search visits every entry below. An index, a map from each name to its entries, would be quicker. But an entry doesn't know its path, and every write, remove and move would have to keep the index right.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the left. Callers talk to FileSystem, which passes each call on. FileTree holds the root, walks each path, and looks for every reason to refuse before it changes anything.

Path turns a text into names. Entry is what a file and a folder have in common. A File holds a text, and a Directory holds more entries.

Here are two calls through all of it. The program writes "buy bread" over the text in Meera's plan, and then asks for the size of `/work`. The new text has 9 characters, and `done` is empty, so the answer is 9.

{{figure: write-then-size}}

A new rule for writing paths opens Path. A new reason to refuse opens FileTree. A new question about a branch goes to the entries, with one method in FileTree and one in FileSystem to reach it.

## In the interview {#interview}

Draw the tree early, and point at it throughout. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: paths, missing folders, what a refused call does |
| 6 | Steps 1 and 2: the first map, and reading a path |
| 10 | Steps 3 to 5: folders with names, one shared type, the walk |
| 6 | Step 6: making and writing, with every refusal |
| 10 | Steps 7 to 9: remove, move, and a folder into itself |
| 4 | Steps 10 and 11: size and search |
| 4 | Two calls at once, or a change they ask for |

Write the walk and the move in full, since people get those wrong. The rest can be a name and a line of talk.

If time runs short, only speak about size and search. Keep the move into itself, since that's the case they're waiting for.

Then expect a push or two, such as two calls at once, links, or a restart halfway through a move. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with whole paths in one map, and took the path apart.

1. A text to bring back: one map, from path to text.
2. One file written four ways: a Path, cut into names once.
3. An empty folder with nowhere to go: each folder holds its own names.
4. Two kinds of thing in one folder: one type, and each answers for itself.
5. A path with nothing to lead it: a walk from the root, a name at a time.
6. A folder put over a file: look for every refusal, then change.
7. Four entries to remove: cut the one link they hang from.
8. A refused move that lost the branch: look, then cut and tie.
9. A folder moved into itself: compare the two paths, name by name.
10. Files at any depth: a folder asks what it holds.
11. Paths out of order: carry the path down, and sort at the end.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

First, two calls at once. The next five are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### Two calls at once {#two-callers}

A thread is one line of work in a program, and a program can run several at once. Say there's no `/home`. One thread makes `/home/a`, and another makes `/home/b`.

{{figure: home-race}}

In {{fig:home-race}}, both look for `home`, and both find nothing. So both make it. The second `home` replaces the first, and `/home/a` is lost, though its caller was told true.

Moves can do worse. One thread moves `/work` into `/work-old`, while another moves `/work-old` into `/work`. Each passes its own checks. If both look before either cuts, each folder ends up inside the other, and the root holds neither.

The look and the change must be one step that nobody can get between. Use a lock: something only one thread can hold, while the others wait. Put one lock on FileTree. Each call that FileSystem makes takes it first, and holds it to the end. Here's a short one.

```java
synchronized long size(String text) {
    Path path = Path.parse(text);
    Entry entry = path == null ? null : resolve(path);
    return entry == null ? -1 : entry.size();
}
```

```python
def size(self, text):
    with self.lock:  # threading.Lock(), made in __init__
        path = Path.parse(text)
        entry = None if path is None else self.resolve(path)
        return -1 if entry is None else entry.size()
```

The helpers inside, such as `resolve` and `folderAt`, don't take the lock again. A Python `Lock` can't be taken twice by one thread: the second try would wait for ever.

Size changes nothing, and it needs the lock too. Without it, size could run between a cut and a tie, and miss the whole branch.

The reference code after this story leaves the lock out on purpose. Its tests make one call at a time.

The price is that calls go one at a time. If most of them only read, use a read-write lock: many readers at once, or one writer alone. A lock on each folder lets more through. But a move then needs two of them, and two moves that take them in opposite orders wait for each other for ever.

### An entry that points at another path {#links}

"Users want links, an entry that points at another path, so reading the link reads what it points at. What changes?"

{{figure: twist-links}}

A link is a third kind of entry, and it holds a path. So it gets a class of its own, Link, next to File and Directory. Those two stay the same.

The walk changes too. When `resolve` meets a link, it starts again from the root with the path the link holds, and then takes the names that were left. A link can point at another link, or back at itself. So follow at most 40 or so, and then give nothing. `mkdir` steps down by itself, so it needs the same.

Remove and move act on the link itself, never on what it points at. They already do, since they walk only to the parent and then use the last name. The walk to that parent still follows links.

Size and search don't follow a link. Otherwise one file would count twice, and a link to a folder above would never end.

The inside check in `move` must change too.

Say `done` holds a folder `x`, and a link `/l` points at `/work/done/x`. Now move `/work` to `/l/w`. The target's first name is `l`, so our check lets it through. But `x` hangs below `work`, and we have the cycle again.

So compare folders, not names. Look at every folder from the root down to the one we'd tie into. After a link, those are the folders on the path it leads to. If one of them is the entry we're moving, refuse. Checking `x` alone isn't enough.

One thing to ask. Path drops a double dot as plain text, before any walk. After a link, that steps back from the link's own folder, not from the folder it points at. Agree which one they want.

### Who may read and write {#permissions}

"Every entry now has an owner and read and write rights, and every call says who is asking. Where does that go?"

{{figure: twist-permissions}}

The owner and the rights are data on Entry, so files and folders both have them. FileSystem passes the caller's name along with each call.

The checks go in FileTree. One sits in the walk: may this person pass through this folder? The other sits with the looks before a change. Path stays the same, and so does the shape of the tree.

Adding, removing and renaming change a folder, not the entry itself. So a move needs the right to write in both folders, the old one and the new one. Look at both with the other refusals, before the cut.

A refused read gives an empty text, just like a missing file. Ask whether callers must tell the two apart.

### Copy a whole branch {#copy}

"Add copy, which duplicates a file or a whole folder at a new path. How do you build it?"

{{figure: twist-copy}}

Ask the entry again. A file makes a new File with the same text. A folder makes a new Directory, and puts in a copy of each thing it holds.

FileTree looks for the same refusals as a move. Then it builds the whole copy, off to the side, and ties it in as the last act. So a caller never sees half a copy.

Should it refuse a copy into itself? A copy built to the side makes no cycle, because it's a new branch. But refusing is easier to explain, so ask. Path doesn't change.

A move changes one link, whatever the size of the branch. A copy visits every entry in it.

### Tell a program what changed {#watchers}

"A program wants to be told whenever anything changes inside a folder it is watching. What changes?"

{{figure: twist-watchers}}

Every change already goes through FileTree. So it keeps a list of who watches which path, and tells them after each change that worked. A refused call tells no one.

A Watcher is a type with one method, which takes the path that changed. The entries don't change, and neither does Path. Its `within` already says whether a changed path is inside a watched one.

A new text in `/work/plan.txt` reaches the watchers of `/work`, and of the root. A move reaches those above the old path and those above the new one. But a watcher of `/work/done` hears nothing when `/work` itself is moved or removed, so ask whether it should.

Call the watchers after you let go of the lock. A slow one would hold everyone up. And with our Python lock, one that calls back into the tree would wait for ever, for a lock we're still holding. The price is that two notices can arrive out of order, so number the changes while you hold the lock.

### Survive a restart, even halfway through a move {#restart}

"The tree must survive a restart. What if the machine stops halfway through a move?"

Today everything is in memory, so a restart loses it all. Keep a log, a file on disk that only grows. Write one record for each change, after the checks and before the change itself.

{{figure: twist-restart}}

After a restart, start from an empty tree and make every change in the log again, in order. A move is one record, so it's made whole or not at all. In {{fig:twist-restart}}, a stop before the record leaves the old tree. A stop after it gives the moved one, even though the caller never heard back.

The machine can also stop while it's writing a record. Give each record its length and a checksum, a short number worked out from its contents. If the last record doesn't match, drop it. Its change was never made, and no caller was told true.

So wait until the record has really reached the disk. That wait, on every change, is the main cost.

The log keeps growing. So save the whole tree now and then, with the number of the last record it includes. A restart loads that, and makes only the later changes.

### In a machine coding round {#coding-round}

You have about two hours, and the code has to run. Use one file for each job, named after it.

- The class the callers use: `solution.py`, or `FileSystem.java`.
- The walk, the refusals and the changes: `file_tree.py`, or `FileTree.java`.
- Files and folders: `entries.py`, or `Entry.java`, `File.java` and `Directory.java`.
- Reading a path: `paths.py`, or `Path.java`.

{{timeplan}}

Build Path first, and try it on the spellings from step 2, with one that has no slash at the front. Then write the entries, and then the tree.

Do move before size, since it has more ways to go wrong.

Write a small demo that runs Meera's story. Print the root's listing after each call, and put the refused move into `done` in it. The reviewer runs that first.

Then expect these.

- "Why a tree, and not one map?" Make an empty folder, as step 3 does, then count what a move would rewrite.
- "Why does Entry exist?" Show step 4's listing, which never asks for a kind.
- "How do you know a refused call changed nothing?" Write that test: list, call, list again.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last. The code in the steps is the finished version, so leave out what a later part adds.

**Files and folders** is steps 1 to 6. Each call costs one lookup for each name in the path, and a listing also sorts. These tests catch people:

- a path with no slash at the front, and the empty text
- a double dot at the root
- a file in the way of `mkdir`, with the tree listed afterwards
- writing over a folder, and into a folder that isn't there

**Move and remove** is steps 7 to 9. Both cost only their walks, whatever the size of the branch. These tests catch people:

- a target whose name is longer but isn't inside, such as `/ab` for `/a`
- a move onto itself, onto a taken name, and into its own folder
- a move that changes only the name
- removing the root

**Sizes and search** is steps 10 and 11. Both visit every entry below, and a search also sorts what it found. These tests catch people:

- -1 for nothing there, and 0 for an empty folder
- a search that starts at a file
- a match inside a match
- the order of found paths, when one name begins another
