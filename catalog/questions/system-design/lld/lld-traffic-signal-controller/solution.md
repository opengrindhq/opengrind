## The question {#question}

Design the traffic lights of one junction where four roads meet. Each light goes green, yellow, red, in a set order, and two roads that cross must never both be allowed to go. People on foot can ask to cross, and later the order of the greens will change while the lights are running.

{{figure: junction}}

The roads are called N, S, E and W. North and south go together, then east and west.

Nora drives in from the north. Eli waits on the east road. Priya stands at the kerb and wants to cross on foot.

We'll keep the times tiny, so that every second fits on one line. A green lasts 4 seconds and a yellow 2. Then every light is red for 1 second, and the other two roads get their turn.

Here's one problem to keep in mind. It's second 5. Nora's light is yellow, and she is driving through.

In that same second, Priya presses the button. And the council sends a new order of greens: north alone, then south alone, then east with west. {{fig:same-second}} shows what we don't know yet.

What do the four lights show at seconds 6, 7 and 17? Step 10 answers it.

{{figure: same-second}}

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What are the roads called, and which go together? | N, S, E and W, exactly as written. N goes with S, then E with W. Any other name gets the empty string. |
| In what order do the lights change? | Green, yellow, then all four red for a moment. Then the other two roads do the same, and it repeats. |
| Do I read a clock? | No. Every call brings the time, in whole seconds from 0, and calls come in time order. |
| At the exact second a colour ends, which one shows? | The next one. |
| What if a length makes no sense? | A green or yellow under 1 counts as 1. The all-red time may be 0, and anything below counts as 0. |
| Will anything interrupt the cycle? | Yes. First a button for people on foot: 10 seconds of walk, with every car stopped. Later, a new order of greens. |
| Which orders are allowed? | Each road exactly once, and only opposite roads together. Any other is refused with false. |
| Can two calls arrive at once? | Design for one at a time. Then be ready to say what breaks with two. |

So we build four things.

- The lights run through their colours, for ever.
- Anyone can ask what one light, or all four, show at a given second.
- A press on the button brings a walk, with every car stopped.
- A new order of greens can be given while the lights run, and an unsafe one is refused.

Three promises sit above the rest. Two roads that cross never show green or yellow in the same second. Nothing that arrives can cut a yellow or the all-red moment short. And a bad name, length or order never throws.

We leave out the lamps and their wiring. We also leave out sensors, turn arrows, ambulances and night mode, which come back as changes at the end.

## Step 1: Give the green to a group of roads {#light-groups}

Nora comes from the north and Eli from the east. One of them must wait, and no code knows which.

> Think first: What should the design store, so that N and E can't both be green?

The first idea most people have is a light object for each road, with its own colour. {{fig:colours}} shows the trouble on its left side. Four free colours allow every mix, the bad ones too, and nothing stops N and E from both being green.

So don't store the colours. Store whose turn it is.

{{figure: colours}}

Roads that go together make one group, called a **phase**. N with S is one phase, and E with W is the other. A small class, Phase, holds its roads and answers one question: is this road one of mine?

{{code: Phase}}

A second class, Machine, holds the list of phases, and the number of the one that's running. A light is then worked out when someone asks. It's green if its road is in the running phase, and red if not.

Only one phase runs at a time, so two phases can't both be green. No code has to check that.

A single flag, "is it north and south's turn?", would be just as safe for two turns. But it writes the roads into the code, and a third turn has no value to use.

{{figure: map@light-groups}}

This is only as safe as the groups. A phase that held both N and E would turn both green. For now we write the two phases ourselves, and step 9 checks them.

There's a nearer problem. When the turn passes to E and W, their light goes green in the same second that Nora's goes red.

## Step 2: Empty the junction before the next green {#all-red}

The turn passes at second 4. Nora is in the middle of the junction when her light flips to red. Eli gets green, and drives at her.

> Think first: Nora is in the middle of the junction when her turn ends. What must happen before Eli gets green?

A turn needs an ending. First a yellow, which tells drivers to stop if they can. Then a short time when all four lights are red, so the last car can get out. That time is called the **clearance**.

