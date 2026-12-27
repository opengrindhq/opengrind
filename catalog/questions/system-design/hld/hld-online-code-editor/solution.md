## The question {#question}

Mia and Ravi are writing a small program together, each on their own laptop. Both have the project open in a browser. Either of them can type at any time, and either can press Run. Design the service behind it.

{{figure: question}}

Their project is called Word count. It has two files, and it's one short: it counts the spaces, so it prints 5 for six words.

```text
main.py
from words import count
n = count("to be or not to be")
print(n)

words.py
def count(text):
    return text.count(" ")
```

At the same moment, both of them change the last line of `main.py`. Mia adds a label, and Ravi adds the missing 1. {{fig:same-line}} shows the line, with the position of each character under it.

{{figure: same-line@typed}}

Here's a problem to keep in mind. What should that line print, and how do both screens come to show it? We'll follow the line from two keyboards to both screens.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What kind of programs do people run? | Ones that finish, in {{run_limit_s}} at most. Web servers and terminals can come later. |
| Can two people type in the same line at once? | Yes. Nobody's typing may be thrown away, and every screen must end the same. |
| How many people share a project? | Two or three is usual. Allow fifty. |
| Who does a project belong to? | One account. That's a person, or a class or company with thousands of people and projects. |
| Who sees the output of a run? | Everyone who has the project open, as it prints. |
| Do files that a program writes go back into the project? | Not for now. A program works on a copy. |

So people type together and see it live. Files stay safe when a tab closes, or when one of our servers dies. Code runs on demand, and everyone sees what it prints. And no program can reach the editor, our machines or other people's work.

It must be quick too. Your own typing shows at once, and other people's within a fraction of a second. On an ordinary day, a project opens within {{first_output_s}}, and so does a run's first output, for 95 in 100. And one busy account never makes the others wait long.

We're not building sign-up, invitations, debugging or code suggestions. When a browser connects, we check that the person is a member of the project.

## The numbers that matter {#numbers}

Four numbers decide the design. All are assumptions to agree on with the interviewer.

- {{people_online}} have a project open at once. That's too many connections for one server.
- {{running_at_once}} run at once, if each person presses Run every two minutes and a program lasts {{run_avg_s}}.
- A safe place to run a stranger's code takes {{cold_start_s}} to start. We promised output sooner than that.
- An online class can press Run together: {{class_burst}} in one moment, more than we'll have room for.

{{all-numbers}}

## Step 1: Type together and run, on one server {#one-server}

Mia and Ravi have `main.py` open. Each must see the other's typing, and either may press Run. Start with the simplest design.

> Think first: Two people have the same file open. What is the least we can send so each sees the other type?

One server does everything. It holds the project's files in memory. Each browser keeps a **WebSocket** open to it: a connection that stays open, so either side can send at any time.

A browser shows its own typing at once, and sends each small change.

```json
{"file": "main.py", "at": 7, "insert": "+1"}
```

The server makes the same change to its copy, and passes it to the other browser. Sending the whole file would lose work: Ravi's older copy, arriving after Mia's, would wipe out what she had just typed.

Every few seconds, the server saves the files to its own disk. On Run, it starts the program right there, and sends back what it prints.

This works while Mia and Ravi take turns. But the live text, the only saved copy and the running programs all sit on one machine. Most of the story pulls those three apart. First, though, the two of them are about to type in one line at the same moment.

## Step 2: Combine two edits to one line {#merge}

Both screens show `print(n)`. Mia puts her label in at 6 while Ravi puts `+1` in at 7.

{{figure: same-line@by-position}}

When Ravi's edit reaches Mia, her label has already moved everything along. On her screen, 7 is now inside the label, so the `+1` lands there. Her line prints `+1n = 5`, and Ravi's prints `n = 6`. Neither screen shows an error.

> Think first: Mia's edit moved the n. How can Ravi's edit still find its place on her screen?

Stop naming places by number. A position means something only in the text it was counted in.

Instead, give every character an id that never changes: who typed it, and that person's own count. The `n` is M7, the seventh character Mia typed, whatever is typed around it later. An edit then names its neighbours.

