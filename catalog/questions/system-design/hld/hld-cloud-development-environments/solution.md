## The question {#question}

A company wants to give each engineer a full development machine that lives with us, not on the laptop. Code, tools and settings are ready within minutes, and any laptop can open it. A lost laptop loses no work, and nobody can reach a colleague's files or secrets. Machines that nobody is using shouldn't cost us money.

{{figure: question}}

We'll follow one small thing through all of it. Ilse joins a payments team on a Monday, and starts to change a file called `rounding.py`. She works on it for a week and never pushes it to the shared code repository. So our design is the only thing keeping it.

At each step, ask the same two questions. Where is `rounding.py` now? And who can touch it?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many environments are there? | {{environments}} are kept, since many engineers have more than one. {{running_peak}} run at the busiest time. |
| How long may an engineer wait? | {{new_target}} for a new environment, and {{back_target}} for a paused one. Nearly every time, not on average. |
| What must come back after a failure? | If the laptop or its network drops, everything. If our server dies, every file the editor called saved, within {{loss_target}}. |
| May a dead server lose anything? | Running programs, yes. Also up to the last half minute of files that programs wrote. |
| What may an engineer do inside? | Anything. They install what they like, as administrator, and run containers. |
| Are engineers attacking each other? | No. But any of them can install a bad package by mistake, and it runs with all they have. |

An environment, from here on, is one engineer's machine for one code repository, with everything on it. We must create it, open it from anywhere, keep its files, keep it apart from the others, and pause it when idle.

We're not building the editor, which runs on the laptop and talks to the machine. The company already has a shared code repository, and a system that runs tests after each push. Two people typing in one environment can wait.

## The numbers that matter {#numbers}

Three numbers decide the shape of this design.

- Setting up from nothing takes {{setup_time}}. Nobody may wait that long, so setup has to be done before anyone asks.
- Even the finished disk takes {{copy_time}} to copy. So engineers share it and don't copy it.
- Paused whenever its owner is away, an environment runs {{paid_hours}} a week. Left on, it runs for {{week_hours}}.

{{all-numbers}}

## Step 1: Put the work on a server, not the laptop {#remote-machine}

Ilse wants a full machine that she can open from any laptop. If her files are on the laptop, losing it loses the work.

> Think first: Ilse has to install anything and act as administrator. What do we give her on a shared server?

Keep the files and the running programs on a server of ours. The laptop only shows them. The editor's window is local, and it talks to a small helper program on the far side, which we call the agent.

One big server has room for many engineers, so the question is how to divide it. Look at who shares a kernel: the core of an operating system, the part that decides who may touch what. {{fig:three-boxes}} shows three ways.

{{figure: three-boxes}}

| Option | Verdict |
|---|---|
| An account each on one server | Breaks: Ilse must be administrator, and an administrator can open everybody's files |
| A container each: a box with its own files, on the server's shared kernel | Works at a cost: it starts faster and packs tighter, but one kernel bug opens every box |
| A virtual machine each, with a kernel of its own | Our pick: she can be administrator of all of it |

A **virtual machine** is a slice of a big server that behaves like a whole computer, with its own kernel. So Ilse can do anything inside hers. What she shares with a neighbour is only the thin layer that runs the virtual machines.

A control service takes her request and picks a server with room, here server H7. It starts the machine and writes one row in a database table: whose environment it is, and where it runs. For now, her laptop dials H7's own address, from inside the office.

The cost is room. Each machine gets its memory and its processor cores set aside, used or not, so one server holds {{boxes_server}}. Go deeper looks at putting more on it.

And Ilse's machine starts empty. The tools, the code and the packages still have to go on it.

## Step 2: Do the setup once, before anyone asks {#golden-image}

Ilse works on a repository called ledger. Installing its tools, fetching its code and packages, and building it once takes {{setup_time}}. We promised {{new_target}}.

> Think first: Setup takes {{setup_time}} and Ilse may wait {{new_target}}. What part of it has to happen after she clicks?

{{figure: setup-bar}}

A bigger server won't close that gap. Much of the setup is one step waiting for another, and no server turns {{setup_time}} into {{new_target}}. Machines kept ready and waiting would each hold their memory, and be out of date by the next night.