{{figure: crossing}}

Is the yellow enough? Not on its own. A car may still enter on the last second of yellow, and it's inside when Eli starts. We were told that a clearance of 0 is allowed, but whoever sets it takes that risk on purpose.

So each phase now goes through three steps: green, yellow, clearance. The machine remembers two things, the phase and the step it's in. {{fig:step-lights}} shows what the lights say in each.

{{figure: step-lights}}

A light shows the step's colour when two things are true: its road is in the running phase, and the step is green or yellow. Otherwise it's red.

Look at the last column. The clearance needs no rule of its own. No road is going, so all four lights are red.

Could "all red" be a third phase, with no roads in it? It shows the right lights. But then the list of turns holds an entry that is nobody's turn.

Safety costs time. With our lengths, no road is green in 3 of the 7 seconds of each turn.

The steps have an order now, but no times. Nothing says which step it is at second 5.

## Step 3: Remember the step and when it ends {#step-end}

Someone asks for Nora's light at second 5. The machine knows it began on green, and has no idea that the green is over.

> Think first: A question arrives for second 5. What must the machine have remembered to answer it?

| Option | Verdict |
|---|---|
| A formula: divide the time by the 14-second lap, and look at the remainder | Works at a cost: it's short, and right for every second of this cycle. But it knows nothing except the time, and we were told the cycle will be interrupted |
| A class for each step, each knowing what comes next (the State pattern) | Works at a cost: it pays when steps behave differently. Ours differ by a length and a colour |
| The step's name, and the second it ends | Our pick |

So the machine needs one more fact, the second its step ends. It starts on green, ending at 4. When a question comes at or after that second, it moves to the next step and adds that step's length. So the yellow ends at 6, and the clearance at 7.

{{figure: lap}}

{{fig:lap}} is the whole lap. "At or after" settles the exact second too. At second 4 the green is over, and N already shows yellow.

A few named steps, and a rule for what comes after each, is called a **state machine**. That's where the class gets its name.

{{figure: step-circle@steps}}

What about a thread that sleeps 4 seconds, and then changes the light? The caller owns the time, not the thread. Ask for second 0 and then for second 1000, one right after the other, and the thread is still asleep on its first green.

Here is the method that answers. Its first line moves the machine forward to now, which is `_advance` in Python. The next step finishes that part.

{{code: Machine.light}}

This has a cost. Asking for a light can now change the machine, so a question is no longer only a read. *Two callers in the same second*, in Go deeper, shows what that can break.

It works while someone asks every second. Nobody promised that.

## Step 4: Catch up one step at a time {#catch-up}

Someone asks at second 2, then not again until second 9. The green is long over, and so are the yellow and the clearance. Our code moves one step for each question, so one snapshot tells three different stories.

{{figure: one-if}}

N answers yellow. By the time E is asked, the machine has moved twice more, and E answers green. Two crossing roads are both going, in the same second.

> Think first: The last question was at second 2, and this one is for second 9. How does the machine get to the right light?

A question must move through every step that has ended before it answers. So the "if" becomes a loop. While the time is at or after the step's end, go to the next step.

```java
while (now >= ends) {
    long at = ends;
    if (step.equals(GREEN)) {
        step = YELLOW;
        ends = at + yellow;
    } else if (step.equals(YELLOW)) {
        step = CLEARANCE;
        ends = at + clearance;
    } else {
        phase = (phase + 1) % plan.size();
        step = GREEN;
        ends = at + green;
    }
}
```

```python
while now >= self.ends:
    at = self.ends
    if self.step == GREEN:
        self.step = YELLOW
        self.ends = at + self.yellow
    elif self.step == YELLOW:
        self.step = CLEARANCE
        self.ends = at + self.clearance
    else:
        self.phase = (self.phase + 1) % len(self.plan)
        self.step = GREEN
        self.ends = at + self.green
```

Each step starts where the last one ended, which is `at`, and never at "now". Say a question comes at 5, one second late, and we started the yellow then. It would end at 7, not 6, and every late question would push the whole cycle later.

{{figure: replay}}

{{fig:replay}} follows the loop. It passes the green, the yellow and the clearance, which have all ended. The next step is E and W's green, which ends at 11.