```json
{"file": "main.py", "after": "M7", "before": "M8", "id": "R1", "insert": "+1"}
```

"After M7" stays true on every screen, in whichever order the two edits arrive. Mia's screen finds M7 and puts the `+1` behind it. Ravi's screen finds M6 and M7, and puts the label between them. Cursors are sent the same way.

{{figure: named-line}}

Both now read `print("n =", n+1)`, which prints `n = 6`. That's the problem from the start, solved for the text.

Three small rules complete it. If two people type in the same gap, every screen orders them the same way, using the ids. A deleted character is only marked and hidden, because someone else's edit may still name it. And an edit that arrives before the neighbour it names is held until the neighbour comes.

Text kept this way is a **CRDT**: data that several copies can change separately and still end up the same. And an edit that arrives twice changes nothing the second time, because its ids are already there. Later steps lean on that.

| Option | Verdict |
|---|---|
| Lock a line while someone types in it | Breaks: only one of them can type, and we were asked for both |
| The server puts edits in order and shifts the positions of late ones (operational transform) | Works at a cost: sound and widely used, but only that one server's history can place an edit, so a crash or a long gap takes more care |
| Give every character an id that never changes | Our pick |

The cost is an id on every character, and a mark for each deleted one. Characters typed in one go share a record, which keeps this small. And a merge promises the same text, not the right program: if both had typed `+1`, both screens would read `n+1+1`.

Both screens and the server now agree. But so far, the edit is safe only in memory.

## Step 3: Keep the edits when the tab closes {#save-edits}

Mia finishes the line and closes her laptop. Ravi has left too. The server restarts before its next save, and starts again from the files on its disk. The new line is gone, and nobody has a copy.

> Think first: Everyone's tab is closed when the server restarts. What must already have happened to Mia's last edit?

It must be stored somewhere that outlives the server. So store each edit as it arrives, not the files every few seconds.

The server adds every edit to the project's **edit log**, a list that only grows. The log keeps it on three machines, and an edit counts as stored once two of them have it. The log also gives it the next number. Mia's label is edit 5,811, and Ravi's `+1` is edit 5,812.

Only then does the server tell Mia's browser, and her editor shows Saved. Until it hears that, her browser keeps the edit in its own storage, and sends it again if the connection drops. Sending again is always safe, since a repeat changes nothing.

{{figure: saved-mark}}

In {{fig:saved-mark}}, Ravi doesn't wait for any of this. The server passes the edit on at once, while the log is still storing it.

| Option | Verdict |
|---|---|
| Save the whole files every few seconds | Breaks: a crash loses the last few seconds, and if every tab is closed, nobody can send them again |
| Store each edit before anyone else sees it | Works at a cost: every key waits for the log before it shows on the other screen |
| Pass it on at once, and say Saved once the log has it | Our pick |

The cost is many small writes. Someone who is typing sends a burst of keys twice a second, so the log takes {{log_writes}} at peak. Edits need an order within their own project, not against anyone else's. So the log is split by project, over {{log_machines}}.

If Mia closes the tab before it says Saved, her last words wait in her own browser until she opens the project there again. So the editor warns her first.

Nothing marked Saved is lost with one machine. But the log never gets shorter, and opening a project now means reading it.

## Step 4: Open a project with years of edits {#open-fast}

A busy project has {{project_edits}} after a few years. Replayed from the first one, it takes {{replay_full_s}} to open. We promised {{first_output_s}}.

> Think first: The log holds every key ever typed in the project. How do we open it without replaying them all?

Keep a copy from further along. After every {{snapshot_every}}, a background job stores a **snapshot** in object storage, which is cheap storage for whole files. A snapshot is the whole project as it stood, ids included, with the number of the last edit in it.

To open a project, the server loads the newest snapshot, then replays only the edits after that number. That's {{replay_tail_ms}} of replaying at most.

{{figure: log-and-copies@open}}

Word count's newest snapshot was taken at edit 5,000, as {{fig:log-and-copies}} shows.

The job reads the log, not the live text, so it never holds up anyone's typing. If it falls behind, opening gets slower, but nothing is lost. A bad snapshot can be built again from an older one and the log.

