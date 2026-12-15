## The question {#question}

Design the elevators of one building. A rider inside a car presses the floor they want. Someone waiting on a floor calls, and the system decides which car answers. Each car moves one floor at a time, and serves its stops in an order that makes sense.

{{figure: building}}

We'll follow one morning. The building has ten floors, numbered from 0, and two cars, both idle at the bottom.

Asha steps into Car 0 and presses 6. Ben steps in behind her and presses 2.

The car drops Ben off and carries on up. Dev reaches the doors on floor 4 just too late: the car has gone past him. He calls.

Here's one problem to keep in mind. Time moves in ticks, and in one tick a car moves one floor. Say Dev had reached the doors one moment later, and called while a tick was half done.

By then Car 0 has reached Asha's floor and let her out, its last stop. It hasn't yet worked out that it has nothing left to do, so it still says it's going up, as {{fig:half-tick}} shows.

Which car should answer Dev, and what does our code do? Step 10 answers it.

{{figure: half-tick}}

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How are floors and cars numbered, and where do the cars start? | Both from 0. Every car starts idle at floor 0. |
| How fast does a car move? | One floor a tick. If that floor is one of its stops, it serves it in the same tick. |
| In what order does a car serve its stops? | Everything ahead of it first, nearest first. It turns only when nothing is left ahead. |
| What if a rider presses a floor twice, or the floor the car is at? | Twice is still one stop. The car's own floor is refused. |
| Someone on a floor calls. Which car goes? | The one that gets there in the fewest floors, finishing what's ahead of it first. The lower number wins a tie. |
| Will that rule change? | Yes. Expect another way to choose, switched while the building runs. |
| What about a car or a floor that doesn't exist? | Nothing throws. A press says false and a call says -1. |
| Can two calls arrive at once? | Design for one at a time. Then be ready to say what breaks with two. |

So we build four things.

- A press inside a car becomes a stop.
- Every car with stops moves one floor a tick.
- A call from a floor is answered by the best car.
- The way of choosing that car can be swapped without touching the cars.

Two promises sit above the rest. A bad car or floor changes nothing. And the same calls always send the same car, ties included.

We leave out doors and weight, display boards, and up and down buttons on the floors. Riders aren't people to us either: a rider is only a floor that was pressed.

## Step 1: Start with one car {#one-car}

Asha steps into Car 0 and presses 6, and nothing happens. No code remembers where the car is, or where she wants to go. Start with the fewest classes that do.

> Think first: Of all the nouns in the prompt, which one needs a class first, and why that one?

The prompt is full of nouns: building, car, floor, button, rider, door. It's tempting to draw a box for each. Give a class only to a noun that has something to do.

{{figure: nouns}}

Ask what a Floor object could do that the number 4 can't. Nothing. So a floor stays a number, and a press is a floor handed to a car. Nobody asked about doors.

A car does do something. It moves, and it remembers.

The next temptation is to keep that memory in one outer class: one list of floors and one list of stops, with a slot for each car. It runs. But {{fig:lists}} shows the trouble: one car is spread over two lists, and only a slot number holds it together. Each new fact about a car would be one more list to keep in step.

{{figure: lists}}

So the design starts as one class, Car. It holds its number, the floor it's at, and the floors pressed, in the order they came.

{{figure: map@one-car}}

Each tick, the car moves one floor towards the first floor on its list. Asha's trip works: six ticks, and she's there.

It costs one small object a car. But Ben has stepped in behind Asha and pressed 2. His floor is on the way to hers, and it's second on the list.

## Step 2: Stop once at each floor {#stops-set}

Ben watches his floor go by. Asha pressed 6 first, so our car takes her up, and only then comes back down for him. Then it climbs all the way up again, for nobody, because Asha had pressed hers a second time to be sure.

{{figure: presses@asked}}

> Think first: After those three presses, what should the car be holding?

The order of the presses says nothing about a good trip. And a floor pressed twice is still one stop.

So keep the stops as a set, which holds each floor once. Its own order doesn't matter to us. A second press changes nothing, and serving a stop takes one floor out.

For now, the car goes to the nearest stop it holds. Ben gets out on the way, and Asha rides straight on.

{{figure: presses}}