Look at what the setup produces instead. Everyone on ledger runs the same steps and gets the same result. So a builder, a job on a machine of ours, runs them once, ahead of time. It reads a small file that lives in the repository and is changed like any other code:

```text
tools:  the compiler, a database client
setup:  fetch the packages, build everything
```

The builder runs it on a clean machine, and saves the finished disk as template 41. A disk that is set up once and used as the start of many machines is a **golden image**.

{{figure: build-once}}

It builds again every night, and whenever that file changes. A build that fails is never offered, so people keep getting the last good template.

What's left for after the click is small. The new machine fetches the code merged since the build. Then it runs a short setup script that Ilse keeps with her account. It puts her own settings in her home folder, and installs any extra tools she lists.

The cost is one build a night for each repository. And the finished disk is {{template_gb}}, which every new environment needs.

## Step 3: Share the template, store only the changes {#copy-on-write}

Copying {{template_gb}} onto a disk of Ilse's own takes {{copy_time}}. That already breaks our promise, before the machine has even started.

> Think first: The finished disk takes {{copy_time}} to copy. How can Ilse start before it has arrived?

Don't copy it. A disk is a long list of numbered blocks, and the template's blocks never change. So everyone can read the same ones.

Ilse's disk begins as an empty layer on top of the template. A read looks in her layer first, and then in the template. A write never touches the template: the changed block goes into her layer. This is **copy-on-write**: share the original, and store a block separately only when somebody changes it.

Here it is on a tiny template of six blocks. Ilse saves `rounding.py`, which is block 4.

{{figure: blocks@kofi}}

Her layer now holds one block. She reads block 4 from her layer, and the other five from the template. Kofi, a colleague on the same repository, has changed nothing. His layer is empty, so he reads the template's block 4 and never sees Ilse's change. Two engineers have six blocks each to read, and only seven are stored.

Her disk is complete from the first second. A block travels to her server from template storage, over the network, only when something reads it. A first start and build read about {{first_read_gb}}, so she works after {{lazy_start}}, as {{fig:start-time}} shows. The rest of the {{new_target}} is room for picking a server, fetching new code and running her script.

{{figure: start-time}}

| Option | Verdict |
|---|---|
| Copy the whole template for each engineer | Breaks: {{copy_time}}, for blocks that are mostly never read |
| Copy it ahead of time, and keep spare disks ready | Works at a cost: every spare is a full copy, thrown away after each night's build |
| Share the blocks, and store each engineer's changes | Our pick |

The cost is a slower first read, since it crosses the network. So the builder notes which blocks a first start reads, and we send those ahead. The server also keeps the blocks it has read, for the next engineer there. They can't go stale, since a template never changes.

Template 41 can't be deleted while anyone's layer stands on it. And Ilse's layer, the only copy of her change, is on a disk inside server H7.

## Step 4: Keep her changes off the server {#network-disk}

Wednesday, 15:10. Server H7 goes silent. Two days of changes to `rounding.py`, never pushed, are on the disk inside it.

> Think first: H7 goes silent with two days of unpushed work on its disk. What should have been different?

The layer shouldn't have been in H7 at all. Move it to a disk service: a group of storage machines that servers reach over the network. Her virtual machine still sees an ordinary disk. A disk that lives apart from any server, and outlives the machine using it, is a **persistent volume**.

{{figure: where-it-lives}}

Each write is kept on three storage machines, in separate racks, before it counts as done. So one can break without a loss. The editor says "saved" only after that, as {{fig:save-path}} shows.

{{figure: save-path}}

So H7 now holds no file we can't replace, only copies of template blocks. We start Ilse's environment on another server, H12, with the same disk. It looks like a disk after a power cut, so the file system repairs itself as it starts, and `rounding.py` is there.

| Option | Verdict |
|---|---|
| Push her changes to the shared repository every few minutes | Works at a cost: it misses settings, a test database and ignored files, and shows work she hasn't finished |
| Copy each disk to storage every night | Breaks: on Wednesday at 15:10, that day's work is gone |
| Keep the disk itself on several storage machines | Our pick |

We do one more thing at creation, because it's hard to do later. Ilse gets two disks, and the template is saved in the same two halves. The system disk is blocks 1 to 3: the system and its tools. The work disk is blocks 4 to 6: the code, its packages and what was built from them.