One project is now safe, and quick to open. But they all live on one server.

## Step 5: Give each project a home server {#split-projects}

We expect {{people_online}} at once. One server holds about {{server_conns}}.

> Think first: One server can't hold every open connection. Which people must share a server?

Mia and Ravi must, because each needs the other's typing. So split by project. Everyone in Word count connects to the same editing server, its home. Splitting work by a key like this is called **sharding**, and here the key is the project.

A small directory says which server is home to which project. A browser asks it first, then connects to the home.

| Option | Verdict |
|---|---|
| Spread the people evenly over the servers | Breaks: Mia and Ravi land on different servers, and never see each other type |
| Let any server take anyone, and pass every edit between servers | Works at a cost: the merge allows it, but a busy project is then held on several servers, and each edit travels twice |
| One home server for each project | Our pick |

We run {{editing_servers}}, each only about three quarters full. The rest is room for a dead server's people.

And one will die. Say it's the home of Word count, with Mia's last edit received but not yet stored.

{{figure: home-dies}}

Ravi may already have Mia's edit on his screen. So each browser sends everything the new home lacks, whoever typed it. Then the edit gets there even if Mia has closed her tab. The merge allows this: an edit is placed by its ids, whoever delivers it, and a repeat changes nothing.

The dead server had thousands of projects, and they all need a home at once. Each server that's left opens {{takeover_each}}. Its cores replay them side by side, in {{takeover_replay_ms}} at most, but it must also read {{takeover_bytes}} of snapshots. So Mia and Ravi don't see each other type for {{takeover_s}}, and then a second or two more.

The directory is kept on three machines. If one stops, another takes over in two or three seconds, and gives every server a fresh {{takeover_s}} to report before it calls any dead. Meanwhile open projects carry on, and only new ones wait.

The text half is done. The programs, though, still run on the editing servers, right beside it.

## Step 6: Move programs off the editing servers {#run-apart}

At peak, {{running_at_once}} run at once. On our editing servers, that's {{programs_per_server}} each, on machines with {{machine_cores}}. Typing has to take its turn among them.

Then Ravi writes a loop in `words.py`, and forgets the line that ends it. That program comes back for another turn, for good.

> Think first: Hundreds of programs run on the server that also passes on everyone's typing, and Ravi's never ends. Where should programs run?

On machines of their own. {{fig:stuck-typing}} shows one core of an editing server, before and after.

{{figure: stuck-typing}}

The editing server now only passes the request on, to a run service. The run service picks a run machine with room, and records the run in a table: waiting, running or done.

A program holds one core of a run machine while it runs, and is stopped after {{run_limit_s}}. So Ravi's loop wastes one core for one minute, on a machine where nobody is typing.

| Option | Verdict |
|---|---|
| Limit what each program gets, on the editing server | Works at a cost: typing stays quick, but we need hundreds of editing servers just for the programs, and strangers' code sits beside live text |
| Run the code inside the browser | Works at a cost: free, and fine for small programs, but not every language runs there, and the others don't see the same run |
| Separate run machines | Our pick |

The two groups also grow apart. Editing servers follow open connections, and run machines follow running programs. Each run machine runs {{runs_per_machine}}, and we keep room for half as many again as an ordinary peak. That takes {{run_machines}}.

The run service keeps nothing that isn't in the table, so a standby can take over if it stops. Until then, runs wait, and typing doesn't notice. Starting a run changes its row from waiting to running in one step, so two copies of the service can never start it twice.

The cost: a run now starts on a machine that has none of the project's files.

## Step 7: Run one exact state of the project {#pick-the-text}

The run machine must fetch the files while people go on changing them. Just after Mia presses Run, Ravi renames `count` to `count_words`: first in `main.py`, then in `words.py`.

{{figure: mixed-files}}

In {{fig:mixed-files}}, the run machine read `main.py` before his first change and `words.py` after his second. The old `main.py` asks for `count`, and the new `words.py` doesn't have it. That mix was never on anybody's screen, and it fails.

> Think first: People keep typing after Mia presses Run. Which text should her program run?

