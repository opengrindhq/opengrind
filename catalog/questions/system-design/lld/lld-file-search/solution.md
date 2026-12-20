## The question {#question}

Mia is tidying her laptop before a trip. She wants to list what's there, then search it: markdown files, plans, big files, photos. Design the classes of a file search that answers her.

A folder holds files and other folders, so the laptop is a tree with one folder at the top, written /. A path names an entry from the top, names joined by slashes: /work/plan.md is the file plan.md in the folder work. A file's extension is the part of its name after the last dot, such as md.

{{figure: laptop}}

{{fig:laptop}} shows the laptop when Mia is done. Look at /leo: it belongs to her brother Leo, and she can't open it. Sizes are in bytes. beach.JPG is 2,400,000, cat.png is 1,800,000 and raw/sunset.jpg is 6,000,000.

One problem to keep in mind. Mia wants her big photos: jpg or png, and 2,000,000 bytes or more. beach.JPG is in, cat.png is out, and sunset.jpg, two folders down, is in. Step 8 answers it.

Your code is checked by a fixed set of tests. They call one class, FileSearch, one call at a time, and compare each answer.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| How is a path written, and what exists at the start? | Names joined by /, starting with /. Only the empty root folder / exists. A path that is empty, lacks the leading /, ends in / or has an empty part, like //work, is not valid. |
| What is a file, and is there a real disk? | A name, its full path and a size in whole bytes, 0 or more. No disk: the tree is built by calls, in memory. Names are case sensitive. |
| When does an add fail? | When the path isn't valid or is /, its parent folder is missing, the parent holds that name already, or a size is below 0. A refused add changes nothing. |
| In what order do results come back? | Sorted by full path as plain text, character by character. Folders are never listed. |
| How does a caller say what to search for? | Define a condition under a name, by extension, part of the name, or a size range with both ends in, then search by that name. A name is used once and never changes. |
| What is an extension, and does case matter? | The text after the last dot, ignoring case, written without the dot; .bashrc and draft. have none. A name search reads the file's own name, ignoring case. |
| What if a folder can't be opened? | The search skips it and everything inside, and carries on. The caller can ask which closed folders a walk meets. |
| How big can it get, and can calls come at once? | A few dozen entries in the tests; the design is for a few thousand. The tests make one call at a time. |

A list is an ordered row of items. Nothing throws for arguments of the right types: a refused call answers false or an empty list. Conditions combine with AND, OR and NOT, to any depth. We call a defined condition a match.

The calls the tests make, written the Python way (Java says addDir), are each built in the step that needs it.

| Call | Takes | Returns; when refused |
|---|---|---|
| add_dir; add_file | a path; a path and a size | true; false |
| files_under; search | a root; a root and a match's name | the files below, sorted; an empty list |
| define_extension, define_name, define_size | a name, and an extension, a text or two sizes | true; false |
| define_and, define_or; define_not | a name, and two names; one name | true; false |
| set_readable; unreadable_under | a folder and a flag; a root | true; the closed folders a walk meets |

The reference is our working solution, which we ran to get every value. Side run: we ran a changed copy of the code, and say what changed. Code is shown in Python and Java. The reference has no lock, no disk and no clock.

Not now: renaming, moving or deleting; contents, dates and owners; links. A restart loses everything. Go deeper says where dates, links and two calls at once go.

## Step 1: Let each folder keep its files and folders by name {#two-maps}

Mia makes /work, then adds /work/plan.md, /notes.txt and /work.md. Listing /work must give /work/plan.md and not /work.md.

> Know first: A class is a kind of object, such as Folder, with its own data, its fields, and its own actions, its methods. A map is a lookup from a key to a value, such as from a name to the entry with it. A class diagram draws each class as a box, with lines for which class holds which.

> Think first: Mia adds /work.md beside the folder /work. If each folder keeps one map of its files and one of its folders, which map of / holds /work.md, and why?

The laptop is a tree, so we build one. A Folder keeps two maps, each from a name to the entry with it: one for its files, one for its folders.

{{code: Folder}}

Its readable line arrives in step 10.

