## The question {#question}

Design a hub that connects the lights, locks, cameras and heating of a house. The devices come from many makers, and people control them from a phone or by voice. A lock command must never be lost, or move the wrong door. And the house must keep working when the internet is down.

{{figure: question}}

Maya and Leo live in such a house, with the same smart lock on the front door and the back. At 22:00 Maya is in bed, and taps Lock for the front door. We'll follow that tap until the bolt moves.

Here's a puzzle to keep in mind. The app says "Locked". How could the front door be open anyway? The steps below find one way after another.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What has to work when the internet is down? | Everything you do at home from a phone, and every rule the house runs. Control from outside, and by voice, may stop. |
| If a tap can't be carried out, should we keep it for later? | No. Do it within {{deadline_s}}, or say that we couldn't. A door must never open hours later. |
| May we refuse a lock that isn't good enough? | Yes, we test each model. A lock must report its bolt and whether the door is shut. It must refuse a command that is repeated, older than the last one, or too late. |
| Should voice be able to unlock a door? | It can lock. Unlocking needs a phone. |
| How do people get in if the hub is broken? | With the key or the keypad on the lock. Those never need us. |
| Do cameras record? | Yes, and you can watch live. But video must not slow the locks down. |
| How many homes? | {{homes}}, each with one hub and a few dozen devices. |

So each lock command is carried out on the right door, in time, or the person is told it wasn't. The app shows what each device is really doing. And strangers stay out, even if they break into our own servers.

We're not building the locks and lamps themselves, spotting faces in camera video, or calling the police when an alarm sounds.

## Step 1: Lock the door with the internet down {#home-hub}

The simplest design sends Maya's tap to our server. The server sends it down a line that the lock keeps open to us. Tonight the internet is down, so her tap can't reach a door ten steps from her bed.

{{figure: two-ways@far}}

> Think first: Maya is at home and the internet is down. What should her tap on Lock go through?

Put the server in the house. The hub is a small computer at home that is always on. It talks to the devices by radio, and to phones over the home Wi-Fi.

{{figure: two-ways@near}}

The hub keeps the list of devices on its own disk, so it asks nobody.

| Option | Verdict |
|---|---|
| Each phone talks straight to each lock by Bluetooth, a radio that reaches a few metres | Works at a cost: only near the door, no other phone hears of it, and nothing runs when no phone is home |
| A hub in the house | Our pick |

This is called **local control**: what happens in the house is decided in the house. Nothing inside the house waits for our servers.

It costs a box in every home. When the box breaks, no phone can control anything. The key and the keypad are part of the lock, so people still get in and out.

This hub knows one model of lock. The house also has lamps, heating and a camera.

## Step 2: Speak every maker's language {#many-makers}

To lock a door, its maker's message says `bolt: 1`. The lamp comes from another maker, and counts brightness from 0 to 255. The heating comes from a third, and wants 20.5 degrees sent as 205. The camera, from a fourth, wants `stream: start`.

> Think first: Four makers, four ways to say things. Where should the differences live?

Not in the app, or every phone would have to know every maker.

Choose our own small set of words instead, one for each kind of device. A lock is locked or unlocked. A light has a brightness, and heating has a target temperature. The app uses only these words.

The differences go into an **adapter**, a small program on the hub. It translates our words into what one maker's device expects, and translates the answers back.

{{figure: translate}}

In {{fig:translate}}, the app says 40% for the lamp, and the lamp's adapter sends 102, which is 40% of 255.

A new maker means one new adapter. The app and the rest of the hub stay as they are. And if one adapter crashes, the hub starts it again without touching the others.

Many devices follow a shared standard, such as Zigbee, a low-power radio for the home, and one adapter serves them all. We write and test one more for each maker that doesn't.

Our words cover what most devices do. Something only one lamp has, such as a party mode, needs an extra setting of its own.

Now both door locks obey the same word, "locked". What makes sure the right one moves?

## Step 3: Reach the right door {#right-door}

The radio gives each device a short number, to save space in its messages. The front door's lock had number 7. Then it sat with dead batteries for a week, and the radio gave 7 to the new lock on the back door.