What the home had when her Run arrived. That's the text on her screen, and perhaps a change of Ravi's that was still on its way to her. We already have a name for it: its number in the edit log.

Mia's browser sends any typing it still holds, then Run, on the same connection, so her edits get there first. Once they're all in the log, her home server marks the run with the number of the last edit, 5,812. That number is the run's **revision**.

The run machine then opens the project as an editing server does, except that it stops early. It loads the newest snapshot from before 5,812, replays the edits up to 5,812, and goes no further. Every file is from the same moment.

{{figure: log-and-copies@run}}

Ravi's rename is edits 5,813 and 5,814. They may arrive while the run machine is still loading, and they change nothing. The output is labelled with its revision, so people can see when the code has moved on since.

| Option | Verdict |
|---|---|
| Copy the files as they are when the run machine reads them | Breaks: the mix above |
| Have the home hand over its own copy with each Run | Works at a cost: the text is right, taken in an instant, but the editing servers send every file for every run |
| Name the revision, and let the run machine build it | Our pick |

The second option is a fair answer. But a usual project is about {{project_bytes}}, so at peak each editing server would send {{handover_rate}} a second beside the typing. A revision is only a number. And if the run machine dies, another can build exactly the same text.

Our pick has a cost too. A run waits until its edits are stored. And it runs what the project said, finished or not. If Ravi is halfway through a rename when Mia presses Run, the run fails, and that's the true answer.

The right text is now on the right machine. But the code in it could be anybody's.

## Step 8: Lock each program in its own box {#closed-box}

A stranger signs up and runs a program that reads every file it can find. Mia's project is there, because her program is running on the same machine. So are the secret keys that machine uses to read our stores.

> Think first: The code could be anybody's. What must a program not be able to reach, and what stops it?

Treat every program as hostile. Each run gets a **sandbox**: a closed box that holds only its own files.

> Know first: a **kernel** is the core of an operating system. Every program asks it for files, memory and the network. A **container** gives a program its own view of the machine, but all containers on a machine share that machine's one kernel.

So one bug in the shared kernel opens every container on the machine. We build the box as a **micro-VM** instead: a tiny virtual computer with a kernel of its own.

{{figure: two-boxes}}

In {{fig:two-boxes}}, a program that breaks its kernel has broken only its own. It must then get through the thin layer under it too.

| Option | Verdict |
|---|---|
| Refuse code that uses dangerous commands | Breaks: a command can be hidden in endless ways, and honest programs use the same ones |
| A container for each run | Works at a cost: quick and cheap, but the kernel is shared |
| A micro-VM for each run | Our pick |

Inside the box are the language's tools and a copy of the project. There are no keys, no way out to the network, and nobody else's files.

The run machine sets the limits from outside: one core, {{box_memory}} of memory, a set number of processes, a small disk and {{run_limit_s}}. When the program ends, the whole box is thrown away.

No box is perfect, so limit what a program can read if it gets out. The machine holds no key to every project. For each run, it gets a pass that reads one project, and the pass stops working once the files are in the box.

So a program that gets out can read the projects of the {{runs_per_machine}} running there, and of each run sent there until we notice. It can't go and fetch the rest.

The cost is time. A box takes {{cold_start_s}} to start and load its tools, before Mia's first line runs.

## Step 9: Start a run in under a second {#keep-ready}

With a new box for every run, Mia waits {{cold_first_ms}} for her first line of output. We promised {{first_output_s}}.

> Think first: A fresh box takes {{cold_start_s}} to start. How can Mia's program start sooner and still get a fresh one?

Most of that wait is the box starting, which doesn't depend on Mia at all.

{{figure: run-wait}}

So start the boxes before anyone asks. Each run machine keeps a **warm pool**: boxes already started, with the language's tools loaded and no project inside. A run takes one, copies the files in and starts the program. First output is back in {{warm_first_ms}}, and that's with every part having a slow moment.

{{figure: pool}}

A new box starts at once to replace the one that was taken, as {{fig:pool}} shows. A used box is never handed on.