You could keep the list, and look through it for the floor before adding. That stops the repeats, but it searches on every press to keep an order nobody uses.

{{figure: map@stops-set}}

Only one line of the class changed, the type of its stops. The set has forgotten who pressed first, and nothing we were asked for needs that.

It also can't say which stop comes next. "The nearest" worked for Ben, but two stops can be equally near.

## Step 3: Know which way the car is going {#which-way}

Our rule, the nearest stop, has met a tie. Car 0 is one floor below Asha's, and someone else in the car has now pressed 4, the floor just behind. Both are one floor away, as {{fig:sweep}} shows.

{{figure: sweep@tie}}

Pick the one behind, and Asha rides back down with her floor in sight. A fixed rule for ties doesn't save her for long: a rider who keeps pressing floors just behind the car can keep dragging it back.

> Think first: There's a stop one floor up and a stop one floor down. What must the car remember to choose well?

Anyone in the car knows the answer: we're going up, so the floor above comes first. The car must remember its way too. That's one of three things: up, down or idle.

| Option | Verdict |
|---|---|
| Two flags, one for moving and one for going up | Works at a cost: two flags make four pairs, and one pair means nothing |
| A word, such as "up" | Works at a cost: any text fits, so a misspelt word shows only when a car goes the wrong way |
| A type with exactly three values | Our pick |

{{figure: flags}}

{{fig:flags}} shows the pair that means nothing: a car that's idle and going up. An **enum** has no such pair. It's a type whose values are a short fixed list, written out once. Ours is Direction, and since a wrong value can't be written down, no method has to guard against one.

{{code: Direction}}

The first press on an idle car picks the way, and later presses don't change it. A press for the floor the car is at is refused.

{{code: Car.press}}

Now the car can put its stops in order. Going up, it takes the stops above it, starting with the lowest. Then it takes those below, starting with the highest. Going down is the same the other way round.

{{figure: sweep}}

Should it store that order? Every press would then have to find its place in the list, and one mistake there would stay. The floor, the way and the set already say everything. So the car works the order out when someone asks.

{{code: Car.order}}

Working it out is a little work on each question, and a car holds only a handful of stops. But only a press sets the way so far. Nothing turns the car round, or makes it idle again.

## Step 4: Move one floor, then decide {#one-tick}

Asha gets out, and Car 0 still says it's going up. Its only stop left is below, so anyone who asks is told the wrong way.

The fault is in the order of the work. One floor short of hers, the car had a stop on either side, and its tick decided before it moved. Asha's stop was still ahead then, so it said "up". Then it moved, let her out, and the tick was over.

> Think first: In one tick a car may move, serve a stop and turn round. In what order, and why?

The car knows what's left only after the move. So a tick has three parts, always in this order.

1. Move one floor.
2. Serve the floor reached, if it's a stop.
3. Settle the way, from the stops that are left.

{{figure: turn}}

{{fig:turn}} runs that tick again. The car moves up, Asha gets out, and one stop is left. It's behind, so the way turns to down before the tick ends.

{{code: Car.step}}

Settling has three cases. With no stops left, the car is idle. With one still ahead, it keeps going. With stops left but none ahead, it turns round.

{{code: Car.settle}}

This rule has a name worth saying in an interview, the **LOOK algorithm**: keep going while a stop is ahead, then turn round. The car looks at its stops, not at the building. One that turned only at the top floor would ride on up past Asha's with nothing to stop for.

{{figure: car}}

{{fig:car}} is the whole life of a car's way. A press starts it, and only the end of a tick turns or stops it.

{{figure: map@one-tick}}

There's a small price. Had Asha's floor been the only stop, the car would have no stops between serving and settling, and would still say up. With one press or tick at a time nobody can see that, but step 10 comes back to it.

One car now works on its own. The building has two, and a rider can ask for one that isn't there.

## Step 5: Give the cars an owner {#building}

A bad press for floor 12 reaches one of our cars. The building has ten floors, but the car doesn't know that. It takes the press, and twelve ticks later it's above the roof. Another press names Car 7, and there is no such car.

> Think first: Someone presses 12 in a ten-floor building. Who should notice, and what comes back?

Could the car notice? Only if every car keeps a copy of the building's height. And no car can say that another one doesn't exist.