Maya taps Lock for the front door, and the hub sends the command to number 7. The back door's bolt turns, and the app says the front is locked.

{{figure: wrong-door@by-number}}

> Think first: Two locks of the same model hang in one house. How do we make sure a command for the front door can never move the back door?

Radio numbers can change, and so can names. So neither may decide which door moves. Each lock needs something of its own.

That comes from **pairing**. When a lock is added, Maya scans the code printed on it. The hub and that lock then agree on a secret key that no other device has.

The hub saves the lock on its list, under an id that never changes, with its key. "Front door" is only a label on that id.

From now on, the phone sends the id. The hub **seals** the command with that lock's key: it scrambles the message, and only the same key can open it.

{{figure: wrong-door@by-key}}

In {{fig:wrong-door}}, the radio still takes the message to the back door. That lock can't open it, so nothing moves. The lock's answers are sealed with the same key, so the hub also knows which door is speaking.

Maya may still scan the back door's code and type "Front door". So adding a lock ends with a test. The hub turns the bolt, and she confirms which door moved.

The cost is a minute at the door for each lock, and again when a lock is replaced.

Now the command can only move the front door. But did it?

## Step 4: Say "locked" only when the door is shut and bolted {#bolt-says}

Leo left the front door standing open a hand's width. The hub sends the command, and the app shows "Locked". Maya goes to sleep with the door open.

{{figure: bolt@sent}}

> Think first: The hub has sent "lock" to the front door. When may Maya's phone say "Locked"?

Sending isn't doing. And a bolt that is out doesn't lock an open door.

| Option | Verdict |
|---|---|
| Say "Locked" as soon as Maya taps | Breaks: nothing has been sent yet. For a lamp that's fine, for a door it isn't |
| Say "Locked" when the bolt is out | Breaks: a bolt slides out just as well beside an open door |
| Say "Locked" when the lock feels the door shut and the bolt out | Our pick |

So each lock we support has two sensors. One feels where the bolt is, and one feels whether the door is shut. When a command arrives, the lock checks the door first. The bolt turns only if the door is shut.

Then it sends an **acknowledgement**, its answer after it has acted: which command this was, where the bolt is, and whether the door is shut.

{{figure: bolt@reported}}

Until that answer comes, the app says "Locking...". It says "Locked" only for a door that is shut and bolted. Otherwise it says what's wrong: "The front door is open", or "The front door is jammed" when the bolt hits the frame.

The hub saves what the lock reported as the door's state, never what we asked for.

The cost is a second sensor at each door, and a few seconds of "Locking...". The lock sleeps to save its batteries, and wakes once a second to listen. Then the bolt needs time to turn.

All of this works when the lock answers. What if it doesn't?

## Step 5: Keep a tap until the lock answers {#keep-trying}

The microwave is running, and the radio loses the message. The lock never heard it, and the app says "Locking..." for ever. Or the hub's program restarts just then, and forgets that Maya ever tapped.

> Think first: The radio loses the message, or the hub restarts in the middle. How do we make sure Maya's tap isn't forgotten?

Write the tap down before doing anything with it. The hub saves each command on its disk, in a **command queue**. That is a list of commands waiting to be done, with one line for each lock. Only then does it tell the phone "working on it".

It sends the command, and sends it again every {{retry_s}} until the lock answers. Then it marks the command done. After a restart, the hub reads the list and carries on.

{{figure: resend}}

Why {{retry_s}}? A shorter wait could send copies while the bolt is still turning. At a slow moment, the message takes {{message_s}}. The lock may need {{listen_s}} to listen, the bolt turns for {{turn_s}}, and the answer takes another {{message_s}}. That's {{slow_try_s}}. We leave {{margin_s}} to spare, and step 7 will use one of them.

The phone keeps its taps in the same way. It gives each tap an id, and sends the tap again if the hub doesn't reply. The hub knows the id, so one tap stays one command.

A lock gets one command at a time. A newer tap takes the place of an older one still being tried. Otherwise the bolt would go in and out to please them both. Whoever made the older tap is told.

Each command costs a write to disk, which takes a few thousandths of a second. The real cost is that the same command can now reach the lock twice. What does a second copy do to the door? And how long do the hub and the phone keep trying?