How many should wait? Enough for the runs that come in while a replacement starts. At our busiest we start {{top_starts}}, and a replacement takes {{cold_start_s}}. That's {{ready_boxes}}, or {{ready_per_machine}} on each machine.

They cover all the common languages together, shared out by how often each is used.

| Option | Verdict |
|---|---|
| Clean a used box, and give it to the next person | Breaks: the last program may have left something running, and we can't prove it didn't |
| Keep one box for every open project | Works at a cost: {{open_projects}} held in memory, nearly all of them idle |
| A pool of fresh boxes, each used once | Our pick |

The waiting boxes cost {{ready_memory}} of memory on each machine, and some processor time to start the next ones. Rare languages aren't kept ready, so their runs still start slowly, and the editor says so.

The program now starts on time. But it prints inside a closed box, on a machine no browser talks to.

## Step 10: Show everyone what it prints, live {#show-output}

Ravi must see Mia's output as it prints, and so must everyone else in the project. But his endless loop can print too, and it makes {{flood_rate}} of text a second. Sent on as it comes, that would crowd out the typing.

> Think first: Ravi's loop prints without end, and everyone in the project is watching. How do we show it without slowing the typing?

Send output back the way the typing goes, and hold it at the source. The run machine reads what the program prints, gathers a tenth of a second of it, and sends that to the project's home. The home passes it to every browser, and typing always goes first.

Now the flood. A program prints into a pipe, a small buffer between it and whoever reads it. The run machine reads that pipe no faster than it may send: {{output_rate}} a second. So the pipe fills, and the program has to wait at its next print.

That's **backpressure**: a slow reader making a fast writer wait. The flood never leaves the run machine.

{{figure: print-flood}}

A run is stopped once it has printed {{output_cap}}, with a note that says why. Ravi's loop gets there in seconds.

| Option | Verdict |
|---|---|
| Show the output when the program ends | Breaks: a slow program shows nothing for up to a minute |
| Connect every browser straight to the run machine | Works at a cost: the machines that run strangers' code are then open to the internet |
| Through the home server, held at the source | Our pick |

A browser on a very slow connection may not keep up even with that. The home then skips some output for that browser, never typing. When a run ends, its whole output goes to object storage. So that browser, or someone who opens the project tomorrow, can still see all of it.

The cost is small: output arrives about a tenth of a second late, and a program that prints a great deal runs slower.

Mia and Ravi both read `n = 6`. One run now works, from the key press to the answer.

## Step 11: Share the machines when everyone runs at once {#take-turns}

An online class says "now press Run", and {{class_burst}} arrive together, on top of an ordinary busy hour. We have room for {{run_slots}} at once, and most of it is in use. Mia presses Run one second later.

> Think first: A class of thousands presses Run, and Mia presses it a second later. Who should go next?

Runs that don't fit must wait. If they wait in the order they came, Mia stands behind the whole class for {{fcfs_wait_s}}, and so does everyone who presses Run after it. If the exercise is a loop that never ends, it's worse: the class soon fills nearly every core for a minute.

So every run is charged to the account its project belongs to. Whenever a core is free, the run service starts a run from the waiting account with the fewest programs running now. This is **fair queuing**.

{{figure: class-line}}

The class is one account with thousands running. Mia's account has none, so she goes next.

Going next isn't quite enough, because the class can also empty the pool. Mia would get a core, and then wait for a box to start. So each machine holds back {{held_boxes}} for accounts with nothing running.

That covers ordinary runs, in each common language, until the replacements are ready. The class's other runs start in new boxes, more slowly.

And a turn never takes a core back. If the exercise loops, the class keeps every core it was given for a minute. So one account may run at most {{account_cap}} at once, a quarter of our room. The turns still matter when several large accounts are busy together.

Mia now starts almost at once. The class clears in about {{class_wait_s}}, and each student sees that they're waiting.

What counts is the account, not the project. Each student's own project has nothing running, just like Mia's, so turns by project would put her behind them all again. And nobody can jump ahead by making more projects. Within one account, the person with the fewest running goes first, so one colleague can't hold up a whole company.