So add the class that does know: Building. It holds the floor count and the list of cars, and every press comes to it first. It checks that the car and the floor exist. Then it hands the floor to the car, which refuses only the floor it's at.

{{figure: checks}}

Two short helpers do the checking. `_car` finds a car by its number, or nothing, and `_valid_floor` says whether the building has that floor. In Java they're `car` and `validFloor`.

{{code: Building.press}}

On a tick, the building asks each car to step, and no car ever looks at another.

One more class stands in front, ElevatorSystem. It only passes each call to the building, and it's there so that callers keep one small front while the classes behind it change.

We were told that nothing throws, so the building also answers for what isn't there. Say a caller asks for the floor of Car 7. The building looks for the car, finds nothing, and turns that into -1, as {{fig:front}} shows.

{{figure: front}}

{{code: Building.floorOf}}

The other two questions have the same shape. A car's way comes back as a word, up, down or idle, and this is the one place where a Direction becomes text. Its stops come back in serving order. For a missing car, they give an empty word and an empty list.

The cost: a press now passes through three classes. And a car believes any floor it's given, so every press must come through the building.

Presses now work for both cars. But Dev isn't in a car. He's on floor 4, and somebody has to choose one for him.

## Step 6: Ask each car what a call costs it {#call-cost}

Mia, on floor 2, calls a car, and we send her the one that's leaving. It has just passed her on its way up to Asha's floor, while the other stands idle at the bottom.

We compared distances. Both cars are two floors away, as {{fig:cost}} shows, so it was a tie, and the lower number won.

{{figure: cost@cars}}

> Think first: Both cars are two floors from Mia. Which one gets to her first, and how would you count it?

So the distance is the wrong number: count the floors each car will really ride before it reaches her. While a stop is ahead, a car can't turn. So it goes first to its far stop: the farthest stop in the way it is going. Then it comes back.

{{figure: cost}}

That gives four cases.

| The car is | The call costs it |
|---|---|
| at the floor already | nothing |
| idle | the distance |
| heading towards the floor | the distance |
| heading away from it | the trip to its far stop, then the trip back |

The building could read each car's floor, way and stops, and do this sum itself. The number would be right. But the rule for turning would then live in two classes, and a change in one would break the other.

Only the car knows its far stop, so the car answers. The method changes nothing.

{{code: Car.cost}}

The number is a forecast. It's right for the stops the car holds now, and one new press can make it longer. It also counts floors, not stops, so a car with five stops on the way looks no slower.

Each car can now name its price, but nothing yet asks them all, compares, and sends one.

## Step 7: Pick the car in a part of its own {#who-picks}

Dev calls, and he gets two prices and no car. The one that has just gone past him says 3, and the idle one at the bottom says 4. Something must compare them, and we were told that the rule for choosing will change.

> Think first: Each car has named its price. Who compares them, and who presses Dev's floor on the car that wins?

| Option | Verdict |
|---|---|
| The building compares the costs itself | Works at a cost: each new rule is one more branch in the method every call goes through |
| A picker chooses a car, and presses the floor on it | Works at a cost: you can't ask which car it would send without sending it |
| A picker only chooses, and the building presses | Our pick |

Our picker is a small class, NearestCar, with one method. Pick takes the cars and a floor, and returns the car with the lowest cost. On a tie, it returns the lower number.

{{code: NearestCar.pick}}

Picking changes nothing, so you can test a rule with two cars and no building.

The building holds a picker, but it shouldn't name the class it uses, or a new rule would open it again. So it holds it as a Dispatcher. That's an **interface**: a type that names the methods a class must have, and says nothing of how they work.

Here it's one method, pick. Python needs no such type: any object with a pick method will do.

The building does the rest. It checks the floor, asks its dispatcher for a car, presses the floor on the car it gets, and returns that car's number.

{{code: Building.request}}

{{figure: request}}

{{fig:request}} follows Dev's call. Car 0 wins by one floor, and Dev's floor becomes its second stop.

Say the car picked is already at the floor. Its press is refused, since a car never stops where it stands. But its number is still the right answer. Returning -1 there would tell the rider that their floor doesn't exist.

{{figure: opens}}