## Step 6: Ignore an old command that comes back {#newer-only}

On another night, Maya taps Unlock by mistake at 22:00:00. That message is held up in a smart plug in the hall, which passes messages on for the radio. The hub hears nothing, so it sends a copy {{retry_s}} later. The copy arrives at 22:00:07, and the bolt goes in.

Maya sees her mistake and taps Lock. That arrives at 22:00:12, and the bolt goes out. Then, at 22:00:15, the held-up Unlock arrives, and the door opens again.

{{figure: stray-copy@no-number}}

> Think first: The hub sends the same command again when it hears nothing. How do we stop an old Unlock from opening a door that was locked after it?

Give the lock a way to tell old from new. The hub numbers the commands of each lock, counting up: her Unlock is 41, and her Lock is 42. Every copy of a command carries the same number.

The lock remembers the last number it obeyed, and keeps it through a change of batteries. It obeys a higher number. The same number or a lower one moves nothing. The lock just answers with where its bolt is now.

{{figure: stray-copy@numbered}}

In {{fig:stray-copy}}, the lock had last obeyed 40. So 41 is new, and the bolt goes in. Then 42 is new, and the bolt goes out. The late copy of 41 is lower than 42, so nothing moves.

This is **idempotency**: doing the same command twice has the same effect as doing it once. Our commands also name the end, "be locked", and never "turn the other way". That alone wouldn't stop the late 41.

The hub can't do this check for the lock, because the late copy has already left the hub and its adapter. The radio can't do it either. It drops repeats of its own messages, but to the radio, a command sent again is a new message.

That's the cost. We can't add this to a lock that lacks it, so we test each model before we support it.

An old command can't undo a newer one now. But what if there is no newer one?

## Step 7: Give up before a tap gets dangerous {#too-late}

At 18:00 Maya taps Unlock, to let the cleaner in. The lock's batteries are dead, so the cleaner uses a key, and later locks up with it.

At 20:40 Leo puts in new batteries and goes out. Five minutes later the lock is back on the radio. The hub's next try gets through, and the door unlocks itself on an empty house.

{{figure: late-unlock}}

> Think first: The lock's batteries are dead, and the hub keeps trying to unlock. How long should it go on?

A lock command is a wish for *now*. So each one gets a **time to live**: how long it may still be carried out.

| Option | Verdict |
|---|---|
| Keep trying until it works | Breaks: the door opens hours later, when nobody is waiting for it |
| Keep a late Lock, and drop a late Unlock | Works at a cost: safer, but a late Lock shuts out someone who just stepped into the garden |
| One short deadline for both, and always say how it ended | Our pick |

The deadline is {{deadline_s}} after the tap. The phone writes the time of the tap and its deadline on the tap, by the hub's clock, which it learned when the two last spoke. At the deadline, the phone stops sending too. So a phone that finds the Wi-Fi again hours later doesn't bring the old Unlock with it.

That leaves the copy already on its way. Only the lock can refuse that one. But new batteries reset a lock's clock, so it can't read our deadline.

So every try now starts with a question. The hub asks the lock for a fresh one-time code, and sends it back with the command. The lock makes each code up. It works once, and only for {{code_life_s}} by the lock's own timer.

Without a working code, the lock obeys nothing. New batteries wipe its codes too, because it keeps them only in memory.

{{figure: held-up}}

In {{fig:held-up}}, the plug holds a copy for longer than the code works, so the lock refuses it.

We still need the number, because a code can outlive a change of mind. Say Maya's Unlock gets its code and is held up. Three seconds later she taps Lock, which gets a code of its own. A new code doesn't end an older one, or a request that arrives twice would spoil a good try. So when the Unlock arrives after eight seconds, its code still works. Only its lower number tells the lock that it's old.

{{figure: deadline}}

The hub sends only in the first {{send_window_s}}. That's enough for {{tries}}, {{retry_s}} apart, while Maya is still looking at her phone. Asking for the code adds {{ask_s}} to a slow try, because the lock stays awake for the command. So a slow try takes {{coded_try_s}}, and still ends before the next one starts.