Her home folder goes on the work disk too, and so does the data of any database or container she runs. Each disk has its own layer over its own half. Step 11 shows why.

There are two costs. A save in the editor is a forced write: the program asks for it to be stored now, and waits. Each one crosses the network, so a program that forces out thousands of small files runs slower.

And only forced writes are safe at once. A file written by another program, such as git, can wait in the machine's memory for up to half a minute first. If the server dies, those changes are lost, along with the running programs.

We took H7 for dead because it was silent. What if it wasn't dead?

## Step 5: Let only one copy write to her disk {#one-writer}

H7 was fine. A network fault cut it off from our control service, but not from the disk service. So now two copies of Ilse's environment write to one work disk, and neither knows about the other. A disk used like that is soon unreadable.

> Think first: H7 comes back, and its copy of Ilse's environment is still running and saving. What stops it?

Telling H7 to stop won't work. It's cut off, so the message never arrives. Waiting longer doesn't help either, since a fault can outlast any wait.

From outside, a dead server and a cut-off one look the same. So make a wrong guess safe.

Each start of an environment gets a number one higher than the last, kept in its row. H7's copy has number 4. This is a **fencing token**: a number that goes up at every start, so a store can refuse writes from an older copy.

After {{silent_s}} of silence, the control service changes the row in one single step:

```sql
UPDATE environments
SET server = 'H12', number = 5
WHERE name = 'ilse-ledger' AND number = 4;
```

If two parts of the control service try this at once, only one finds number 4 still there. Before H12 starts anything, the disk service is told that number 5 now owns Ilse's disks. From then on, it refuses every write that carries 4.

{{figure: two-writers@numbered}}

At 15:10:00 comes the last sign of life from H7. At 15:11:00 the row goes to 5, and the disk service takes it. At 15:11:20, H7's copy tries to save, and is refused. An editor still connected there shows that the save failed, and keeps the text.

Every save accepted before the change is on the disk that H12 opens. When H7 can be reached again, it's told to stop its old copy.

The disk service decides, because every write has to pass it. H7 could also stop everything by itself when it can't hear the control service. But then one fault in the control service would stop every environment we have.

Is {{silent_s}} right? A shorter wait lets a brief network fault restart {{boxes_server}} for nothing. A longer one keeps their owners waiting after a real failure. The number on the disk keeps files safe either way.

With the start added, Ilse is back after {{back_after_loss}}. That's within the {{loss_target}} we agreed for a dead server, though slower than waking a paused machine.

A false alarm still costs her the programs that ran on H7. And we always keep room free for one lost server's environments.

Her environment now runs on H12. Her laptop still dials H7.

## Step 6: Reach it through one door {#gateway}

At 15:12 the environment is up on H12, and Ilse's laptop is still dialling H7. From home she couldn't reach either. They have no address outside the office.

> Think first: The environment has moved to another server, and Ilse is at home. How does her laptop find it?

Put a **gateway** in front: a few servers of ours that every laptop connects to. The laptop asks for an environment by its name, `ilse-ledger`, and never by server.

{{figure: one-door}}

The gateway does four things. It checks who she is, with the company's sign-in. It checks in the row that this environment is hers. It reads where the environment runs now. Then it passes the traffic on. From a laptop, there's no other way to reach a server.

| Option | Verdict |
|---|---|
| Give every environment an address on the internet | Breaks: thousands of doors, each guarded only by what its engineer set up |
| A private network that laptops join | Works at a cost: a joined laptop can try everyone's environment, and something must still say where hers runs |
| One gateway that knows names, owners and places | Our pick |

The name also takes care of dropped lines. On the train home that evening, Ilse starts a test run, and the train enters a tunnel.

{{figure: reconnect}}

Her terminals belong to the agent, and not to the connection. So the test run goes on without her. When the line is back, the editor dials the same name and shows the same terminal. If the environment had moved in the meantime, the same name would lead to the new server.

A web page that she's testing goes through the same door, and only she can open it unless she shares it.

The cost is one more machine in the path of every byte, and nobody can work without it. So we run several, in separate places. One that dies drops its connections, and the editors dial again through another.