That's after 9, so the loop stops. N is red and E is green.

The machine has lived through the silence exactly as if someone had asked every second. A clearance of 0 needs nothing special either. It ends in the second it starts, so the loop goes straight through it.

So who does ask? In a real junction, a small loop asks for all four lights every second and sets the lamps. To our classes, that loop is one more caller.

The price is one turn of the loop for each step missed. A silence of a million seconds is about 430,000 turns, a small fraction of a second in memory. *A long silence, a late call and a restart*, in Go deeper, shows how to skip whole laps.

But the loop ends only if each lap moves the time forward, and the three lengths are whatever the caller typed.

## Step 5: Fix lengths that stop the clock {#lengths}

Someone sets up a junction with all three lengths 0. The first question never comes back. Every step ends in the second it starts, so the loop runs for ever.

> Think first: All three lengths are 0. What does the loop do, and where would you fix it?

You could count the turns of the loop and give up after many. That stops the hang, but what does the light show then?

Fix the lengths once, on the way in, and the loop never has to wonder. A small class, Timing, holds them. A green or yellow under 1 becomes 1, and a clearance under 0 becomes 0.

{{code: Timing}}

The fourth length, `walk`, is for step 7.

{{figure: zeros}}

Don't raise all three to 1. A clearance of 0 is allowed, and it means no all-red moment. Raising it would change a junction that someone set up correctly.

Now every phase moves the time on by at least two seconds, one of green and one of yellow. So the loop always ends. Timing never changes after it's made, so one check is enough.

Whoever typed 0 isn't told that it became 1. That's the rule we were given, but a real operator would want to know.

The lengths are safe. The road's name also comes from the caller, and nobody checks it.

## Step 6: Give the roads a class of their own {#which-roads}

Someone asks for the light of road X, and the machine says red. X isn't in the running phase, so it looks like any road that's waiting.

> Think first: Someone asks for the light of road X. Who should notice, and what comes back?

Red sounds like a safe answer. But a caller who types a small n would see red all day, and never learn why. We were told that an unknown name gets the empty string.

The machine follows the clock, and which roads there are has nothing to do with the clock. So give that fact to a class that never sees the time: Junction. It holds the list of roads, in the order they're shown, and says if a name is one of them.

{{code: Junction.knows}}

Could the machine check the name itself? It would work. But then a new rule about names opens the class where a mistake can hurt someone.

In front of both stands SignalController, the one class callers use. It asks the junction if the road exists. If not, it returns the empty string. If so, it passes the call to the machine.

{{code: SignalController.light}}

{{figure: ask-light}}

A thin class in front of others is called a **facade**. Callers know one class, and the ones behind it are free to change.

All four lights in one line is called a snapshot. The machine makes it, because the lights depend on the clock. It borrows the junction's list for the order, so that order is written once.

{{code: Machine.snapshot}}

{{figure: map@which-roads}}

It costs two more classes, and every call passes through the front.

The lap is right, for ever. But Priya is standing at the kerb, and nobody on foot ever gets a turn.

## Step 7: Let people cross when every light is red {#walk}

Priya presses the button at second 2. Nora has two more seconds of green, and then her yellow. When can Priya walk?

> Think first: Priya presses at second 2, while Nora has green. At which second may she walk, and why then?

Look along the lap for a moment when no car has green or yellow, and the last one has had time to leave. There's one in every turn, the end of the clearance.

| Option | Verdict |
|---|---|
| Turn every light red the moment she presses | Breaks: Nora's green goes to red with no yellow, and Priya walks out in front of her |
| Wait for the end of the whole lap | Works at a cost: just as safe, but Priya waits until second 14 when second 7 would do |
| Wait for the end of the next clearance | Our pick |

Why not second 6, when every light turns red? Because the clearance is there for a car that's still inside. At second 6, Nora may not be out yet.

So a press doesn't change the lights. It only leaves a note: a walk is waiting. The loop reads that note in one place, as a clearance ends. If the note is set, it clears it and goes to a new step, walk, for 10 seconds.