Every code the hub sends was given out before it stopped sending. So the last of them is dead when the deadline comes, and after that no copy can start the bolt. In the last stretch, the hub only asks the lock where its bolt is.

Then she's told how the tap ended: "Locked", or "The front door didn't answer. Last heard: locked, at 17:52." If the hub can't reach her phone, the phone says so itself: "Your home didn't answer. We don't know if it locked." After a restart, the hub closes every command whose time has run out.

That's what "never lost" means here. The tap is done in time, or she is told.

It costs one more short trip before each try. And sometimes the tap would have worked a minute later, and she has to tap again.

Every command now ends well, or is known to have failed. But not everyone who moves the bolt sends a command.

## Step 8: Notice when someone turns the key {#by-hand}

At 22:10 Leo turns the front door's key from inside, and takes the bins out. No command was sent. Maya's phone still says "Locked".

{{figure: leo-turns@turned}}

> Think first: Leo unlocks the front door by hand. How does Maya's phone find out, and should the hub lock it again?

The sensors don't care who turned the bolt. So the lock reports every change, whoever made it, and repeats the report until the hub answers. Reports are numbered too, and the lock keeps the count through new batteries. So a late report can't replace a newer one.

{{figure: leo-turns@told}}

The hub keeps the newest report as the door's only state, and sends it at once to every open phone. A phone that was asleep asks the hub for the whole list when it wakes.

The hub doesn't lock the door behind Leo, who is outside without his keys. The last person at the door wins. The price is a door that stays unlocked until a person or a rule locks it.

So a turn by hand ends a command that is still waiting for that lock, and its sender reads "Someone turned the key". The lock also cancels every code it gave out, so a copy already on its way moves nothing. It gives no new code until the hub has its report. We test each model for that too.

One kind of silence is left: a lock whose batteries die. It can't report that. So each lock also sends a **heartbeat**, a short "still here, bolt out", every {{check_in_min}}.

{{figure: silence}}

After {{quiet_min}} without one, the screen stops saying "Locked". It says "Not heard from since 21:40".

One missed heartbeat can be radio noise, and three in a row is more likely a lock in trouble. Changes don't wait for a heartbeat, so a longer gap only delays the news of a dead lock. A shorter one drains its batteries.

Until then, a dead lock still shows its last word, so the screen always gives the time of it.

The hub now knows the truth about every door, or says that it doesn't. Who uses that while everyone is asleep?

## Step 9: Lock up at 23:00 with no internet {#rules-at-home}

Maya set a rule: at 23:00, lock the front door if it isn't locked. The internet went down at 21:00. The rule still has to run.

> Think first: The internet has been down since 21:00. Where must the 23:00 rule live, and what does it need to run?

Not on our servers, which can't reach the house tonight. A copy on the hub for bad days wouldn't help much. Two places would decide, and when the line comes and goes, a rule could run twice or not at all.

So the rules always live on the hub's disk, and a **rule engine** on the hub runs them. A rule has three parts: what starts it, what must be true, and what to do. A time or a change can start it.

```json
{
  "rule": "lock up",
  "starts": { "at": "23:00", "no_later_than": "06:00" },
  "if": { "device": "front door", "is_not": "locked" },
  "do": { "device": "front door", "be": "locked" }
}
```

The hub already has all it needs: a clock with its own battery, the state of every device, and the command queue. At 23:00 the rule reads the front door's state. A lock we haven't heard from counts as not locked. If the door isn't locked, the rule writes a Lock command, just as a tap would.

{{figure: lock-up-rule}}

So the command gets a number, a deadline and an answer too. Any answer but "locked" makes the hub beep. On other nights it also alerts the phones outside, but tonight it can't reach them.

A restart at 23:00 must not run the rule twice, or skip it. So the hub saves two things in one write to its disk: the command, and the rule's last run. The run is dated by the time it was *due*, so a late start still counts as tonight's.

If the door was already locked, the hub saves the run alone. Without that, a restart at one in the morning would find no run and start the rule late. Leo, who had stepped out at half past eleven, would be locked out.

After a restart, the hub looks for tonight's run. If it's there, the rule is done. If not, it may still start until six in the morning.