Nobody can walk in from outside now. But Kofi's environment is already inside, on the same server.

## Step 7: Close the paths between environments {#closed-network}

Thursday, 11:20. Kofi installs a package with a bad script in it. The script runs as administrator of his machine and looks around the network. On H12 it finds Ilse's test database. She never set a password, since only she uses it.

> Think first: A bad script is administrator inside Kofi's machine. What can it reach, and where do we stop it?

Assume that any environment can turn bad, and ask what it can reach from there. It can't open Ilse's files. Her machine has its own kernel and its own disks, and the disk service opens a disk only for the server where that environment is placed now. The network is the path that's still open.

So inside the company, start with no paths at all, and list the few that are needed. Traffic comes in from the gateway. It goes out to services we name, such as the code repository. Between two environments there's nothing. This is **default deny**: nothing may connect unless a rule allows it.

{{figure: reach@closed-network}}

The rule is kept by the server, outside the virtual machine. That matters, because Kofi's script is administrator inside. It could turn off any firewall there, a program that blocks connections, but it can't touch H12's.

Asking everyone to set a password isn't enough. One forgotten test database is all the script needs, and there are thousands of environments. Forbidding packages fails too, since installing what they like is something we were asked for.

The public internet stays open for now, for the same reason. Go deeper narrows it.

The cost falls on people who work together. To try his service against Ilse's, Kofi has to ask for a path. The wall round a virtual machine can also have bugs. When one is found, every server has to be fixed within days. Step 9 gives us a way to empty a server first.

The script can't reach Ilse. It's still inside Kofi's machine, and so are Kofi's keys.

## Step 8: Keep no lasting key inside {#short-tokens}

At 11:21 the script reads Kofi's home folder. It finds a key that opens every repository he can reach, from anywhere, for a year.

> Think first: Kofi's programs need to fetch code, and a bad script runs beside them. What do we put in the machine?

Nothing that lasts. Encrypting the key doesn't help. Kofi's programs must be able to unlock it, so the script can too. Typing a password each time is worse, because the script can watch him type.

Instead, a program asks for what it needs at the moment it needs it. A credential service gives it a **short-lived token**: a key for one thing, which stops working by itself.

{{figure: token-flow}}

1. Git, in Kofi's machine, asks for a token for ledger.
2. The request passes the server. It knows which virtual machine it came from, and says so, with that machine's number.
3. The credential service looks in the row. The server and the number match, Kofi owns this machine, and it was made for ledger.
4. It gives a token for ledger only, and writes the request down.
5. Git fetches the code with it.

```json
{"repository": "ledger", "environment": "kofi-ledger", "ends": "Thursday 12:21"}
```

The row lists the repositories that an environment was made for. For any other one, Kofi himself has to say yes, on a page at the gateway. The script has no sign-in there, so it can't say yes for him. Web pages that engineers test are served from a separate web address, so a bad one can't press that button either.

The number matters here too. A cut-off copy, like H7's in step 5, gets no new token, because its number is old.

{{figure: reach@short-tokens}}

So a stolen token opens one repository, for {{token_life}}. The builder follows the same rule. Its own keys are never written to the disk it saves, because a key in template 41 would be in everyone's environment.

The script isn't harmless. While it runs, it can use ledger as Kofi's own programs do. So one switch stops the tokens and the traffic of one environment. And if the credential service is down, editing goes on, but fetching and pushing stop once the tokens run out.

The walls hold. Now look at the bill, because all of this runs day and night.

## Step 9: Pause it, and give the server back {#pause}

Ilse goes home on Thursday at 18:00. Her machine keeps its memory on H12 all night, and nobody else can use that room. {{fig:week-hours}} shows her week. She needs the machine for {{paid_hours}}, and we pay for nearly four times that.

{{figure: week-hours}}

> Think first: Ilse's disk is already off the server. What still ties her to H12 all night?

Only its memory. So freeze the machine, write its memory to storage, and give its place on H12 away. Freezing a machine and saving its memory, so that it can go on later where it stopped, is **hibernation**.

{{figure: freeze-order}}

On Friday morning, another server with room takes her. Here it's H7, repaired since Wednesday. It loads the memory, takes the disks, and lets the machine go on. The terminals, the debugger and a half-typed command are as she left them.