A FileEntry is one file: its name, full path and size. Each entry keeps its full path, worked out once from its parent's, because every answer is a list of full paths.

{{code: FileTree.childPath}}

A FileTree owns the root folder / and adds by path: it walks down by name to the parent, then puts a new entry in one of its maps.

{{figure: two-shapes}}

{{fig:two-shapes}} sets one flat map of every path beside folders that keep their own. Look at the middle strip, a side run with /work2 added: the paths starting /work include /work.md and /work2/todo.txt.

In the folders, /work.md sits in the files map of /, and work in its folders map. Listing /work opens one folder by name, and /work.md isn't in it.

| Option | Verdict |
|---|---|
| One map from every full path to its size | Works at a cost: every listing scans every path, and a missing parent is found by cutting strings |
| One parent type for files and folders, with one list of children | Works at a cost: nothing yet treats the two alike, and a search would also test folders |
| A folder with a map of files and a map of folders, by name | Our pick |

The tests call FileSearch. It passes every call to the tree and holds no rule; it only turns "nothing" into each call's answer. That's a **facade**: a small class in front that passes calls on, so the classes behind it can change.

So far: /notes.txt, /work.md and /work/plan.md. files_under / gives all three; files_under /work gives /work/plan.md.

This is the class diagram. It grows with each step.

{{figure: map@two-maps}}

The cost: every entry repeats its parent's path, fine for a few thousand entries; Go deeper looks at a very deep chain. Next, Mia adds /work/old/archive.tar.gz before she has made /work/old.

## Step 2: Check the whole path before making anything {#look-first}

Mia adds /work/old/archive.tar.gz at 900,000 bytes, but /work/old doesn't exist. The add must answer false and leave no /work/old behind. A taken name, a file on the way and a size below 0 must be refused the same way.

> Think first: Mia adds /work/plan.md/x, where plan.md is a file. Which check turns it away, and what has been made by then?

An add first reads the path into its names with parts, a plain function in Python, which refuses a path that isn't valid. / has no names.

```java
private static List<String> parts(String path) {
    if (path.equals("/")) {
        return new ArrayList<>();
    }
    if (!path.startsWith("/") || path.endsWith("/")) {
        return null;
    }
    List<String> names = Arrays.asList(path.substring(1).split("/", -1));
    for (String name : names) {
        if (name.isEmpty()) {
            return null;
        }
    }
    return names;
}
```

```python
def parts(path):
    if path == "/":
        return []
    if not path.startswith("/") or path.endswith("/"):
        return None
    names = path[1:].split("/")
    return None if "" in names else names
```

Then freeSlot walks down from the root through folders only, a name at a time, to the parent. A missing folder stops it, and so does a file on the way, since it looks only in the folders map. Last, it refuses a name the parent already holds, as a file or a folder.

{{code: FileTree.freeSlot}}

Only when every check has passed does add_file make one entry. add_dir is the same, with a Folder.

{{code: FileTree.addFile}}

A refusal returns before the only change, so there is nothing to undo, one call at a time.

{{figure: bad-adds}}

{{fig:bad-adds}} lists five of Mia's refused adds. Look at the third row: plan.md is in the files map of /work, so the walk down finds no folder of that name, and nothing has been made.

Adding /work/plan.md again, as a file or a folder, is refused too. Then add_dir /work/old and the archive both answer true.

| Option | Verdict |
|---|---|
| Make any missing folders on the way | Breaks: we were told a missing parent answers false, and Mia would find a /work/old she never made |
| Make the entry, then check, and take it out if a check fails | Works at a cost: every check after the change needs its own undo, and one that forgets leaves half an add |
| Find the parent and check the name, then make one entry | Our pick |

In the diagram, FileTree gains parts and freeSlot.

{{figure: map@look-first}}

The cost: each add walks down from the root, one folder per name. Now Mia wants to list /work, and the archive is two folders down.

## Step 3: Walk with a list of folders still to visit {#walk}

Mia adds /work/Plan-old.TXT at 3,500 bytes and /work/budget.xlsx at 52,000. files_under /work must find every file at any depth, /work/old/archive.tar.gz too, even in a chain a thousand folders deep.