Rules are limited to what the house can know, so one that needs the weather forecast uses the last one the hub fetched. And two rules can set each other off. The hub stops a rule that runs many times in a minute, and says so.

The house now runs without us. But Maya isn't always at home.

## Step 10: Lock the door from a train {#from-away}

Maya is on a train and wants to check the front door. Her phone can't call the hub. The home's router, the box that joins the house to the internet, blocks calls that come in from outside.

{{figure: calls-out@blocked}}

> Think first: The home's router blocks every call from outside. How does Maya's tap on the train reach the hub?

Let the hub make the call. When it starts, it connects to a **relay**, a server of ours that only passes messages on. It keeps that connection open. Calls going out are allowed, and answers come back on the same line.

{{figure: calls-out@held-open}}

Maya's phone calls the relay too, and the relay passes her tap down the hub's line. From there it's an ordinary tap. A voice speaker's tap comes the same way.

Opening a door in the router would work too, but then anyone on the internet can call the hub. And if the hub asked our servers every few seconds, each tap would wait for the next question.

The relay keeps nothing. If the hub's line is down, it says at once "Your home is offline", and the tap is over.

The way is longer now, so taps can arrive out of order.

Maya's Unlock gets stuck on the train for eight seconds. Meanwhile Leo taps Lock at home. Then hers arrives, still inside its deadline. By arrival it's the newest, so it would get the higher number and open the door.

So the hub goes by when each tap was *made*, and that time is already written on it. It refuses a tap older than the newest tap, or turn of the key, that it knows for that door. Maya reads "Leo locked it after you". The hub also refuses a tap past its deadline, or one that asks for more than {{deadline_s}}.

We now run servers that hold a line open for every home. When they're down, nobody can reach home from outside. The house itself doesn't notice.

But our relay can now pass an Unlock to every front door. What if a stranger gets into it?

## Step 11: Keep strangers out, even from our servers {#strangers}

A stranger steals a password from one of our engineers, and gets into the relay. They send "Unlock the front door" down every line it holds. Each hub trusts the relay, so each door opens.

{{figure: stolen-relay@trusted}}

> Think first: A stranger controls our relay. How do we make sure they still can't open a single door?

| Option | Verdict |
|---|---|
| Encrypt the line from the phone to the relay, and from there to the hub | Breaks: the stranger sits where those lines end, inside the relay |
| Ask our servers whether Maya may do this | Breaks: the stranger is in our servers. And with the internet down, nobody answers |
| The phone signs each tap, and the hub checks it | Our pick |

The relay may carry a command, but it must not be able to make one. That starts when a phone is added. It happens at home, and only after someone presses the button on the hub. So a hacked TV on the Wi-Fi can't add itself.

The phone then makes a pair of keys that belong together. The private key never leaves the phone. The hub puts the public key on its access list, which says who may do what, to which door. In return, the phone saves the hub's own public key. So each can check later that it's talking to the other.

Now every tap carries a **digital signature**. It's a mark that only the private key can make, and the public key can check. It covers the whole tap: the door's id, lock or unlock, the tap's id, its time and its deadline. Change one of them, and the mark no longer fits.

{{figure: stolen-relay@signed}}

The hub checks the signature before anything else. The stranger has no key on any list, so every hub refuses. Could they send one of Maya's old taps again? The hub remembers each tap's id until its deadline, and after that the deadline refuses it.

The answers need care too. Unsealed, they'd tell the stranger which houses stand unlocked. And an old "Locked", sent again, could hide an open door.

So the phone and the hub encrypt everything between them. They agree on a fresh key each time they connect, so yesterday's "Locked" doesn't open with today's key.

To agree on it, each makes up a secret, and sends only a number computed from it. From its own secret and the other's number, each works out the same key. The relay sees both numbers, but can't get the key from them. And each side signs its number, so the stranger can't swap in one of their own.

A stranger in the relay can still block messages, and then the app says "Your home didn't answer". They can hold one back, so the app shows how old its news is. And they see which homes talk, and when. They can't open a door, read its state or fake it.