```java
} else if (step.equals(CLEARANCE)) {
    phase = (phase + 1) % plan.size();
    if (walkWaiting) {
        walkWaiting = false;
        step = WALK;
        ends = at + timing.walk;
    } else {
        step = GREEN;
        ends = at + timing.green;
    }
} else {  // the walk is over
    step = GREEN;
    ends = at + timing.green;
}
```

```python
elif self.step == CLEARANCE:
    self.phase = (self.phase + 1) % len(self.plan)
    if self.walk_waiting:
        self.walk_waiting = False
        self.step = WALK
        self.ends = at + self.timing.walk
    else:
        self.step = GREEN
        self.ends = at + self.timing.green
else:  # the walk is over
    self.step = GREEN
    self.ends = at + self.timing.green
```

{{figure: gap}}

{{fig:gap}} shows the press at second 2, and what follows.

- At 6, every light is red.
- From 7 up to 17, people walk.
- From 17 to 21, Eli gets his full green. Without the press it would have started at 7.
- At 24, N and S are next.

The lights in the walk need no new rule. A light has a colour only in green and yellow, so in a walk all four are red.

{{figure: step-circle}}

The formula from step 3 would show N green at second 17, because nobody told it about the walk. You could teach it to add 10 seconds for each walk so far, but then it must remember every walk.

The machine can say whether people may cross. SignalController turns the answer into the word walk or wait.

{{code: Machine.walkOn}}

The walk costs every car 10 more seconds. And it's only as safe as the clearance is long. With a clearance of 0, it starts straight after the yellow.

Priya pressed just after someone had asked for a light. A press after a silence finds the machine far behind.

## Step 8: Catch up before noting the press {#press-late}

Nobody has asked anything since second 2, and Priya presses at 8. By the clock, Eli has had green since second 7. We write the note at once, and the next question makes the loop catch up.

It finds the note at the clearance that ended at 7, before she pressed. So it starts the walk in the past. All four lights are red at second 8, and Eli's green is gone, with no yellow.

Had anyone asked at second 7, Eli would have kept his green. So the same press gives two different answers, depending only on who asked before.

> Think first: The last question was at second 2. Priya presses at 8. What must the machine do before it writes that down?

A note belongs to the second it was made. So a press does what a question does. It catches up to now first, and only then writes the note.

{{code: Machine.requestWalk}}

{{figure: late-press}}

{{fig:late-press}} runs both orders. When the machine catches up first, it's in Eli's green at 8. The walk comes at the end of his clearance, at 14.

The same order settles the close call. Press at 6, and the walk starts at 7. Press at 7, and the clearance is already over. Eli's green has begun, so Priya waits until 14.

{{figure: close-call}}

Can't we serve the press at 7 at once? No. Second 7 belongs to Eli's green, and someone who asked at 7 has already been told that E is green.

The note is one flag, not a count. A second press while it's set returns false and changes nothing, because one walk serves everyone at the kerb.

A press during a walk is a new request. It's served after the next turn of cars. So someone who keeps pressing slows the cars down, but can't block a road: a full green follows every walk.

Priya is served. Now the council writes. It wants north and south to have separate greens, without switching the junction off.

## Step 9: Refuse an order that lets crossing roads meet {#safe-plan}

The council's list says N,E and then S,W. Every road is there once, and it looks tidy. Run it, and Nora and Eli both get green.

> Think first: The council sends N,E and then S,W. Who should say no, and when?

An order of greens is called a plan. The turns were a list of phases from the start, so a new plan is only a new list. The question is whether to trust it. In step 1 we wrote the phases by hand, and now a stranger does.

| Option | Verdict |
|---|---|
| Look for a conflict each time a light is asked | Works at a cost: when it finds one, the bad plan is already running, and there's no good answer left |
| Trust the council, and write the rule in a comment | Breaks: N,E then S,W goes straight in |
| Check once, before the plan reaches the machine | Our pick |

Which roads cross is a fact about the roads, so the junction does the checking. Think of a table with a row and a column for each road. Each cell says whether that pair may share a green. That's a **conflict matrix**.

{{figure: pairs}}

Ours is so regular that one line of code says it. Two different roads conflict unless they're opposite.