> Think first: Mia's tree has /work and /work/old. Follow files_under /work. What is on the list after each folder is taken?

The plainest walk is recursion, a method that calls itself: list this folder's files, then call yourself on each folder inside. Every unfinished call takes room on the call stack, the memory a language keeps for calls still running. A chain of folders makes one call per level, all at once.

Python lets {{py_depth_limit}} run at once by default. A chain is folders each inside the last, like /a/a/a. A side run of that walk on a chain of that many folders raised RecursionError; at 900 it passed. Java lasts some thousands deeper, depending on the machine. The tests go only about ten deep, but an interviewer always asks.

So the walk keeps its own list of folders still to visit, starting with the root of the search. It takes the last folder off, keeps the paths of its files, and puts its folders on. When the list is empty, every folder below the root has been visited once.

That list is a **stack**: a pile where the last thing put on is the first taken off. The walk never calls itself, so depth never reaches the call stack. Here is its loop alone, without the lines later steps add:

```java
Deque<Folder> pending = new ArrayDeque<>();
pending.push(start);
while (!pending.isEmpty()) {
    Folder folder = pending.pop();
    for (FileEntry file : folder.files.values()) {
        found.add(file.path);
    }
    for (Folder child : folder.folders.values()) {
        pending.push(child);
    }
}
```

```python
pending = [start]
while pending:
    folder = pending.pop()
    found.extend(f.path for f in folder.files.values())
    pending.extend(folder.folders.values())
```

The walk starts from folderAt, the same walk down by name as an add. A root that is no folder gives an empty list.

{{figure: walk-frames}}

{{fig:walk-frames}} follows files_under /work. Look at the middle strip: taking /work keeps its three files and puts /work/old on the list. Taking /work/old keeps the archive, and the list is empty.

The files come back in the order met: /work/plan.md, /work/Plan-old.TXT, /work/budget.xlsx, /work/old/archive.tar.gz. /nowhere and /work/plan.md, a file, give an empty list. On the chain that broke recursion, this walk finds the file at the bottom.

Taking the first folder off the list, not the last, visits every folder just the same, a level at a time. Either is fine here.

In the diagram, FileTree gains folderAt and walk, and FileSearch filesUnder.

{{figure: map@walk}}

The cost: in a wide tree the list holds many folders at once. And Python's walk met plan.md before Plan-old.TXT, while Java's, on the same files, meets them the other way round.

## Step 4: Sort the full paths once, at the end {#sort-once}

The same six files come back in three orders: Python's walk, Java's walk, and Python's with the files added in reverse. The tests want one.

> Think first: Mia's /work.md and /work/plan.md both start with /work. Which comes first, and what decides it?

So far: six files, in /, /work and /work/old.

The order a walk meets files depends on its maps. Python's keep the order of adding. Java's keep an order of their own that looks random, and Java promises nothing about it. So the walk sorts the paths once, after the last folder, as plain text.

```java
Collections.sort(found);
return found;
```

```python
return sorted(found)
```

That is **lexicographic order**: the order of a dictionary, compared character by character on character codes. After /work, a dot comes before a slash, so /work.md comes before everything in /work:

```text
/work.md        next is '.', code 46
/work/plan.md   next is '/', code 47
```

A capital comes before a small letter, so Plan-old.TXT comes before budget.xlsx.

{{figure: orders}}

{{fig:orders}} sets side runs of the walk without its sort side by side, in Python and in a Java copy. Look at the first two rows: the walks disagree. A third run, with the files added in reverse, gave a third order.

Sorted, all three give /notes.txt, /work.md, /work/Plan-old.TXT, /work/budget.xlsx, /work/old/archive.tar.gz, /work/plan.md.

Sorting each folder's entries by name instead is the trap. In /, the folder work sorts before the file work.md, so a walk in name order lists everything in /work, /work/plan.md too, before /work.md. Only the full path puts the dot before the slash.