{{fig:opens}} tries three likely changes on two designs, with the choice inside the building and in a class of its own. The changes are to add a way to choose, to switch ways while the building runs, and to test one way alone. Inside the building, each of them means changing Building, or setting a whole one up.

Our way costs one more class, and in Java an interface with one class behind it for now.

Every part has been checked on its own, but nobody has run the whole morning through them.

## Step 8: Run the morning by hand {#trace}

An interviewer will say "show me it works". Do it before they ask. A trace is a test you can run with a pen, and it finds mistakes while they're cheap to fix.

> Think first: Dev calls just after Car 0 passes him. Walk through the next three ticks: where is Car 0, which way, and what's left?

Take the calls in order. After each, say four things aloud: what it returned, and the car's floor, way and stops.

{{figure: trace}}

Slow down at two places, since code usually goes wrong there.

The first is Dev's call. The car doesn't turn round for him, though he's only one floor away. Asha's stop is still ahead, so she gets out first.

The second is the tick that reaches her floor. The car isn't idle there, because Dev's stop is left. It turns to down in that same tick. It's idle only when the last stop is gone.

The morning is right by our rule, and it took only a few minutes to check. But look at the other car. Car 1 never moved, while Car 0 made every trip and Dev waited for it to come back.

## Step 9: Add a second way to choose {#second-rule}

The building's managers saw the same morning: one car did everything. They want calls spread out, by a rule they can switch on and off.

Go back to the moment just after Dev's call, when someone on floor 7 calls too. {{fig:busy}} shows the two cars. Our rule sends the busy one again, with two stops to make, while the other stands empty.

{{figure: busy@loads}}

> Think first: Management wants calls to go to the car with the fewest stops, and wants to switch between the two rules. What changes?

The new rule: the fewest stops win, then the lowest cost, then the lower number. It needs one new fact from each car, how many stops it has.

{{code: Car.load}}

The rule itself is one new class, with the same pick method as the first.

{{code: LeastBusy.pick}}

{{figure: busy}}

The building keeps its rules by name, and switching looks the name up. If there's no such name, it returns false, and the rule in use stays.

{{code: Building.setPolicy}}

A switch changes later calls only. It's tempting to move the waiting stops to the idle car as well. But a rider who was told "Car 0" would then watch another car arrive.

{{figure: twist-policies}}

{{fig:twist-policies}} is what to say when you're asked what changed. One class is new. The building learned its name and a way to switch, ElevatorSystem passes one more call, and the car answers one small question. How a car moves is the same, and so is the first rule.

This shape is the **strategy pattern**: rules with the same method in classes of their own, so one can be swapped for another. Say the name now, when there are two rules to swap. With one, it would only have been decoration.

The new rule has a price. The empty car rides seven floors to reach that caller, when the other was two away. So calls are spread out, and some of them wait longer.

And every call so far has arrived between two ticks. Dev's might not.

## Step 10: Answer Dev's call in the middle of a tick {#two-callers}

This is the problem from the start. Dev reaches the doors one moment later, and calls when the clock has already started its tick.

> Think first: Asha is out, and the car hasn't settled. Dev calls at that moment. What does our code do?

The clock and the riders don't take turns. The tick runs on one thread and Dev's call on another: two callers running at the same time, each using our classes without waiting for the other.

{{figure: race}}

{{fig:race}} follows the call. The building asks Car 0 for its cost. The car still says up, so it counts Dev as behind it, and looks for its far stop in a set with nothing in it. So the call throws, and Dev gets no car.

One moment earlier, the answer was Car 0, for a cost of three floors. One moment later, it's the same car, for two. In between, there's no right answer to read. That's a **race condition**: a result that depends on which of two callers gets there first.

Python may run only one thread at a time, but that doesn't save us. It can switch to the other between any two steps, and the gap between serving and settling is enough.

So let one caller in at a time, with a lock: something only one thread can hold, while the others wait for it. The question is where it goes.

| Option | Verdict |
|---|---|
| No lock: in cost, treat a car with no stops as idle | Works at a cost: it closes this one gap, and every other one stays open |
| A lock on each car, taken in each of its methods | Breaks: a tick still fits between the pick and the press |
| One lock on the building, held for the whole call | Our pick |