| Option | Verdict |
|---|---|
| First come, first served | Breaks: one class makes everybody else wait too |
| Keep enough machines for the largest class | Works at a cost: thousands of cores sit idle for a burst that lasts seconds |
| Serve the account with the fewest running | Our pick |

New machines take minutes to join, so they come too late for this burst. We add them when the cores stay busy for longer. The waiting runs are rows in the runs table, so a restart forgets nobody.

The price is that a large account waits, sometimes while cores sit idle. The queue has a limit too: with, say, three runs of their own waiting, a person is asked to let one finish.

## The final design {#final}

Here's the whole system. The editing servers, the log and the snapshots keep the text safe. The run service and the run machines keep programs away from it. One number joins the two halves: the revision.

{{figure: map}}

Two flows run through it. First, one edit.

{{figure: flow-edit}}

Then, one run.

{{figure: flow-run}}

If a browser loses its connection in the middle of a run, the run carries on, and the browser asks the home for its state later. Here's what each part stores.

{{figure: stores}}

The log, object storage, the runs table and the small directory must survive, so each is kept on several machines. What an editing server or a run machine holds can be built again.

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which programs, typing in one line, who sees the output, who pays for a run |
| 12 | Steps 1 to 3: one server, the merge, the log and what Saved means |
| 6 | Steps 4 and 5: snapshots, and a home for each project |
| 14 | Steps 6 to 9: machines for programs, the revision, the box, the pool |
| 8 | Steps 10 and 11: live output, and a class that presses Run |

For the merge, ids on characters and a server that shifts positions are both fine. Pick one, and show it working on a single line.

Expect a push on one of these. Each is answered under Go deeper.

- Two people type in exactly the same place. Can their words get mixed up?
- A server is only cut off, not dead. Can a project have two homes?
- A run machine, or the project's home, dies in the middle of a run. Who notices?
- How do programs get their packages, with no network?
- What changes if programs stay up?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one line, and added a part wherever it got stuck.

