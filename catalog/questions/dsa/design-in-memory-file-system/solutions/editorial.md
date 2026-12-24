## Store every full path

A path names a file, but it also says which folders the file sits in. The calls need both: a read wants one file, a listing wants everything inside one folder.

The simplest store ignores the second part. Keep a set of every folder's full path, and a map from each file's full path to its text. Reading a file is one lookup, and so is finding the text a write adds to.

A listing is the hard call, because nothing says what sits inside a folder. So `ls` reads every stored path. A path sits directly inside `/home` if it starts with `/home/` and the rest has no slash. The picture below shows the last listing of the fourth example.

<figure data-figure="scan"></figure>

It is correct, because no path is skipped. The slash at the end of `/home/` matters. Without it, a listing of `/ab` also finds `/abc`, as the `same-prefix-names` test shows.

Every listing costs a read of the whole store. One `mkdir` can add 50 folders, so the 300 calls allowed here can store thousands of paths. That is still quick enough to pass. A real file system with millions of files could not work this way.

## Keep each folder's contents with it

The scan is slow because the store forgets which folder holds what. So let each folder keep its own contents: its child folders by name, and its files by name with their text. A hash map, a store that finds a value by its key in one step on average, does both.

The folders now form a tree with `/` at the top. A path is a walk from the root, one lookup for each name.

`mkdir` takes that walk and makes each folder it finds missing. In the picture below, watch the second call. It finds `home` already there, and makes only `art`.

<figure data-figure="walk"></figure>

The other calls take the same walk and do their work where it ends:

- A write stops at the folder that holds the file, and adds `content` to the end of its text.
- A read stops there too, and returns the text.
- `ls` first checks whether the last name is a file. If so, the answer is that one name. If not, it steps into the folder and sorts the names inside.

The picture below runs the whole test. Watch the last call: it finds all three names in `home` itself.

<figure data-figure="calls"></figure>

### Why it is correct

Two entries in one folder never share a name, so each path leads to one place only. Every folder or file is kept in the folder that holds it. So a folder's own contents are exactly what a listing must return.

Three slips break it:

- Making only the last folder of a path. After `mkdir /a/b/c`, the folder `/a` must hold `b`. The `deep-chain` test catches this.
- Replacing a file's text instead of adding to it. The `append-three-times` test catches this.
- Returning names in the order they were made. The `unsorted-make-order` test catches this.

### Cost

A walk costs O(L) time on average, where L is the length of the path. `ls` on a folder with k names adds O(k log k) to sort them. A read or a write may also copy the file's text, so it takes time in step with that text. No call depends on how much is stored elsewhere.

Space is one entry for each folder and file, plus the text. The first approach stores the full path of every folder, so `/home` is written again in each path below it. Here each name is stored once, in its own folder.