The middle one sounds careful, so try it on Mia. Say she calls just as Car 0 reaches her floor, and the picker takes it, at no cost. Then a tick runs and the car leaves, so the building presses a floor that's now behind it. She waits seven more ticks, with an idle car two floors away.

Each method was safe, but the call is several of them, and a tick fitted in between. So request holds one lock from the check to the press, and tick holds the same lock until every car has settled. In Java, `synchronized` takes the building's own lock. In Python, the building makes one when it's built.

```java
synchronized int request(int floor) {
    if (!validFloor(floor)) {
        return -1;
    }
    Car car = dispatcher.pick(cars, floor);
    car.press(floor);
    return car.id;
}

synchronized void tick() {
    for (Car car : cars) {
        car.step();
    }
}
```

```python
def request(self, floor):
    with self.lock:  # threading.Lock(), made in __init__
        if not self._valid_floor(floor):
            return -1
        car = self.dispatcher.pick(self.cars, floor)
        car.press(floor)
        return car.id

def tick(self):
    with self.lock:
        for car in self.cars:
            car.step()
```

The building's other public methods take the lock the same way: press, the three questions, and the one that switches the rule. The questions change nothing, but without the lock they'd see the same half-done car. The cars and the rules need no lock of their own, since they're reached only through the building.

The whole code at the end of this page is what the tests run. They make one call at a time, so it leaves the lock out on purpose. Where a clock and riders call at once, add it as above.

{{figure: race-locked}}

{{fig:race-locked}} is the same moment again. Dev's call waits for the tick to end. By then Car 0 is idle, two floors above him, and it comes down.

The price is that calls to one building now go one at a time. *What the one lock costs*, in Go deeper, says when that becomes too much.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the top. Callers talk to ElevatorSystem. Building owns the cars, checks every call, and holds the lock.

Car knows its floor, its way and its stops, and answers what a call would cost. A Dispatcher compares those answers, and there are two of them.

Here's one press and one tick through all of it.

{{figure: press-tick}}

A call from a floor goes the same way, except that the building asks its rule for a car before it presses. {{fig:request}} in step 7 shows that part.

Each class has its own reason to change. A new way to move opens Car, and a new check on what comes in opens Building. A new way to choose is a new class, and one line in Building to name it.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how a car moves, who chooses, what's left out |
| 10 | Steps 1 to 3: the car, its stops, its way |
| 8 | Steps 4 and 5: a tick, and the building |
| 8 | Steps 6 and 7: the cost, and who picks |
| 4 | Step 8: the morning by hand |
| 6 | Step 9: a second rule, and another change or two |
| 4 | Step 10: two callers at once |

Say your first class early, and say why it isn't Floor. Write the tick and the cost in full, since those are the two methods people get wrong. The rest can be a name and a line of talk.

If time runs short, speak the second rule instead of writing it: one new class, one small question to each car. But keep the trace, which is worth more than another class.

Then expect a push or two. The usual ones are a car under repair, a full car, calls that say up or down, and a car for some floors only. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one car and a list, and let each rider break it.

1. One car that remembers its floor and its stops.
2. A floor pressed twice: a set of stops.
3. Two stops equally near: a way, and an order worked out when asked.
4. A car that ended its tick saying the wrong way: move, serve, then settle.
5. A floor and a car that aren't there: a building that checks.
6. A near car that was leaving: a cost in floors really ridden.
7. Two costs to compare: a picker that only reads.
8. The whole morning: traced by hand.
9. One car doing all the work: a second rule, in a class of its own.
10. A call inside a tick: one lock, held for the whole call.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### A car stopped for repair {#out-of-service}

"Maintenance needs to take a car out of service. What changes?"

{{figure: twist-out-of-service}}

The car gets a flag, and ElevatorSystem gets two calls, one to take a car out and one to bring it back. The building hands its rule only the cars in service. So both rules skip the car, and neither of them changes.

Then ask about the stops it already has. Serving them first needs no new code. Handing them to another car needs a way to take a stop out of a car, and riders who were told one number will see another.

Check for every car being out. The building must answer -1 before it asks a rule to pick from an empty list.

### A full car and a new call {#full-car}

"A car can only carry so many riders, and a full car should not stop for new calls. What changes?"

{{figure: twist-capacity}}