1. One server shows each person the other's typing.
2. Two edits to one line: ids on characters.
3. A closed tab: a log, and only then Saved.
4. Years of edits: a snapshot and a short tail.
5. Too many people for one server: a home for each project.
6. Programs that crowd out typing: machines of their own.
7. Files that change under a run: a revision.
8. Strangers' code: a closed box for each run.
9. A slow start: boxes kept ready.
10. Output that never ends: a slow reader at the source.
11. A class that presses Run: turns by account.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Two people type in the same gap {#same-gap}

Mia types `max` in an empty pair of brackets, and at the same moment Ravi types `sum` there. Both words follow the same character. Sorting all six characters by their ids gives every screen the same text, but it shuffles the two words together.

{{figure: gap-tie}}

So sort only what truly competes: edits that name the same two neighbours, before and after. Mia's `a` names her own `m` before it, so it competes with nothing of Ravi's.

Only the two first letters name the same two brackets. Their ids decide which goes first, and each word follows its own first letter, whole.

This holds for words typed left to right. A word typed backwards, moving the cursor each time, can still get mixed. Rarer overlaps need more rules, so use a well-tested library.

A deleted character leaves a hidden mark, a **tombstone**. It can go once every browser has seen the delete, but we can't wait for a laptop that stays shut for a year.

So the snapshot job drops marks older than a month. The home and every open browser then reload from that snapshot, so nobody goes on naming a mark that's gone. A browser that comes back later reloads too, and sends its unsaved words as new edits, placed by the text around them.

Undo works by id too: it touches only what you typed or deleted yourself.

### Two servers both think they are home {#two-homes}

A server that's cut off from the directory isn't dead. After {{takeover_s}}, its projects have new homes. But if Mia is still connected to the old one, she types there, Ravi types on the new one, and neither sees the other. Nothing tells them.

So a home has a **lease**: a right that runs out unless its holder renews it. A home that hasn't renewed for {{stop_serving_s}} stops by itself. It counts by its own clock, from when it sent the last renewal that worked.

It closes its connections, and the browsers go and ask the directory. That's sooner than the directory gives its projects away, so two homes don't serve at once.

{{figure: paused-home}}

A server can also freeze, so it never stops itself, and wake up later in the middle of a write. For that, each new home gets a higher number, its term. The number is a **fencing token**: the log refuses a write that carries an older one.

So the old home learns that it's no longer home, and closes its connections. The refused edit was never marked Saved. The browsers still hold it, and send the new home whatever it lacks.

Losing one directory machine is over well inside the lease. If the whole directory is down for longer than that, every home stops. People can type on, and their browsers keep it, but nobody sees anyone else until it's back. So its three machines sit in separate buildings.

### A run machine dies in the middle of a run {#lost-run}

Run machines report to the run service every second. After {{takeover_s}} without a word, the run service marks that machine's runs as waiting again, and they start on other machines.

{{figure: run-again}}

Running a program twice is safe here. It has no network and works on a copy, so the first try changed nothing outside its box. The second try builds the same revision. It may still print something else, if the program uses the time or a random number.

The first machine may only have been cut off. So each run has a try number, and the run service and the home both refuse anything from an older try. On screen, the output starts again from the top, with a note. After three tries, a run is marked as failed, since the program itself may be what kills the machine.

The project's home can die in the middle of a run too. The run machine keeps the output so far, {{output_cap}} at most. When the home stops answering, it asks the directory for the new one, as a browser does, and sends the output again from the start. Mia and Ravi see a pause, then all of it.

The Stop button works the same way as a lost try: the run is marked as stopped, the box is thrown away, and later output is refused.

### Packages, and a box with no network {#packages}

Most real programs need packages, and a box with no network can't fetch them. So installing is a step of its own. The project has a file that lists its packages. When that list changes, a separate box, with a way out only to our own package store, installs them once and saves the result.

The saved set is named by a hash of the list, a short code worked out from its text, so projects with the same list share it. A run gets the set as a folder it can read and not change.

Opening the network to every program would let people send spam or attack other sites from our machines. And even without it, free computing gets abused. So each account has a daily allowance of processor time, and new accounts start with a small one.

### New, renamed and deleted files {#file-tree}

The list of files is merged like the text. Each file has an id, and its name is only a value beside it. Text belongs to the id, so Ravi's typing survives when Mia renames the file under him.

Three cases need a rule. If two people rename one file at once, every screen keeps the same one of the two names, chosen by edit id. If they each create `test.py`, both files stay, and one is shown as `test (2).py`. If Mia deletes a file while Ravi is typing in it, the delete wins, but the file can be restored with his words in it.

Pictures and data files are stored whole in object storage, and the list of files points to them.

### Programs that stay up, and a terminal {#stay-up}

A web server or an open terminal changes one thing: the box now belongs to the project, not to one run. It starts when someone first needs it, and stays while the project is open. We'd then pay by open projects, not by running programs. So put idle boxes to sleep: save the memory to disk, give the core back, and wake the box at the next key press.

Files that such a program writes do matter. The run machine turns each change in the project's folder into edits, and sends them to the home, so the box looks like one more person typing. A web page served from the box gets a separate web address, so its code can't act as the person looking at it.

### Going back to yesterday {#go-back}

An edit's number names a whole project, so yesterday's text is a snapshot plus some edits. To restore it, compare it with today's, and add the difference as one new edit. Nothing in the log is rewritten, so the restore itself can be undone.

A day of edits takes {{log_day_bytes}} at most, before the copies. So we keep single edits for a month, and after that, one snapshot a day. An edit leaves the log only once a snapshot that holds it has been read back and checked. After that, the snapshot can't be built again, so it's kept in two places.

### How many machines, and what we watch {#fleet-size}

A run machine has {{machine_cores}}, and only {{runs_per_machine}} run on it at once. The rest isn't waste. When every ready box has been taken, all their replacements start together, and each keeps a core busy.

{{figure: machine-cores}}

The bill follows how long programs run: if the average doubles, so does the number of machines. At night, let machines finish their programs and leave. Restoring a box from a saved picture of its memory is faster than starting it from nothing, and lets us keep fewer ready.

Watch four things. The time from Run to first output, and the time from a key to Saved, both at the slow end. The share of cores in use, which says when to add machines. And the longest wait of any account, which says whether the queue is fair.