The price is that we can't help either. If Maya loses her phone, she has to add a new one at home. And whoever can change the hub's own software can do anything. So updates are signed too, with a key that the relay can't reach.

## The final design {#final}

Everything but the phone, the voice service, the relay and the devices runs on the hub.

{{figure: map}}

Two paths run through it. The first is Maya's tap from the train, end to end.

{{figure: flow-away}}

The home service decides whether the tap counts, and the queue remembers it. The lock has the last word on what moves.

The second is that night at 23:00, with the internet down.

{{figure: flow-night}}

Here's what the hub keeps on its disk.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what's hard here: a command that is lost, repeated, late or sent to the wrong door. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what works offline, late commands, which locks we accept |
| 8 | Steps 1 to 3: a hub at home, adapters, the right door |
| 17 | Steps 4 to 7: the lock's answer, the saved command, its number, its deadline |
| 7 | Steps 8 and 9: a turn by hand, and the rules |
| 8 | Steps 10 and 11: reaching home from outside, and a stolen server |

Say early what "never lost" can mean. No design can promise that the bolt will turn. Yours can promise that the person hears how it ended.

Don't open with arithmetic. {{homes}} sounds like a lot, but each has its own hub, and no hub is busy. The sums that decide something are waits, in steps 5, 7 and 8.

Expect a push on one of these, all answered under Go deeper.

- The lock did the work, but its answer was lost. What does the app say?
- A lock can't remember a number. Do you support it?
- The hub dies. What happens to the house, and to its keys?
- A relay dies. What happens to its homes?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one tap to the bolt, and fixed each place where it got stuck or went wrong.

1. No internet: a hub in the house.
2. Many makers: an adapter for each.
3. The wrong door: a secret key for each lock.
4. "Locked" too soon: the lock's own answer.
5. A lost message: save the tap, then send until it's answered.
6. A copy that comes back: a number the lock checks.
7. A tap too late: a deadline and a one-time code.
8. A turn by hand, or a silent lock: reports and a heartbeat.
9. Nobody awake: rules on the hub.
10. Nobody home: a line the hub opens to a relay.
11. A stranger in the relay: signed taps and sealed answers.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these after the core.

### When we can't tell if it locked {#cannot-tell}

The lock turned its bolt, and then its answer was lost. The hub can't tell that from a command that never arrived.

Asking solves most of it. "Where is your bolt?" moves nothing, so it's safe to repeat. The answer also gives the last number the lock obeyed. The lock saves a number just before it acts on it. So if that's our number, the command arrived, and the sensors say whether it was done.

If the lock stays silent, we don't know, and the app says that. It never guesses. If the answer turns up after the deadline, the screen changes to what the lock says.

{{figure: endings}}

{{fig:endings}} has every way a command can end, and Maya reads a different sentence for each.

Batteries can die in the middle of a turn. With new batteries, the lock looks at its sensors before anything else, and reports a bolt that is half out as jammed.

The hub counts a deadline with a timer that only runs forward. Someone may set the clock on the wall, and a deadline must not move with it. Only rules go by the wall clock.

### Locks that can't count {#cannot-count}

Some locks can't remember a number, or have no one-time codes. Waiting helps a little. After an Unlock, the hub waits until old copies are likely gone, and only then sends a Lock. But nobody has promised us how long a plug may hold one.

So we could support such a lock for locking, and leave Unlock off. An old copy could then only lock a door. That can still shut someone out, and the app says so when the lock is added.

Other locks answer only to their maker's servers. With the internet down, they don't answer at all. And their maker can open the door, whatever our access list says. Those we don't accept.

### When the hub dies {#hub-dies}

The key, the keypad and the wall switches still work. The app and the rules stop. A small battery carries the hub through short power cuts.

A dead hub may take its disk with it. So every night the hub sends a backup to our servers: the devices with their keys, the access list and the rules. It's encrypted with a long recovery code that only the household has, so we can't read it.

A thief may take the hub, and its disk holds every lock's key. So the disk is encrypted, and its key sits in a secure chip that never gives it out. Even then, the running hub obeys only the phones on its list. Until a new hub is in, a careful family takes the batteries out of its locks and uses the key.