{{code: Junction.conflict}}

The junction then builds the phases only if four things hold.

1. Every name is known.
2. No name comes twice.
3. No pair inside a phase conflicts.
4. All four roads are there.

{{code: Junction.buildPlan}}

If any check fails, it builds nothing, and the caller gets false. {{fig:plan-check}} tries four plans.

{{figure: plan-check}}

The last check is easy to forget. A plan with only N,S is safe, since nobody ever meets. But Eli's light would stay red for ever.

The rule is for four roads, with all the traffic of a road moving together. A different layout needs a table of its own. *Turn arrows, and other layouts*, in Go deeper, builds one.

We have a safe list. But the junction is in the middle of running another one.

## Step 10: Change the plan at the same safe moment {#swap-plan}

A plan that puts E,W first arrives at second 2, and we replace the list on the spot. The machine still says "first phase, green". But the first phase is E,W now.

So Nora's green turns red with no yellow, and Eli's turns green, in the same second.

{{figure: at-once}}

> Think first: A safe plan arrives in the middle of Nora's turn. When does it take over, and where does it start?

Every phase in the new plan is safe, but the jump between two plans isn't. We already know the moment when a change is safe, because the walk needed it too. It's the end of a clearance.

So use it again. Catch up to now, then keep the new plan in a waiting slot.

{{code: Machine.changePlan}}

As a clearance ends, the loop looks in the slot. If a plan is there, it takes over, starting from its first phase. If not, the next phase of the old plan runs. Then the loop looks for a waiting walk, as before.

Here's the whole method, now that you've met every line of it.

{{code: Machine.advance}}

The front class joins the two halves. The junction builds the plan or refuses it, and only a good one reaches the machine.

{{code: SignalController.setPlan}}

So a refused plan can't disturb one that's already waiting. And a later good plan replaces it, which is the rule we were given: the last one wins.

Now the problem from the start. At second 5, Nora's light is yellow. Priya's press and the council's order both get true, and neither changes a light.

{{figure: both}}

- At 6, all four are red. The clearance is running.
- At 7, the clearance is over. The new plan takes over and the walk starts, so all four are still red.
- At 17, the walk is over, and only N is green.

S gets its own green at 24, and E and W go at 31. Had the council's order come first and the press second, the result would be the same. Each only leaves a note, and one moment reads both.

Here's the price. A new plan starts at its first phase, whoever was next. With the walk, Eli was due at 17, and now he goes at 31. A caller who sent a plan in every turn could keep him waiting for ever.

If that's a worry, agree on another rule first, such as at most one new plan a lap. Ours says the last good plan wins.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Start with SignalController. Callers talk to it, and it only passes calls on.

Junction knows the roads and which of them conflict, and it never sees the time. Machine knows the time and whose turn it is, and it never decides which roads are safe together. A list of Phases passes from one to the other, and Timing says how long each step lasts.

Here's Priya's press at second 2, on a fresh junction, and the walk it brings.

{{figure: press-walk}}

Each class has its own reason to change. A new layout or a new rule about crossing roads opens Junction. A new thing that waits for a safe moment opens Machine, in the branch where a clearance ends. A new length opens Timing.

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the roads, the order, who owns the time, what will interrupt it |
| 10 | Steps 1 to 3: whose turn, the all-red moment, the step and its end |
| 9 | Steps 4 to 6: catching up, bad lengths, bad names |
| 9 | Steps 7 and 8: the button, and a press after a silence |
| 8 | Steps 9 and 10: a safe plan, and a safe moment to change |
| 4 | Two callers at once, or another change |

Draw the line of seconds early, and keep pointing at it. Write the loop in full, since it's the method people get wrong.

Say your safety rule in one sentence: one phase at a time, and changes only as a clearance ends. Everything they push on comes back to it.

If time runs short, speak step 9 as its four checks, and keep step 10. Then expect a push or two. The usual ones are an ambulance, flashing yellow at night, turn arrows and sensors. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with whose turn it is, and let each thing a driver or a walker would notice add one rule.