| Option | Verdict |
|---|---|
| Return the paths in the order the walk finds them | Breaks: three runs, three orders, for the same six files |
| Keep each folder's entries sorted by name, and walk in that order | Breaks: the folder work sorts before the file work.md, so /work/plan.md comes out before /work.md |
| Sort ignoring case, as a person would | Breaks: the tests ask for plain text, and ignoring case puts budget.xlsx before Plan-old.TXT |
| Sort the full paths once, at the end | Our pick |

Both languages compare character codes, so they agree on the plain letters the story uses.

In the diagram, FileTree's walk now sorts once.

{{figure: map@sort-once}}

The cost: every listing sorts every path it found, even when the caller wants a few. Go deeper says when the walk could stop early. And Mia now wants only her markdown files, while the walk keeps every file it meets.

## Step 5: Hand the walk one question about one file {#one-question}

Mia defines md, files whose extension is md, then searches / with it. Tomorrow she will want names and sizes too. Where does the question "is this file wanted?" live?

> Think first: The walk gets a match it knows nothing about. What does it ask, how often, and what does files_under hand it?

The question gets an object of its own: a match, with one method that takes one file and answers yes or no. In Java it is an interface, Criterion: a list of methods a class must have, here only matches. Python needs no class: any object with that method will do.

```java
interface Criterion {
    boolean matches(FileEntry file);
}
```

```python
"""No class: any object with a matches(file) method is a match."""
```

ExtensionIs compares the file's extension, which the file works out in lower case (step 6), with its own.

{{code: ExtensionIs}}

The walk keeps a file's path only when the match it was handed says yes, and never learns what the match checks. That's the **Strategy pattern**: the part that decides, such as extension today and size tomorrow, is handed in, and can be swapped without touching the code that uses it.

{{figure: one-file-each}}

{{fig:one-file-each}} follows search /work with md. Look at message 2: the match says yes for plan.md, and the walk keeps its path.

files_under hands the walk AnyFile, a match that says yes to every file, so there is still one walk.

{{code: AnyFile}}

A CriteriaBook, the book, keeps each match under its name in one map. define_extension makes an ExtensionIs and stores it. Its lowering and refusals come in steps 6 and 7.

{{code: CriteriaBook.defineExtension}}

{{code: CriteriaBook.get}}

FileSearch's search asks the book, then hands the match to the tree. An unknown name gives an empty list.

{{code: FileSearch.search}}

define_extension md, md answers true. search /, md gives /work.md and /work/plan.md, and search /work, md gives /work/plan.md. /nowhere, and pdf, never defined, each give an empty list.

| Option | Verdict |
|---|---|
| A search method for each kind, each with its own walk | Works at a cost: the walk is copied into every method, and a fix must be made in each |
| One search method with a parameter for every kind and a flag for AND or OR | Breaks: we were told conditions nest to any depth, and flags can't say a match inside a match |
| A one-method match handed to the walk | Our pick |

The diagram adds Criterion, ExtensionIs, AnyFile and CriteriaBook.

{{figure: map@one-question}}

The cost: a call through a match for every file met. Next Mia copies in her photos. Her camera writes JPG in capitals, and a hidden file, .bashrc, sits in /.

## Step 6: Let the file work out its own extension {#extension}

Mia adds /photos and /photos/raw, then /photos/beach.JPG, /photos/cat.png, /photos/draft. at 10 bytes, /photos/raw/sunset.jpg and /.bashrc at 300. A search for jpg must find beach.JPG, and .bashrc and draft. must have no extension.

> Think first: What is the extension of .bashrc, of draft. and of archive.tar.gz, and which class works it out?

So far: six files; the book holds the name md.

A file's extension is the text after its last dot, in lower case. A dot at the very start, as in .bashrc, marks a hidden file, not an extension. A dot at the very end leaves nothing after it.

{{code: FileEntry.extension}}

The rule lives on FileEntry, the class that holds the name, so any match that needs an extension asks the file. The book lowers the caller's extension once, when it is defined, so case is ignored on both sides.

{{figure: names-dots}}

{{fig:names-dots}} takes six of Mia's names. Look at the last two rows: a dot at the start or at the end leaves no extension. archive.tar.gz has gz, since only the last dot counts.