{{figure: new-hub}}

The backup doesn't know today's commands. If the new hub counted on from last night, a lock could refuse its commands as old. So it asks each lock for the last number it obeyed, and goes on from that.

Then it gives each lock a new key. Otherwise the old hub, stolen or repaired by someone, could still talk to the doors. The new hub also makes its own pair of keys. So each phone meets it once at home, with a press of its button.

### Where the camera's video goes {#camera-video}

One camera's video is {{video_over}} what the locks' radio can carry in all. So video goes over the Wi-Fi, and never through the command queue.

{{figure: camera-path}}

The hub cuts the video into clips on its own disk. Clips get a fixed share of it, and the oldest go first. So the command queue always has room.

To watch live, Maya's phone and the hub try to connect straight to each other. When their networks don't allow it, a separate video relay carries the stream, and can't read it.

If Maya wants clips kept outside the house, in case a thief takes the hub, the hub encrypts them before they leave. Her phones have the key, and we don't.

### Locking by voice {#by-voice}

Maya says "Lock the door" to a speaker in the kitchen. The voice service, which runs outside the house, turns the sound into our words: one device, one command. It signs the tap with its own key and sends it to the relay. Maya linked it at home, so it and the hub have each other's public key, just like a phone. And it has its own line on the access list.

{{figure: which-door}}

With two doors, the service asks "Front or back?" and never picks one. It answers "Locked" only when the hub has the lock's report.

Voice may lock, but not unlock, because someone could shout through the letterbox or play a recording. The hub enforces that on its own list. So even a stranger inside the voice service could only lock doors.

With the internet down, voice stops, as the scope allows.

### Serving a million homes {#million-homes}

Each home keeps one line open to a relay. One relay holds {{lines_per_relay}} with room to spare, so {{homes}} need {{relays}}, with the spares counted.

A phone has to find the relay that holds its home's line. When a hub connects, its relay writes "this home is here" in a small shared directory. The phone's relay looks there and passes the tap across.

When a relay dies, its {{lines_per_relay}} are cut at the same moment. If all those hubs call again within one second, that's far more than the other relays can set up.

{{figure: come-back}}

So each hub waits a random time of up to a minute before it calls. That brings the rate down to {{spread_rate}}, against the {{others_accept}} that the others can take.

A relay can also go silent without cutting its lines. So each hub checks its line every {{ping_s}}, and gives up on it when no reply comes within {{ping_wait_s}}. At worst, people outside see "Your home is offline" for {{dark_s}}. At home, nobody notices.

If every relay drops at once, a minute isn't enough: {{all_rate}}, against the {{all_accept}} that all of them can take. So a hub that can't get through doubles its longest wait each time.

### Two taps at once, and one tap for all {#at-once}

Maya taps Lock and Leo taps Unlock within the same second. Their phones know the hub's clock only to within a fraction of a second, so neither was clearly first. The later tap time wins, and if they're equal, the one the hub saves last.

Either way, both phones end up showing the same state, and the one who lost reads who changed it.

"Good night" locks both doors and turns off the lamps. The hub makes one command for each device, with the locks first. Each has its own number, deadline and answer.

If the back door is open, the front door still gets locked. The screen then says "Front locked. The back door is open." We don't undo the front: a half-locked house beats an open one.

### Guests, lost phones and updates {#guests-updates}

The cleaner comes on Tuesday evenings, and Maya is tired of letting her in. So her phone gets its own line on the access list: unlock the front door, Tuesdays from five to eight. The hub checks that by its own clock, so it works offline too.

After the first phone, adding another takes the button on the hub and a yes from an owner's phone. So a guest left alone with the hub can't add themselves. With no owner's phone left, the recovery code stands in for the yes.

If Leo loses his phone, Maya takes it off the list, at home or from outside. From then on the hub refuses its taps. Until then, the app's own check helps: it asks for a fingerprint before every Unlock.

The home Wi-Fi isn't trusted either. Taps there are signed and encrypted just like the ones through the relay.

Updates to the hub are signed, and the hub checks that before it installs one. They go to a few homes first, then to more. The hub keeps its old version, and goes back to it if the new one doesn't start.