1. Two roads that cross: store whose turn it is, not four colours.
2. A car still inside: a yellow, then a moment with every light red.
3. A question about second 5: the step's name, and the second it ends.
4. A question after a silence: a loop that goes through every step missed.
5. Lengths of 0: raised once, on the way in.
6. A road that isn't there: a class for the roads, and a thin front.
7. A button: a note, read as a clearance ends.
8. A press after a silence: catch up first, then write the note.
9. A list from a stranger: four checks before any phase is built.
10. A new plan mid-turn: a waiting slot, read at the same safe moment.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first two are about calls and time. The next four are changes an interviewer may ask for. For each change, name the classes it touches, and the ones it doesn't, before any detail.

### Two callers in the same second {#two-callers}

Our classes take one call at a time. A real junction has a loop that sets the lamps, and perhaps a screen in a control room, each on its own thread. And asking for a light can move the machine.

Say the last question was at second 6. At second 7 both ask, and both find that the clearance is over.

{{figure: race}}

The first moves the phase to E,W. Before it can finish, the second moves the phase again, back to N,S. So N gets another green, and Eli's turn is skipped.

A snapshot can go wrong too, because it asks for one light at a time. Take a snapshot for second 5 that has read N as yellow. A call for second 7 overtakes it. When the snapshot goes on to E, it reads green.

That's a **race condition**: a result that depends on which of two callers gets there first. The fix is one lock, something only one caller can hold while the others wait. SignalController takes it for the whole of each public method, the ones that only ask included.

```java
public synchronized String light(String approach, long now) {
    return junction.knows(approach) ? machine.light(approach, now) : "";
}
```

```python
def light(self, approach, now):
    with self.lock:  # threading.Lock(), made in __init__
        return self.machine.light(approach, now) if self.junction.knows(approach) else ""
```

{{figure: race-locked}}

Now the second question waits, finds the machine already at E,W, and says green.

Put the lock in the front class, not inside Machine. There, snapshot calls light, so it would take a lock it already holds. Java's `synchronized` allows that, and Python's plain `Lock` waits for ever.

Read the clock after you have the lock, not before. Otherwise a caller who waited asks about a second that has already passed.

The code at the end of this page has no lock on purpose. Its tests make one call at a time. Where a loop and a button call at once, add it as above.

### A long silence, a late call and a restart {#silence}

**A long silence.** The loop takes one turn for each step missed. That's cheap for hours or days. If a junction may sleep for years, skip the laps in the middle.

{{figure: skip-laps}}

First let the loop serve a waiting walk or plan, since those change the cycle. After that, every lap is the same.

In {{fig:skip-laps}}, the green ends at 4 and someone asks at 1000. That's 71 whole laps of 14 seconds, so move the end to 998 in one sum. The loop does the last two steps, and all four lights are red.

**A late call.** Ask for second 5 after someone asked for second 9, and you get the lights of 9, since the machine only goes forward. We were promised calls in time order, so nothing breaks. If someone needs the past, keep a record of each change.

**A restart.** Everything here is in memory. A waiting press is lost, and so is the council's plan, both the one running and the one waiting.

Save each accepted plan before you say true, and load it at the start. A lost press matters less, since Priya will press again.

And don't start on green with real lamps, as our rules do. A car may be inside when the power comes back. Start with every light red for a few seconds, then the first green.

### An ambulance from the north {#ambulance}

"An ambulance is coming from the north. Give it a green as soon as it is safe. What changes?"

{{figure: twist-emergency}}

It's one more thing that waits for a safe moment, like the walk. The machine keeps a waiting road. As a clearance ends, the loop looks for that road first, and runs a phase with only that road in it. Then the plan goes on from where it was.

SignalController passes on one more call. Junction, Phase and Timing stay the same.

Ask one question before you design: may a green be cut short?

Say the call comes at second 8, when E and W have had green for a second. If it may not, N goes at 14. If it may, the green ends at 8, and the yellow and the clearance still run in full. N goes at 11.

Never cut a yellow or a clearance, whoever is coming. Don't cut a walk either, because Priya is on the road.

If N is green already, hold that green until the ambulance is through. And if a walk is waiting too, say who goes first. We'd send the ambulance first.