The car keeps a count of riders and a limit, and answers one more question: have you room? The building offers its rule only the cars that say yes. Something must also tell the car that riders got in or out, so ElevatorSystem gets a call for that.

Stops already waiting stay, since the riders inside still want them. When every car is full, the call needs an answer. Say -1 and let the rider try again, or keep the call and place it when a car has room. Ask which they want.

### A call that says up or down {#call-way}

"A call now says up or down, and a car should only take riders who want to go its way."

{{figure: twist-call-direction}}

This one reaches furthest. The call carries a way, so it passes through ElevatorSystem, the building and both rules, down to each car's cost. In the car, a stop from a call now holds a floor and a way. A floor counts as ahead only if the car is heading that way when it gets there.

Pressing inside a car stays as it was for the rider. Direction is used again, now for the call as well. Say plainly that this change touches almost every class. It's a new fact about a call, and every part that handles a call needs it.

### A car that serves only some floors {#express-car}

"Some cars serve only some floors, such as an express car for the upper floors. What changes?"

{{figure: twist-zones}}

The car keeps the set of floors it serves, and refuses a press for any other. The building offers its rule only the cars that serve the caller's floor. ElevatorSystem must be told each car's floors when it's made.

Both rules stay the same. So does the order of the stops, because a car only ever holds stops it serves. If no car serves the floor, the call says -1. And a rider going from a low floor to a high one may need to change cars, which our classes say nothing about.

### What the one lock costs {#lock-limit}

{{figure: lock}}

{{fig:lock}} lays a tick and a call on one line of time. The call waits for the whole tick, then goes. Each does a few steps in memory for each car, so for one building that's cheap.

It stops being cheap when something slow runs inside the lock. Say each step also waits for a real motor to reply, or writes to a disk. Then every press in the building waits for that too. So note what has to be sent while you hold the lock, let go, and send it after.

Two buildings already have a lock each, so they never wait for each other.

If one building still isn't fast enough, a lock on each car is the next idea, and it means accepting a stale choice. A call may pick a car that has moved on by the time it presses. Say what that costs a rider, and whether it's worth it, before you offer it.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the callers use: `solution.py`, or `ElevatorSystem.java`.
- The cars, the checks and the rule in use: `building.py`, or `Building.java`.
- One car, with its stops, its tick and its cost: `car.py`, or `Car.java` and `Direction.java`.
- The ways to choose: `dispatch.py`, or `Dispatcher.java`, `NearestCar.java` and `LeastBusy.java`.

{{timeplan}}

Get one car right before anything clever. Cars that serve their stops in order beat a smart rule on a car that skips one. The second rule comes last, and it should take minutes: if it changes how a car moves, the split was wrong.

In Java, keep the stops in a TreeSet. It stays sorted, so the order and the far stop need no sort of their own. Python sorts a plain set when asked, which is fine for a handful of stops.

Write a small demo that runs the morning: Asha, Ben, Dev, then ticks until both cars are idle. Print each car's floor, way and stops after every call. The reviewer runs that first.

Then expect these.

- "Where would I add a new way to choose?" Open LeastBusy, the class step 9 added.
- "Why is there no Floor class?" Ask what it would do, as step 1 does.
- "Why isn't the order stored?" Show the method that works it out, from step 3.
- "How would you test one rule?" Write that test. Step 7 says how little it needs.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version: leave out what a later part adds until you get there.

**Cars and stops** is steps 1 to 5. A press is one insert into a set, and a tick is one step for each car. Listing the stops sorts them. These tests catch people:

- pressing the floor the car is at, and pressing one floor twice
- a car that must be idle, or turned round, in the very tick it arrives
- the first press on an idle car, below its floor
- a car and a floor that don't exist, and a building of one floor

**Calls from floors** is steps 6 and 7. A call does a little work for each car, so it grows with the number of cars. These tests catch people:

- a car heading away that must lose to an idle car
- a tie, which the lower number wins
- a car already at the floor: its number comes back, and no stop is added

**Swappable rules** is step 9. Switching is one lookup. These tests catch people:

- a wrong or empty name, a name in capitals, and switching back
- equal numbers of stops, which fall back on the cost
- calls from before the switch, which stay where they are