| Call | Returns |
|---|---|
| define_extension jpg, jpg; search / | true; /photos/beach.JPG, /photos/raw/sunset.jpg |
| gz, gz; search / | true; /work/old/archive.tar.gz |
| targz, tar.gz; dotjpg, .jpg; each searched | true each; an empty list each |
| an empty extension; files_under / | false; eleven files, /.bashrc first (a dot sorts first) |

| Option | Verdict |
|---|---|
| The text after the first dot | Breaks: archive.tar.gz would have tar.gz, and a search for gz would miss it |
| The text after the last dot, as written | Breaks: .bashrc would have bashrc, and beach.JPG would not match jpg |
| After the last dot, not at the start or the end, in lower case | Our pick |

Now there are eleven files: three each in /, /work and /photos, and one each in /work/old and /photos/raw. Leo's three come in step 10.

In the diagram, FileEntry gains extension.

{{figure: map@extension}}

The cost: a define with a dot in it, such as tar.gz, is accepted and can never match, since an extension never holds a dot. The caller is told to write none, so the reference doesn't check. Mia now wants her plans, and her biggest files.

## Step 7: Add a kind of match as one new class {#more-kinds}

Mia wants files with plan in their name, written PLAN or Plan, and files from 2,000,000 bytes up. She tries to define plans twice, and to call a size range jpg, a name already taken.

> Think first: Mia adds a match by size. Which classes change, which don't, and why is a size range called jpg refused?

So far: eleven files; the book holds the names md, jpg, gz, targz and dotjpg.

Each new kind is one new class with the same one method. NameContains looks for its text in the file's own name, ignoring case; folders on the way don't count.

{{code: NameContains}}

SizeBetween keeps two sizes and takes both ends.

{{code: SizeBetween}}

Neither the walk nor any other match changes. That's the **open-closed principle**: open to a new kind, closed to edits of what already works.

The book keeps every kind in one map, so one name means one match. Each define first refuses its own bad arguments: an empty text, a range below 0, or one that ends before it starts. define_name is like define_extension, with the text lowered.

{{code: CriteriaBook.defineSize}}

Then store refuses an empty name, and a name already used by any kind. So a defined match never changes, one call at a time.

{{code: CriteriaBook.store}}

| Call | Returns |
|---|---|
| define_name plans, PLAN; search / | true; /work/Plan-old.TXT, /work/plan.md |
| define_name work, work; search / | true; /work.md only, since folders on the way don't count |
| define_size big, 2,000,000 to 100,000,000; search / | true; /photos/beach.JPG, /photos/raw/sunset.jpg |
| plans again; a size range called jpg; an empty name or text; 10 to 5; -1 to 5 | false each |
| define_size Big, 0 to 300; search / | true, a different name; /.bashrc, /photos/draft. |

{{figure: two-more-kinds}}

{{fig:two-more-kinds}} shows what the two kinds touch. Look at the strip that gains a define: the API has a define call per kind.

| Option | Verdict |
|---|---|
| A map of matches for each kind | Breaks: a size range could then be called jpg, and search jpg would not know which one |
| Let a second define replace the first | Breaks: we were told a name never changes |
| One map for every kind, refusing a name already used | Our pick |

The diagram adds NameContains and SizeBetween.

{{figure: map@more-kinds}}

The cost: a new kind still needs a define on the book and on FileSearch. And each match answers one question, while Mia wants photos that are big.

## Step 8: Let a match hold two matches {#both}

Mia wants photo, files that are jpg or png, and then big-photo, photos that are big. Each asks two matches about one file, and big-photo holds a match that is itself made of two.

> Think first: big-photo holds photo and big. Follow it on cat.png. Which matches are asked, and what does each answer?

So far: eleven files; the book holds nine names: md, jpg, gz, targz, dotjpg, plans, work, big and Big.

An AND match holds two matches and says yes when both do; an OR says yes when either does. Each is a match itself, with the same one method. So it can hold another AND or OR, to any depth.

{{code: AndCriterion}}