### Flashing yellow at night {#night}

"At night every light should flash yellow, and in the morning the cycle should resume. How do you add it?"

{{figure: twist-night-flash}}

It's one more step of the machine, not a new kind of light. It begins as a clearance ends, and has no end of its own until morning comes. So asked for at second 2, it starts at 7.

Machine changes, and SignalController passes on two more calls. The other three classes stay as they are.

In the morning, don't go straight to green. Cars have been crossing with care all night, so run a clearance first. You may want a longer one here. Then the phase that was due next gets its green.

Notice that this breaks our first promise. Crossing roads now both show yellow, flashing. It means "go with care" and not "about to stop", so agree on that exception, and return a different word for it.

Real cabinets also fall back to flashing when a separate check sees two crossing greens.

### Turn arrows, and other layouts {#arrows}

"Left turns need their own green arrow, which can run while the opposite road goes straight. What changes?"

{{figure: twist-turn-arrows}}

A phase was a set of roads. Now it's a set of movements, such as "north, left". A left turn from the north crosses the cars going straight from the south, so N and S no longer always go together.

Junction changes most. It gets the names of the movements, and one line can no longer say which conflict. So it holds a real table, a row and a column for each movement. The rule "exactly once" becomes "at least once", because one movement may be safe in two phases.

Phase holds movements in place of roads, and callers ask SignalController about a movement. Machine's loop and Timing stay the same, since they never knew what was in a phase.

A junction where three roads meet is smaller work. Change the list of roads, the pairs and the starting plan. One road now has no opposite, and the line that looks up opposites must allow for that. Machine only borrows the list for the snapshot, so it doesn't change.

### Greens that follow the traffic {#sensors}

"Sensors tell us when no car is waiting on a road. Skip its green then, and extend a green while cars keep coming. Where does that go?"

{{figure: twist-sensors}}

Until now, the length of a green was a number. Now it's a decision, so give it a part of its own. That part is an interface, a type that says which questions can be asked and not how they're answered. Here it's two questions: is this green skipped, and how long is it?

One answer is fixed, and gives today's lights. The other reads the sensors.

The machine asks as a green is due, and again as it's about to end. SignalController passes on the sensor's calls, and each one catches up to now first, exactly like a press. Junction and Phase don't change.

Two rules keep it honest. There's a longest green, or a busy road keeps Eli waiting for ever. And when no road has a car, stay on the green you have. If the loop kept skipping, it would go round for ever in one second.

Yellow and clearance never ask. No sensor may make a safety step shorter.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the callers use: `solution.py`, or `SignalController.java`.
- The steps and when they end: `machine.py`, or `Machine.java`.
- The roads, the conflicts and the check on a plan: `junction.py`, or `Junction.java`.
- The two small ones: `models.py`, or `Phase.java` and `Timing.java`.

{{timeplan}}

Get the lap right at every second before you touch the button. Print seconds 0 to 14 and read them against the line you drew.

The button should then be one flag, one step and one branch. Plans come last.

Write a small demo. It prints two laps, a second to a line, then the problem from the start: a press and a new plan at second 5.

Then expect these.

- "Where is the rule that two crossing roads never go?" Show Junction, and the one phase that runs, from steps 1 and 9.
- "Why is there no thread?" The caller owns the time, as step 3 says.
- "Why no class for each colour?" The colours differ by a length and a name. Step 3 compares the two.
- "Where would a new kind of request go?" Show the branch where a clearance ends, in step 7.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version. Leave out what a later part adds.

**The light cycle** is steps 1 to 6. These tests catch people:

- the exact second a step ends
- a clearance of 0, and lengths below 1
- a long jump between two questions
- names in small letters, or with a space

**The button** is steps 7 and 8. These tests catch people:

- a press in the very second a clearance ends
- a second press while one waits, and a press during a walk
- a press after a silence

**Plans** is steps 9 and 10. These tests catch people:

- a comma at the end, as in `N,S,`: Java's `split` drops the empty name unless you give it -1
- a road that comes twice, and an empty list
- a refused plan after a good one, which must leave the good one waiting
- a plan and a press waiting for the same moment