How long that takes depends on how much we saved. Her machine has {{box_mem_gb}}, and it fills whatever her programs leave free with copies of files. So before the freeze, it drops those copies and tells the server which memory is free. That leaves what her programs use, {{mem_used_gb}}.

So she waits {{wake_time}}. Somebody whose programs fill the whole memory waits {{wake_full}}, which misses our promise.

Not every server will do. H7 needs the same type of processor as H12, and a virtual machine layer that can read the save. So each new version of that layer must still load older saves. Where it can't, a machine starts from its disks, and its terminals are lost.

| Option | Verdict |
|---|---|
| Leave it running | Works at a cost: nobody waits, and we pay for every night and weekend |
| Shut it down, and keep the disks | Works at a cost: saved files are safe, but each morning starts with opening everything again |
| Freeze it, and save its memory too | Our pick |

One thing can go badly wrong. The saved memory remembers what was on the disks at the moment of the freeze.

{{figure: memory-pair}}

Suppose we loaded Thursday's memory a second time, after Ilse had worked all Friday. The machine would write its old picture of the disk over the new one.

So a saved memory is used once and then thrown away. It carries the number it ran under, and it's loaded only if the row still says "paused" with that number. The start that loads it takes the next number, as every start does.

Money is saved only when a whole server is switched off. At night {{night_running}} still run, scattered over all the servers. One is enough to keep a server on, so about {{servers_scattered}} stay on.

So every evening we gather them, as {{fig:gather}} shows.

In a live move, a machine's memory is copied to another server while it runs. Then it stops for about a second, the last changes follow, and it goes on there with the next number. Its address goes along, so a running test carries on. Gathered, they fit on {{servers_night}}.

{{figure: gather}}

The same move empties a server that has to be fixed.

There are costs. A live move needs a matching server too, and loads the network. Saved memory holds whatever was in memory, secrets too, so each one is encrypted with a key of its own. Connections to other machines have died by morning.

After {{image_days}} unused, we delete the saved memory. It costs storage, and its system has missed a week of fixes. Then the machine starts from its disks: the files are there, and the terminals aren't.

We paused Ilse because she went home. How does the system know that?

## Step 10: Know when nobody needs it {#when-idle}

It's Friday, 18:00. Ilse starts a three-hour test run and shuts her laptop. Kofi goes home and leaves his laptop open, still connected. A rule that says "pause when nobody is connected" stops Ilse's tests at 18:30, and pays for Kofi all weekend.

> Think first: Ilse's laptop is shut and her tests are running. Kofi's is open and he is at home. Whom do we pause, and how do we tell?

A connection is the wrong sign. Ask two questions instead.

- Has a person done anything in the last {{idle_wait}}: a key, a click, a page opened? The gateway sees that, and writes the time in the row.
- Is a command still running that a person started in a terminal? The agent sees that.

Pause when both answers are no. What the editor runs by itself, such as the indexer that lets it search the code, doesn't count. The quiet time before we pause is the **idle timeout**.

The time of the last key is in the row, so a restart of a gateway or the control service doesn't lose it. A pause starts with one update that marks the row "pausing", and only if no newer key is there. If Ilse presses a key after that, the pause finishes and her machine is woken at once.

{{figure: friday-night}}

Two more engineers are at work that evening. Ana has shut her laptop with nothing running. Ben has left a web server on in a terminal.

{{figure: who-is-idle}}

Ilse stays up until her tests end. Kofi and Ana pause {{idle_wait}} after their last key. Ben's web server would never end by itself. So a command alone keeps a machine up for at most {{job_cap}} after its owner's last action.

Those hours are counted from what the gateway saw, never from what the agent says. The agent runs where the engineer is administrator, so a script could make it report a command for ever.

A busy processor would be a poor guide. Kofi's indexer could keep it busy all weekend, and a test that waits for a reply hardly uses it.

The cost falls on someone who reads for longer than {{idle_wait}}, comes back to a paused machine, and waits {{wake_time}}. A wrong guess is fairly cheap otherwise. The command is frozen, not lost, though its open connections die and a waiting test may fail. An engineer with a longer run asks for more time.