OrCriterion is the same, with or. The AND asks its second match only when the first says yes, as Java's && and Python's and do. That's the **Composite pattern**: a whole made of parts answers the same calls as one part.

define_and looks both names up once, when it is defined, and refuses if either is missing; store refuses a taken name.

{{code: CriteriaBook.defineAnd}}

A name never changes, so looking names up at every file would give the same answers. Holding the matches means no lookup per file, and a match needs only the file. One match can sit inside many, even twice in one AND.

{{figure: big-photo-asked}}

{{fig:big-photo-asked}} asks big-photo about three files, its parts in the order asked. Look at not asked: beach.JPG is jpg, so the OR never asks png, and notes.txt fails photo, so the AND never asks big. cat.png is png at 1,800,000 bytes: photo says yes, big says no.

| Call | Returns |
|---|---|
| define_extension png; define_or photo, jpg, png; search / | true; true; /photos/beach.JPG, /photos/cat.png, /photos/raw/sunset.jpg |
| define_and big-photo, photo, big; search / | true; /photos/beach.JPG, /photos/raw/sunset.jpg |
| big-pdf over pdf, never defined; photo again; an empty name | false each |
| jpg-jpg, jpg AND jpg; search / | true; the same two jpg files |

| Option | Verdict |
|---|---|
| Flags on one search method: an extension, a size, and AND or OR | Breaks: big-photo is an AND that holds an OR, and flags can't say a match inside a match |
| Hold the two names, and look them up in the book for every file | Works at a cost: the same answers, but lookups for every file at every level, and a match that needs the book |
| Hold the two matches themselves | Our pick |

The diagram adds AndCriterion and OrCriterion.

{{figure: map@both}}

The cost: a deep match asks many parts about every file; the order of an AND's parts changes how much is asked, never the answer. And no match can say no where another says yes, while Mia wants everything that isn't text.

## Step 9: Turn a match around, and test files only {#turn-around}

Mia defines txt, then not-txt, everything that isn't a text file. The list must hold files only. And she asks whether NOT of md-plan, md AND plans, is the same as not md and not plans.

> Think first: /work.md is md but has no plan in its name. Is it in NOT of md-plan, and in not-md AND not-plans?

So far: eleven files; the book holds thirteen names, with png, photo, big-photo and jpg-jpg added.

A NOT match holds one match and answers the opposite. It is a match too, so it nests like the others.

{{code: NotCriterion}}

{{code: CriteriaBook.defineNot}}

Only files are ever asked, so a folder can't appear in a result, however a match is turned around.

{{figure: not-txt-runs}}

{{fig:not-txt-runs}} runs not-txt twice. Look at the lower strip, a side run that also asks the match about each folder as if it were a file. No folder is a txt file, so all four join the list. The reference lists eleven files minus the two txt ones: nine.

Now md-plan, md AND plans, holds only /work/plan.md, and its NOT the other ten of the eleven. not-md AND not-plans holds eight: eleven minus plan.md, work.md and Plan-old.TXT.

{{figure: md-plan-grid}}

{{fig:md-plan-grid}} puts four files against both. Look at work.md and Plan-old.TXT: each fails one part of md-plan, so it is in the NOT and out of the AND of NOTs.

That's **De Morgan's laws**: turning an AND around gives an OR of the turned parts, and turning an OR around gives an AND. As a formula, `NOT (a AND b) = (NOT a) OR (NOT b)`. Mia's files show it isn't `(NOT a) AND (NOT b)`: ten files against eight. Turning a match around twice gives it back: not-not-txt finds /notes.txt and /work/Plan-old.TXT, as txt does. A NOT of pdf, never defined, is refused.

| Option | Verdict |
|---|---|
| Ask the match about every entry, files and folders | Breaks: not-txt then lists /photos, /photos/raw, /work and /work/old |
| Push the NOT into its parts when it is defined | Works at a cost: the same answers, but the NOT must know every kind it may hold, and a new kind edits it |
| A NOT that holds one match, asked about files only | Our pick |

The diagram adds NotCriterion.

{{figure: map@turn-around}}

The cost: a NOT over a narrow match lists almost everything, and the walk sorts it all. And Leo keeps a folder that Mia can't open; a search that meets it must not fail.

## Step 10: Skip a folder that can't be opened {#closed-folder}

Leo's folder /leo is marked so it can't be opened. A search must carry on without it, and Mia wants to know which folders were skipped.

> Think first: Leo's /leo can't be opened and /leo/games is inside it. What do files_under / and files_under /leo/games give, and why?

So far: eleven files; the book holds 21 names. Mia adds /leo and /leo/games, then /leo/diary.txt and /leo/games/chess.exe.

Whether a folder can be opened is a flag on the Folder, readable, true at the start. set_readable changes it, and answers false for a file, a missing path or no change.

{{code: FileTree.setReadable}}

The two loops that visit folders check the flag. When the walk takes a closed folder off its list, it skips the folder and everything inside, and goes on. Nothing throws, so the rest of the tree is still searched.

Here is the whole walk.

{{code: FileTree.walk}}

unreadable_under walks the same way, but keeps the closed folders it reaches, sorted.

{{code: FileTree.unreadableUnder}}

Only folders a walk reaches count. The root of the search is checked; a closed folder above it is not, since folderAt never reads the flag. So files_under /leo/games works while /leo is closed. Adding under a closed folder still works.

{{figure: leo-walk}}

{{fig:leo-walk}} follows files_under / with /leo closed. Look at the /leo row: the walk finds it closed and puts none of its folders on the list, so /leo/games is never reached.

| Call | Returns |
|---|---|
| set_readable /leo, false; again; on /leo/diary.txt; on /nowhere | true; false; false; false |
| add_file /leo/games/go.exe, 50,000 | true: adding still works |
| files_under /; unreadable_under / | the same eleven files; /leo |
| files_under /leo; files_under /leo/games | an empty list; chess.exe and go.exe, since the walk starts inside |
| /leo/games open, /photos/raw closed: search /, big-photo; unreadable_under / | /photos/beach.JPG; /leo, /photos/raw |

Mia opens /photos/raw and /leo again, and files_under /leo lists three files: fourteen on the laptop.

| Option | Verdict |
|---|---|
| Throw when the walk meets a closed folder | Breaks: nothing throws, and one closed folder would hide every other file |
| Let each match check whether the file's folder can be opened | Breaks: a match sees one file and nothing of the tree, and every kind would copy the check |
| A flag on the folder, checked where each loop takes it off its list | Our pick |

In the diagram, Folder gains readable, and FileTree setReadable and unreadableUnder.

{{figure: map@closed-folder}}

The cost: unreadable_under repeats the walk's loop, so a change to how folders are visited, such as links, is made in both. Every stage is done.

## The final design {#final}

{{figure: map}}

Read it from the top. FileSearch passes calls on. FileTree adds by path, walks with its own list and sorts once. Every match answers one question about one file, and the book keeps them by name.

{{figure: big-photos}}

{{fig:big-photos}} is Mia's search for big photos on the finished laptop: 14 files in 7 folders including /, all open, and 21 names in the book. Look at messages 5 and 6: photo is asked about all 14 files, big only about the three photo lets through. The extension matches are asked 14 + (14 - 2) = 26 times: jpg for each file, and png for all but beach.JPG and sunset.jpg.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: paths, what an add refuses, the order of results, closed folders |
| 10 | Steps 1 to 4: the tree, checks before an add, the walk's own list, one sort |
| 10 | Steps 5 to 7: a match handed to the walk, the file's extension, two more kinds |
| 10 | Steps 8 and 9: AND, OR and NOT, and why folders never appear |
| 5 | Step 10: closed folders |
| 5 | A change from Go deeper: a date, a deep chain, or links |

Write freeSlot, the walk and one combined match in full. If time runs short, trace big-photo on cat.png.

What each level should show:

{{levels}}

## Recap {#recap}

Each thing Mia asked for broke the design once.