Environments now live for months, paused and woken. The template under them grows old.

## Step 11: Change the template under a living machine {#swap-system}

It's the next Monday. A library in template 41 has a security hole, and template 42 fixes it. But Ilse's environment stands on 41, and will for as long as it lives. A new template protects only new environments.

> Think first: Template 42 fixes a security hole. How does Ilse's week-old environment get it without losing `rounding.py`?

The tempting answer is to slide template 42 under her layer. Try it on the six blocks, as if she had only one disk.

{{figure: new-under-old}}

The fixed library is now two blocks long, so everything after it moves by one. Her layer says "block 4 is mine". In 41, block 4 was `rounding.py`. In 42 it's the compiler.

So her file lands on top of the compiler, and the machine is broken. A layer means something only on the template it was made from.

This is why she's had two disks since her first day. The system disk has the tools, and we may throw it away. The work disk has her code, her home folder and her data, and we never do.

{{figure: two-disks}}

To update, start the machine with a new, empty layer on 42's system half. Attach the same work disk, still on 41's work half. `rounding.py` hasn't moved, and the hole is closed.

The swap happens when a machine next wakes, so nobody is stopped while typing. A few engineers get it first, and everyone else once it holds: a **staged rollout**. A machine that hasn't paused by the deadline gets a warning, and then a restart.

| Option | Verdict |
|---|---|
| Put template 42 under the old layer | Breaks: her saved block lands on something else |
| Install the fix inside every environment | Works at a cost: right for one urgent hole, but thousands of machines drift apart, and paused ones miss it |
| Swap the system disk, and keep the work disk | Our pick |

The first wake after a swap is a fresh start, since saved memory belongs to the old system. Terminals are lost that once, and so is any command that was frozen, so we say it beforehand.

Tools that Ilse installed by hand go too. Her setup script from step 2 runs again, so she keeps the ones she listed there. And ledger is built again, because the old build came from the old tools.

The work half of template 41 is kept while any disk stands on it. A new one comes every night, so old halves pile up. After a few months, we copy an old half's blocks into the layers that still need them, and delete it.

A hole in one of ledger's own packages isn't fixed by a swap. The packages are on the work disk, and their fix arrives with the code, like any other change.

## The final design {#final}

Here's the whole system.

{{figure: map}}

What's the same for everyone is shared, in template storage. What's Ilse's is kept, on the disk service. What runs it can be thrown away. Two flows go through it. The first is a new environment.

{{figure: flow-create}}

The second is an ordinary evening and the morning after, on another laptop.

{{figure: flow-return}}

If the server dies in the middle of a pause, there's no whole memory to load. The machine then starts from its disks.

{{figure: stores}}

## In the interview {#interview}

Say early that a machine holds two opposite things: a huge part that's the same for everyone, and a tiny part that exists nowhere else. Here's one way to use the time.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how long they may wait, what a dead server may lose, who we protect from whom |
| 10 | Steps 1 to 3: a virtual machine each, setup ahead of time, a shared disk |
| 12 | Steps 4 to 6: disks off the server, one writer, one way in |
| 8 | Steps 7 and 8: closed paths, and no lasting keys |
| 10 | Steps 9 to 11: pausing, knowing when, and a new template |

Expect a push on one of these. What if the silent server is alive? What does a pause do to a running test? How does a security fix reach an environment that's a month old?

Do each sum where it decides something: the setup and the copy against the wait, and the hours used against the hours paid.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one unpushed file through a week.

1. The work moved to a server, in a virtual machine that Ilse fully controls.
2. Setup takes too long to wait for, so a builder does it at night.
3. The finished disk is too big to copy, so everyone reads one and stores only their changes.
4. The changes live on a disk service, so a dead server takes no saved file.
5. A server that only looked dead can't write any more, because its number is old.
6. A gateway finds the environment by name, from any laptop.
7. No path leads from one environment to another.
8. No lasting key lies inside for a script to find.
9. A paused machine saves its memory, and gives its server back.
10. People and their commands decide when, and connections don't.
11. A new template replaces the system disk, and the work disk stays.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### More people on each server {#pack-tighter}

Each environment has {{box_mem_gb}} of memory and {{box_cores}} set aside, and most of that sits idle. Why not promise the same room twice?

For cores, we can. If everyone builds at once, each build runs slower, and nothing breaks.

For memory it's dangerous. A server filled by what people use now would hold {{pack_count}}. Together they may ask for {{pack_owed}}, as {{fig:memory-promised}} shows. When it runs out, somebody's machine has to be stopped, in the middle of their work.

{{figure: memory-promised}}

So share the cores two or three times over, and don't promise memory twice. Memory is then what fills a server, so buy servers with more of it. And offer smaller sizes, picked from what each engineer used last week.

### Nine on Monday morning {#nine-oclock}

At night about {{night_running}} are running, on {{servers_night}} at best, once they're gathered. By mid-morning there are {{running_peak}}, on {{servers_peak}}. Most people come back within about {{rush_min}}, and a server takes {{server_ready_min}} to switch on. So waiting for the click is too late.

{{figure: morning-curve}}

Switch servers on ahead of the curve, using the same weekday in past weeks. If people came back evenly, {{ahead}} would have to be starting at any moment. They don't come evenly, so keep some spare. Each new server loads the blocks that most starts read before it takes anyone.

If there's still no room, people wait in the order they clicked, and see their place in the line and a time. A paused environment goes before a new one, because its owner was promised less waiting.

### Getting yesterday's file back {#undo}

Three copies protect Ilse from a broken storage machine, and not from herself. If she deletes `rounding.py`, all three delete it.

So the disk service takes a **snapshot** of each work disk every hour while it's in use. That's a copy of the disk as it was at one moment. It stores only the blocks that changed since the last one.

{{figure: hourly}}

To get a file back, open the snapshot as the work disk of a second environment, and copy the file over. Don't put the whole disk back, because everything done since would go. We also send each snapshot to a second building. If the first is lost, Ilse loses up to about an hour of work, and people should know that.

### When a part of ours is down {#part-down}

**The control service.** Machines go on running and open connections stay open. Nothing new starts, and nothing wakes. When it comes back, it hasn't heard from any server for a while. So it first listens for a full {{silent_s}} before it calls any of them dead.

**Many servers silent at once.** That's almost surely our network and not the servers. So above a set number, the control service stops and calls a person.

**The disk service.** Saves fail, and the editor says so and keeps the text. Nothing may pretend to be saved.

**Template storage.** Running machines need it too, because a block arrives only when something first reads it. So it keeps several copies of each block. If it's all down, a program that reads a missing block waits, and new environments can't start.

**Memory storage.** If a save fails, the machine simply goes on, and its row goes back to "running". Someone already paused can wait, or start from the disks without their terminals.

**The table.** It has a standby copy, updated before each write counts as done. A standby that lost the last writes could give out a number twice, and then two copies could write.

### An engineer on the other side of the world {#far-away}

Typing in the editor feels the same from anywhere, because the editor draws each letter itself. A terminal doesn't. Each key goes to the machine and back before it shows.

{{figure: far-terminal}}

So run servers, disks and gateways in a few regions, and copy each new template to all of them. When an engineer moves, pause the environment, copy its layers to the new region, and start it there from its disks. The row names the region, so the environment's name stays the same.

### What an environment may send out {#going-out}

Step 7 left the public internet open. So the bad script can't read Ilse's files, but it can send Kofi's own code to a stranger.

Two things narrow this. First, keep a copy of the public packages inside the company, and install from there. New versions wait a few days before they're offered, and known bad ones are blocked.

Second, send all other traffic out through a proxy, a server that passes requests on. It keeps a list of allowed sites and a record of where traffic went.

Neither is complete, since code can leave through a site that's on the list. The record then shows which environment sent it, and when. How strict to be depends on the repository: ledger holds payment code, so its list is short.

### When an engineer leaves, or forgets {#leaving}

When someone leaves, their sign-in ends, and the credential service gives no more tokens. Connections already open don't notice that. So the gateway also closes the open ones, and the environment is paused.

The work disk is kept for a set time, since it may hold unpushed work that the team needs. Environments are also forgotten. After a few months unused, ask the owner, then delete. Each environment's layers, snapshots and saved memory are encrypted with its own key. Destroying the key deletes all of them at once, the copies in the second building too.