1. /work.md beside /work: two maps by name.
2. The archive too early: check, then make one entry.
3. A file two folders down: the walk's own list.
4. Three orders: one sort at the end.
5. Markdown files: one question, handed to the walk.
6. JPG and .bashrc: the file's own extension.
7. Plans and big files: one new class a kind.
8. Big photos: a match of two matches.
9. Not text: a match turned around, files only.
10. Leo's folder: a flag the walk checks.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Two calls at once {#two-at-once}

The tests make one call at a time, so the reference has no lock. A side run in Python that added a file to /work while a loop went over its files raised RuntimeError: dictionary changed size during iteration.

{{figure: two-at-once}}

{{fig:two-at-once}} runs two defines of big as the halves of store, both checks first. Both find big free, both are told true, and the second range is kept.

The fix is one read-write lock on FileSearch: searches run together, adds and defines alone. Python's standard library has a plain Lock only, so there every call takes it.

```java
private final ReentrantReadWriteLock lock = new ReentrantReadWriteLock();

public List<String> search(String root, String criterion) {
    lock.readLock().lock();
    try {
        Criterion found = book.get(criterion);
        return found == null ? new ArrayList<>() : tree.walk(root, found);
    } finally {
        lock.readLock().unlock();
    }
}
```

```python
def search(self, root, criterion):
    with self.lock:
        found = self.book.get(criterion)
        return [] if found is None else self.tree.walk(root, found)
```

In Python, self.lock is a threading.Lock. A thread that takes it twice waits for ever, so no public method may call another.

### Searching by the date a file changed {#modified-date}

"Callers also want to search by the date a file last changed. How would you add it?"

{{figure: date-twist}}

Look at the changed strip. FileEntry gains a modified time, a whole number given in the call, never read from a clock, so add_file gains it; a second add call keeps old callers working. A new ModifiedBetween class answers the question, and the book and FileSearch gain one define each. The walk, Folder and every other match stay as they are.

### A chain of folders a hundred thousand deep {#deep-tree}

"A tree can be very deep. What do you do?"

The walk survives any depth; the tree doesn't. Every entry keeps its full path, so for one-letter names the folder k down keeps 2 times k characters. A chain of {{deep_chain}} keeps {{chain_path_chars}} of paths.

{{figure: chain}}

Java, given the tests' 256 MB, ran out of heap while building that chain. The fix in {{fig:chain}}: each entry keeps its name and a link to its parent, and a path is built only for a file that is kept. Each add still walks down from the root.

### A folder that points back up the tree {#links}

"Some folders are shortcuts that point back up the tree. How do you avoid walking forever?"

{{figure: loop-back}}

For example, a link in /work/old leads back to /work. A link is a new kind of entry in a folder. Both loops keep a set of folders already visited and skip one seen twice, so each file is listed once. The matches stay as they are.

### Only the first ten matches {#first-matches}

"Callers want only the first ten matches, and the tree is huge. What changes?"

The simple answer collects, sorts and cuts. Stopping early needs files met in full path order.

{{figure: first-few}}

{{fig:first-few}} is a side run taking each folder's entries in name order. Look at the seventh row: /work/Plan-old.TXT where the seventh path is /work.md. To stop early, the walk must take a folder's files and folders in one mixed order, with a folder's key its name plus "/", so work/ sorts after work.md. The reference takes all of a folder's files before its folders. With that order the walk could stop after ten. Or keep the ten smallest paths in a heap, a structure that finds its largest item quickly, so it can be dropped.

### On a real disk {#real-disk}

The tree reads the operating system's folders. A folder that can't be opened is an error, caught where each loop opens a folder and kept for unreadable_under. A file can vanish between listing and reading its size. The matches don't change.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write working code, in about two hours. Write a Java file for each class. In Python, keep the matches and the book in `criteria.py`, beside `tree.py` and `solution.py`.

{{timeplan}}

Get the tree, the walk and the sort right first, then one kind and the book, then AND, OR and NOT, and closed folders last.

### In an implementation round {#stage-by-stage}

The tree is steps 1 to 4, one condition 5 to 7, AND, OR and NOT 8 and 9, closed folders 10. The tests that catch people: /work.md before /work/plan.md, .bashrc's extension, a name taken by another kind, NOT of an AND, and a search from inside a closed folder.
