## The question {#question}

Design the back end of a cricket score app. A scorer records one innings, one side's turn to bat, a delivery at a time. The app keeps the score and every player's figures. Later the scorer may fix an earlier delivery, and every figure must follow.

Here is the game in a few words. A bowler sends the ball, and that is a **delivery**. The batter stands in front of the stumps, three sticks he guards, and tries to hit it. Two batters are on the field, one at each end. After a hit they may run to the other end, and each run scores one.

{{figure: pitch}}

{{fig:pitch}} shows Rob bowling, Ann hitting, and the two batters crossing for one run.

A legal ball is a normal delivery, and six legal balls by one bowler make an over. The overs figure 2.3 means two complete overs and three balls of the next. It is not the decimal 2.3.

Two kinds of delivery are not legal balls, and don't count toward the six. A wide is bowled too far from the batter to hit. A no-ball is bowled against the rules. Each gives the side 1 run.

Runs the side gets that no batter hit are **extras**. Besides wides and no-balls, a bye is runs taken when the ball passes everything. A leg bye is runs taken when it glances off the batter's body.

A **wicket** is a batter out, in one of five ways here:

- bowled: the ball hits the stumps;
- caught: a fielder catches the hit before it lands;
- lbw: the ball hits the batter's leg in front of the stumps and would have gone on to hit them;
- stumped: the keeper, the fielder behind the stumps, hits them while the batter is away from the crease line;
- run out: the stumps are hit while the batters run.

A score of 24/2 is 24 runs for 2 wickets.

We'll follow one innings of a two-over game. Ann, Ben and Cal bat; Rob bowls over 1 and Sam over 2. Over 1 is six plain deliveries. Over 2 has a wide, a no-ball and a bye, then Ann is caught and Ben run out. Tom is a name the scorer types by mistake; we use it to show a refusal.

{{figure: innings}}

{{fig:innings}} is the innings as the scorer typed it. Look at the last column: the innings closes at 24/2. Closed means it refuses everything.

Here's one problem to keep in mind. Delivery 3 was typed as 1 run, but Ben hit a 4. Delivery 14, the last, was typed as plain, but the umpire had called a wide.

What must the innings read after both fixes, can Cal still bat, and what must the app have kept? Step 10 answers it.

Your code is checked by a fixed set of tests: short programs that call one class, CricketScorer, one call at a time, and compare each answer with the expected one.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What does the scorer send? | Each delivery: who faced it, who bowled it, and what it was. The app never picks a player, and doesn't check that the ends could have swapped. Ann and ann are two names. |
| How are runs and overs counted? | A plain delivery scores 0 to 6 runs. Six legal balls make an over. |
| Who may bowl which over? | In this app, the bowler of an over's first delivery bowls all of it, and the next over goes to someone else. Also in this app, a name that has batted can't bowl, and one that has bowled can't bat. |
| How long does an innings last? | The constructor's number of overs, or no limit for 0 or less. A 50-over game is 300 legal balls. Ten wickets close it too, and a closed innings refuses everything. |
| Which deliveries aren't plain runs? | A wide and a no-ball give 1 run plus any runs. Bye and leg bye runs go to the side only. |
| Who gets credit for a wicket? | The bowler, for every way out but a run out. A wicket falls on a legal ball, and runs completed first count. A batter who is out can't appear again. |
| What does a correction do? | It replaces one numbered delivery and works the innings out again. If the delivery is bad, the number wrong, or a later delivery would now be refused, nothing changes. undo takes back the last delivery; the next reuses its number. |
| Two scorers at once? | The tests make one call at a time. Say what would break, but the tested code needn't guard it. |

The calls the tests make, written the Java way (Python's are snake_case, such as batter_line):

| Call | Takes | Returns; when refused |
|---|---|---|
| new CricketScorer | maxOvers | a live innings |
| ball | batter, bowler, runs | true; false |
| extra | kind (wide, noball, bye, legbye), batter, bowler, runs | true; false |
| wicket | batter, bowler, how (bowled, caught, lbw, stumped, runout), runs | true; false |
| correct | number, kind, batter, bowler, runs | true; false |
| undo | nothing | true; false with nothing recorded |
| total, extras, wickets, overs, state, score | nothing | 24, 3, 2, 2.0, closed, 24/2 |
| batterLine, bowlerLine, bowlerWickets, isOut | a name | 14/5, 0.1-6, 1, true; 0/0, 0.0-0, 0, false for a stranger |
| entries | nothing | lines such as 7 wide Ben Sam 0 |

A refused call changes nothing and never throws. Not every noun of the prompt earns a class: steps 1, 3 and 4 say which do. We leave out the toss, squads, who is on strike, who comes in next, wickets on a wide, and wickets or byes on a no-ball. A free hit, a cap on a bowler's overs, a second innings and a push to fans are in Go deeper.

## Step 1: Add up the runs and count the overs {#runs}

Rob bowls to Ann, who hits 4, then nothing. Ben then takes a single run. The screen must say 5 runs, and that three balls of the first over are gone.

> Think first: After 15 legal balls, what does the overs figure say, and where does it come from?

A Delivery holds what the scorer saw: its kind, the batter, the bowler and the runs. For now every kind is run, a plain delivery, so every delivery is a legal ball. It never changes once made, so any part can keep it or pass it on safely. That makes it a **value object**: a small object that never changes once made.

A Scorecard is handed deliveries one at a time; step 2 brings the class that hands them over. It keeps two counts: runs, the total, and legalBalls. The overs figure isn't stored. It is worked out: whole sixes, a dot, then what's left over.

{{code: Scorecard.oversText}}

So 15 legal balls read 2.3: two sixes make 12, and 3 are left.

{{figure: overs-count}}

{{fig:overs-count}} lists a few counts and their figures. Look at 6 and 7: a whole over reads 1.0, and the next ball starts 1.1.

Rob's over runs Ann 4, Ann 0, Ben 1, Ben 2, Ben 0 and Ann 6. The total goes 4, 4, 5, 7, 7, 13, and the overs from 0.1 to 1.0.

| Option | Verdict |
|---|---|
| A decimal, plus 0.1 for each ball | Breaks: after six balls it reads 0.6, not 1.0 |
| An overs counter and a balls counter | Works at a cost: two counters to keep in step, where one gives both |
| A Ball class, and an Over class holding six | Works at a cost: an over is only a count so far; step 3 shows its bowler fits in two names |

The prompt's balls become deliveries; step 6 shows why. This is the class map. It grows with each step, and the newest box is the one to look at.

{{figure: map@runs}}

The cost: two counts and a sum. But the scorer can type 7 runs, or leave a name empty, and the scorecard adds it up.

## Step 2: Refuse a delivery without changing anything {#refuse}

At 0.3 the scorer types Ben for 7 runs, then a delivery with no batter, then Ben bowling to himself. The scorecard adds each one up. Each must be refused, and leave 5 and 0.3 as they were.

> Think first: The scorer types Ben for 7 runs at 0.3. What has changed when the call returns, and which class decided?

Split "is this allowed?" from "change the figures". The scorecard gets a check, accepts, and a change, apply. Nothing in accepts changes anything.

For now accepts asks one question: is the delivery valid? The delivery answers that itself: the kind is known, both names are there and differ, and the runs are 0 to 6.

{{code: Delivery.valid}}

An Innings owns the scorecard. Its record asks accepts, and calls apply only on a yes; on a no it returns false. Step 9 shows record whole.

The tests call CricketScorer. Its ball builds a Delivery of kind run and hands it to the innings. It holds no rule of the game; later, extra and wicket only ask the Delivery whether the kind is theirs. That's a **facade**: one small class in front that passes calls on, so the classes behind it can change.

{{code: CricketScorer.ball}}

{{figure: refuse-flow}}

{{fig:refuse-flow}} follows Ben's two calls. Look at call 3: the answer is no, so apply is never reached. Runs of -1, an empty batter and Ben bowling to Ben are refused too.

| Option | Verdict |
|---|---|
| Apply, check the figures, and take it off if a rule fails | Breaks: a refused call has then changed something, and the taking off can go wrong |
| Throw an error for 7 runs | Breaks: we were told nothing throws |

"A refused call changes nothing" holds one call at a time; step 11 shows two at once.

{{figure: map@refuse}}

The cost: every delivery is checked first, and the check reads only the delivery. Sam can still take over in the middle of Rob's over.

## Step 3: Keep one bowler for each over {#one-bowler}

At 0.3, Sam tries to bowl the next delivery of Rob's over. After the sixth, Rob tries to bowl the first of over 2. Both must be refused, and the scorecard can't tell whose over it is.

> Think first: Rob has just bowled the sixth legal ball of over 1. Who may bowl next, and what does the scorecard keep to know?

An over needs no class. It is three things the scorecard keeps:

- inOver, how many legal balls the current over has had;
- openBowler, the bowler who opened it;
- lastBowler, the bowler of the over before.

apply fills in openBowler on an over's first delivery. It counts each legal ball, and on the sixth moves openBowler to lastBowler and clears it.

accepts gains one question. If an over is open, the bowler must be its opener; if not, he must not be the last one, so the first over is open to anyone. Step 8 shows both methods whole.

{{figure: over-one}}

{{fig:over-one}} follows the three fields through over 1. Look at the two refused rows. Sam bowling to Ben at 0.3 meets an over Rob opened. Rob bowling to Ann after the sixth meets himself as the last bowler. Sam may bowl over 2.

| Option | Verdict |
|---|---|
| An Over object for each over | Works at a cost: only the current over and the one before matter, and a list keeps again what the counts hold |
| Remember only the last over's bowler | Breaks: at 0.3 there is no over before, so Sam would be let in mid-over |

{{figure: map@one-bowler}}

The cost: a count and two names, changed on every delivery. And Ann has batted, yet these rules would let her bowl over 2.

## Step 4: Keep each name in one role {#two-roles}

Over 2 is starting. The scorer types Ann as its bowler, though she has batted, then Rob as a batter. The over rule lets Ann in: she isn't Rob.

> Think first: Ann has batted. Why is Ann bowling the first delivery of over 2 refused, when she isn't Rob?

The scorecard must remember who has played, and in which role. It keeps two maps, batters and bowlers: lookups from a key to a value, here from a name to that player's figures. A BatterLine holds runs and balls, the deliveries faced. A BowlerLine holds balls, his legal balls, and the runs charged against him.

The keys of the two maps say who has batted and who has bowled. So accepts refuses a batter among the bowlers, or a bowler among the batters. apply makes a line the first time a name plays. A refused delivery never reaches apply, so it adds nobody.

{{figure: roles}}

{{fig:roles}} shows both maps after over 1. Look at the last row: Ann sent to bowl is found among the batters, and Rob sent to bat among the bowlers. Both return false. Ann's line is 10 runs off 3 faced, the 4, the 0 and the 6.

| Option | Verdict |
|---|---|
| A Player class, with Batter and Bowler below it | Breaks: asked for Ann as a bowler, no class says she is already a batter |
| A set of names for each role, beside the lines | Works at a cost: a second record of what the maps already know |

So the prompt's players become two small lines, each found through its map.

{{figure: map@two-roles}}

The cost: one line per name, and two lookups on every check. But nothing ends the innings. A two-over game must close on its twelfth legal ball.

## Step 5: Close the innings on its last legal ball {#last-ball}

Our game lasts two overs, 12 legal balls. After the twelfth the state must read closed, and every delivery must be refused. A game with no limit never closes this way.

> Think first: When does a two-over innings close, and which count feeds closed as well as the overs figure?

A format's limits go in one small object, Rules, made from maxOvers. ballLimit is maxOvers times six, or -1 for no limit when the number is 0 or less. So 2 overs give 12, 50 give 300, and 0 or -1 give -1.

{{code: Rules.ballLimit}}

The scorecard is handed the Rules. closed isn't a flag, a yes-or-no field someone sets. It is worked out on every call: true once legalBalls reaches a limit above 0.

state reads closed as live or closed, and accepts refuses everything once closed. Step 8 shows closed whole.

{{figure: closing}}

{{fig:closing}} runs Rob's same six deliveries in three games. Look at the first row: for example, a one-over game is closed at 1.0, and Sam's next delivery is refused. With 0 overs it stays live, and Sam's next makes 1.1. Our game is live, six of its twelve legal balls gone.

This is how the prompt's formats plug in. A Test innings has no over limit, Rules with 0 (a Test also ends by declaration, which we leave out); a one-day game is 50, and T20 is 20. They differ only by numbers, so no interface is needed.

| Option | Verdict |
|---|---|
| A closed flag, set by the last delivery | Works at a cost: a second record of what legalBalls says, which could disagree |
| A scorecard subclass for each format | Works at a cost: each new format is a class that does nothing new |
| Close after twelve deliveries | Breaks: wides and no-balls don't count, and our over 2 has eight deliveries |

{{figure: map@last-ball}}

The cost: closed is worked out at every check. And over 2 starts with a wide, which must not count as one of Sam's six.

## Step 6: Let some deliveries not count toward the six {#not-six}

Sam opens over 2 with a wide, then bowls a no-ball. Both are deliveries, yet the over still has six legal balls to go. And Sam's wide must make the over his, though it isn't a legal ball.

> Think first: Sam opens over 2 with a wide. Has a ball of the over gone, and who may bowl the next delivery?

A wide is too far away to hit, so it is not counted as a ball the batter faced; a no-ball is. Neither is a legal ball, so the over's count and the overs figure don't move. The scorecard doesn't read the kind to decide. It asks the delivery: legal says whether it counts toward the six, and faced whether the batter faced it.

| Kind | legal | faced |
|---|---|---|
| run, bye, legbye | yes | yes |
| noball | no | yes |
| wide | no | no |

{{code: Delivery.legal}}

{{code: Delivery.faced}}

apply sets openBowler on any delivery, so a wide that starts an over fixes its bowler. Only a legal ball moves inOver and legalBalls. extra on the front asks the delivery isExtra, whether its kind is one of the four. So extra with the kind run is refused, and so are six and Wide: kinds are lower case.

{{code: CricketScorer.extra}}

{{figure: over-two}}

{{fig:over-two}} runs the calls around the start of over 2, each written as kind, batter, bowler, runs. Look at Sam's wide: not a legal ball, yet the over is now his. So Tom is refused next: an over is open, and he didn't open it. The bye is the first legal ball: 1.1.

| Option | Verdict |
|---|---|
| Count every delivery toward the six | Breaks: Sam's over would end after six deliveries, with four legal balls |
| Let only a legal ball open the over | Breaks: we were told any delivery fixes the bowler, and Tom could bowl after the wide |

{{figure: map@not-six}}

The cost: two more questions on Delivery. But the wide, the no-ball and the bye all give runs. Whose are they?

## Step 7: Let each delivery say who gets its runs {#who-gets-runs}

Sam's wide gives the side a run. His no-ball gives 5, and Ann hit 4 of them. The bye gives 1 that nobody hit. Every kind splits runs between the side, the batter, the bowler and extras differently.

> Think first: Sam bowls a no-ball and Ann hits 4. How many runs go to the side, to Ann, against Sam, and into extras?

Each figure is a sum over the deliveries, so ask each delivery for its share. Delivery answers four questions: runs for the side, runs that are extras, runs for the batter, and runs charged to the bowler.

{{code: Delivery.teamRuns}}

{{code: Delivery.extraRuns}}

{{code: Delivery.batterRuns}}

{{code: Delivery.bowlerRuns}}

Only Delivery reads its kind. apply adds each answer to its total or line, with one more count, extraRuns. A new kind that only splits runs differently changes Delivery alone.

{{figure: credit}}

{{fig:credit}} splits Sam's three deliveries. Look at the no-ball's row: of its 5, Ann gets 4, extras 1, and Sam is charged all 5.

batterLine is runs, a slash and deliveries faced. bowlerLine is legal balls written like overs, a hyphen and runs charged. A name that hasn't played reads 0/0 or 0.0-0.

{{code: Scorecard.bowlerLine}}

batterLine and extras read the same way. After delivery 9, the bye:

| Figure | Reads | From |
|---|---|---|
| total | 20 | 13 from over 1, then 1 from the wide, 5 from the no-ball, 1 from the bye |
| extras | 3 | 1 from the wide, 1 from the no-ball, 1 from the bye |
| Ann | 14/5 | 10 off 3 in over 1, then 4 off the no-ball and 0 off the bye |
| Sam | 0.1-6 | one legal ball, the bye; 1 from the wide and 5 from the no-ball |
| Tom | 0.0-0 | refused, so never added |

Ben stays 3/3: he didn't face the wide. For example, a wide with 4 runs gives the side 5, all extras.

| Option | Verdict |
|---|---|
| A branch on the kind in each total | Works at a cost: one split in four places, and a missed one breaks the sums |
| A subclass of Delivery for each kind | Works at a cost: ten classes for four answers, and a kind may be fixed later |

{{figure: map@who-gets-runs}}

The cost: four small methods on every apply. Nothing can put a batter out yet.

## Step 8: Put a batter out, and credit the bowler {#out}

Ann is caught off Sam. Then Ben is run out, after he and Cal complete a run. Ann must not bat again, Sam gets one wicket and not two, and the score must read 22/2.

> Think first: Ben is run out after completing a run. Which figures move, and does Sam get a wicket?

A wicket falls on a legal ball the batter faces, and its runs count as a plain delivery's do. wicket on the front takes how, and asks the delivery isDismissal, as extra asks isExtra.

apply counts the wicket in lost and marks the batter's line out. It adds a wicket to the bowler when bowlerWicket says he earned it: every way but a run out.

accepts gains one question: a batter who is out can't appear again. closed gains one too: ten wickets, which Rules holds as wicketsToClose. score reads runs, a slash and wickets. Here are the check and the change in full.

{{code: Scorecard.accepts}}

{{code: Scorecard.apply}}

{{code: Scorecard.closed}}

{{figure: out}}

{{fig:out}} follows the two wickets. Look at Sam's wickets: 1 after Ann is caught, still 1 after Ben is run out.

The rest of over 2 follows. Before it, Sam has bowled the bye, so the score is 20 for 0 at 1.1.

| Call | Returns | Why | Score, overs |
|---|---|---|---|
| wicket Ann Sam, how hit | false | not a way out | 20/0, 1.1 |
| 10 caught Ann Sam 0 | true | a wicket, no runs | 20/1, 1.2 |
| any delivery naming Ann | false | Ann is out | 20/1, 1.2 |
| 11 run Cal Sam 1 | true | 20 + 1 | 21/1, 1.3 |
| 12 runout Ben Sam 1 | true | 21 + 1, and a wicket | 22/2, 1.4 |
| 13 run Cal Sam 2 | true | 22 + 2 | 24/2, 1.5 |
| 14 run Cal Sam 0 | true | the twelfth legal ball | 24/2, 2.0, closed |

The lines end at Ann 14/6 and Ben 4/4, both out, Cal 3/3, Rob 1.0-13, and Sam 1.0-10 with 1 wicket. For example, ten batters bowled on ten legal balls, six by Rob and four by Sam, leave 0/10, closed at 1.4.

| Option | Verdict |
|---|---|
| Credit the bowler with every wicket | Breaks: Sam would show 2 wickets |
| A run out scores no runs | Breaks: we were told completed runs count; it would read 21/2 |

{{figure: map@out}}

The cost: a flag on each batter's line, a count on each bowler's, one more question. Every stage so far passes. Then the scorer finds delivery 3 was a 4, and the scorecard holds only sums.

## Step 9: Keep every delivery, in order {#keep-the-log}

The innings is closed at 24/2. The scorer finds that delivery 3 was a 4, and 14 a wide. The scorecard holds only sums: it can't say what delivery 3 added, or what came after.

> Think first: What does the innings keep so that any figure could be worked out again from nothing?

Keep the deliveries themselves, as a log: a list in the order things happened. record checks, changes, and only then adds to the log, so a refused delivery gets no place.

{{code: Innings.record}}

A delivery's number is its place in the log, from 1. entries writes one line for each, through Delivery's line: number, kind, batter, bowler, runs.

{{code: Innings.entries}}

Now the log holds the facts. Feed a fresh scorecard the log in order, accepts before each apply, and it comes out the same as the live one. Keeping the events as the record, and working every figure out from them, is the idea of **event sourcing**. Step 10 says where ours stops short of it.

{{figure: log}}

{{fig:log}} lists the fourteen entries, then feeds them to a fresh scorecard. Look at the last row: 24/2, 2.0, closed. No refused delivery has a line. "The scorecard always matches a replay of the log" holds one call at a time.

| Option | Verdict |
|---|---|
| Keep only the totals and the lines | Breaks: sums can't say delivery 3 was 1 run |
| Number deliveries from a counter | Works at a cost: undo must wind it back, which a place in the list does by itself |

{{figure: map@keep-the-log}}

The cost: every delivery, four fields each, at least 300 in a 50-over game. The log says what delivery 3 was, but nothing yet changes it.

## Step 10: Fix a delivery by playing the innings again {#fix-a-ball}

Delivery 3 must become a 4, and delivery 14 a wide. The second takes a legal ball away, so the innings must reopen with one ball left. And turning delivery 5 into a wide would leave Rob's over a ball short.

> Think first: Turning delivery 5 into a wide is refused. Which later delivery breaks, and what has changed when the call returns?

correct copies the log, swaps the new delivery into the copy, and replays it. A replay feeds a fresh scorecard every delivery in order, accepts before each apply: the check a live delivery meets. Only if all pass does the innings swap in the fresh scorecard and the new log. If one is refused, the fresh one is thrown away, and the old was never touched.

{{code: Innings.correct}}

{{code: Innings.replay}}

The scorecard is now a **projection**: figures worked out from a log, which can be thrown away and built again. closed is worked out from the counts, so a replay reopens an innings with nothing to clear.

{{figure: fix}}

{{fig:fix}} runs both corrections. Look at the state column: the second reopens the innings.

| Correction | What changes |
|---|---|
| 3 to run Ben Rob 4 | 24 + 3 = 27; Ben 7/4, Rob 1.0-16; still closed |
| 14 to wide Cal Sam 0 | a wide gives 1: 27 + 1 = 28; 11 legal balls, 1.5, live; extras 4, Cal 3/2, Sam 0.5-11 |

So the problem from the start reads 28/2, live, and Cal may face one more legal ball. The app had to keep every delivery.

{{figure: fix-refused}}

{{fig:fix-refused}} replays the copy with delivery 5 made a wide. Look at entry 7: Rob's over is still open at 0.5, so Sam's wide is refused, and correct returns false. The innings still reads 28/2 at 1.5. Numbers 99 and 0 are refused too, and so are 7 runs.

undo is the same replay with the last delivery left off.

{{code: Innings.undo}}

It is refused only when the log is empty. With deliveries in it, one call at a time, it can't be refused: each was accepted after the ones before it. Cal's 4 makes 32/2, closed; undo takes it back to 28/2, live, and Cal's 1 then becomes entry 15: 29/2, closed.

This design rewrites an entry in place; the last Go deeper section keeps corrections as entries. "A refused correction leaves everything as it was" holds one call at a time.

| Option | Verdict |
|---|---|
| Take the old runs off, add the new | Breaks: Rob's over is left a ball short, and nothing checks delivery 7 again |
| Clear the live scorecard and replay into it | Breaks: refused at delivery 7, the live figures are half rebuilt and the old ones gone |
| A second set of checks for the replay | Breaks the day they differ: a delivery accepted live is refused in a replay |

{{figure: map@fix-a-ball}}

The cost: a correction or an undo replays every delivery, at least 300 cheap steps in a 50-over innings, and with no limit it grows with the innings. Every stage is done, but two scorers may use the innings at once.

## Step 11: Let only one call change the innings at a time {#two-scorers}

Two scorers, Uma and Vic, share the innings on two tablets. At the end of over 1, Vic corrects delivery 3 while Uma records Sam's wide. Uma's call returns true. A moment later the wide is gone.

> Think first: Vic corrects delivery 3 while Uma records the next delivery. What can our code lose, and what stops it?

No test can make two calls overlap, so a practice round may skip this step. The reference solution, our model code, has no lock: the tests make one call at a time, so a lock could change no answer. These values come from running its pieces, accepts, apply and the replay, in the order shown.

Each call runs on its own thread, one line of work running alongside another, so both can be inside the innings at once.

{{figure: race}}

{{fig:race}} shows the two calls with nothing between them. Look at the last line. In order:

| | Vic's call | Uma's call | The innings |
|---|---|---|---|
| 1 | copies the log of six, and replays it | | 13, six entries |
| 2 | | checks, applies and adds the wide: true | 14, seven entries |
| 3 | swaps in its copy | | 16, six entries |

That's a **race condition**: a result that depends on which of two calls gets where first. One at a time, in either order, it ends at 17 with seven entries: 13, plus 3 for Ben's 4, plus 1.

Recording has the same gap. Say both scorers send Ann's 6 together. Both pass the check at 0.5 before either applies: 19 at 1.1, Rob opening over 2. A replay of that log refuses its seventh entry, so every correction fails until an undo.

So each call must be one step no other can cut into. A lock does that: a call takes it on the way in and lets go on the way out, and others wait.

| Option | Verdict |
|---|---|
| A list and maps safe for many threads | Breaks: each add is safe, but the swap still drops Uma's wide |
| Replay outside the lock, swap if the log hasn't grown | Works at a cost: a correction that loses must start again |

Put one lock on CricketScorer, and take it in correct around its one line.

```java
private final ReentrantLock lock = new ReentrantLock();

boolean correct(int number, String kind, String batter, String bowler, int runs) {
    lock.lock();
    try {
        return innings.correct(number, new Delivery(kind, batter, bowler, runs));
    } finally {
        lock.unlock();
    }
}
```

```python
def correct(self, number, kind, batter, bowler, runs):
    with self.lock:  # self.lock = threading.Lock(), made in __init__
        return self.innings.correct(number, Delivery(kind, batter, bowler, runs))
```

Every public method takes the same lock, the reads too. We paused apply in Ben's run out, just before it counts the wicket, and called score: it read 22/1, a score that never stood, then 22/2. No public method calls another. That matters in Python: Java's ReentrantLock lets its holder take it again, but Python's Lock doesn't, and a second try waits for ever.

{{figure: race-locked}}

{{fig:race-locked}} runs the two calls with the lock. Look at Uma's call: it waits, is checked against the corrected innings, and ends at 17. The second Ann 6 is refused too, but only because Rob can't open over 2.

{{figure: map@two-scorers}}

The cost: calls take turns, and a correction holds the lock through its replay. The lock doesn't stop a delivery sent twice in mid-over. For example, Ben's 0 sent twice at 0.4 ends Rob's over at 1.0, before Ann's 6. Only a call carrying the number it expects would stop it.

## The final design {#final}

{{figure: map}}

Read it from the top. CricketScorer passes every call on, and would hold the lock. Innings keeps the log and the scorecard, and alone records, replays or swaps. Scorecard holds the check, the change, the over and the lines; Rules holds the format's numbers, and only Delivery reads a kind.

{{figure: no-ball}}

{{fig:no-ball}} is Sam's no-ball, delivery 8. Follow it from the front to the scorecard's shares and back.

{{figure: fix-three}}

{{fig:fix-three}} is the correction of delivery 3. Look at call 3: the fresh scorecard meets every check a live delivery would.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: what is sent, the over and role rules, what's refused |
| 8 | Steps 1 and 2: runs, overs, and the check before the change |
| 8 | Steps 3 to 5: the over, the two maps, the end of the innings |
| 7 | Steps 6 and 7: extras, and who gets which runs |
| 5 | Step 8: wickets and the bowler's credit |
| 8 | Steps 9 and 10: the log, and the replay |
| 4 | Step 11, or a change from Go deeper |

Write accepts, apply and the replay in full. If time runs short, speak the extras, but trace the correction of delivery 5.

What each level should show:

{{levels}}

## Recap {#recap}

Each delivery broke the design once.

1. Ann's 4: two counts, and overs worked out.
2. Ben's 7 runs: a check that changes nothing, then a change.
3. Sam at 0.3: the over is a count and two names.
4. Ann sent to bowl: two maps of lines.
5. The twelfth legal ball: Rules, and closed worked out.
6. Sam's wide: the delivery says if it is legal.
7. The no-ball's 5: each delivery says who gets its runs.
8. Ben run out: no credit for Sam.
9. Delivery 3 typed wrong: a log of every delivery.
10. The fix: replay a copy, swap only if all pass.
11. Uma and Vic: one lock on the front.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### A free hit after a no-ball {#free-hit}

"After a no-ball the next delivery is a free hit, and the batter can only be run out on it. Where does that go?" Of our five ways out, that leaves run out alone.

{{figure: twist-free-hit}}

Look at the changed box: only Scorecard. It is a rule about which delivery is allowed, so it sits in accepts, which refuses any wicket but a run out while a flag is set. apply sets the flag after a no-ball and clears it after a legal ball, so a wide keeps it. A replay rebuilds the flag for free.

### At most four overs for each bowler {#bowler-limit}

"In a 20-over game one bowler may bowl at most 4 overs, and a Test has no such limit. How do formats plug in?"

{{figure: twist-bowler-limit}}

Look at the changed boxes: a new number, and one more question. Rules gains an overs limit for each bowler, none for a Test. On an over's first delivery, accepts refuses a bowler whose line already holds the limit times six legal balls. A format is new numbers, not a new class.

### A second innings with a score to pass {#chase}

"After the first innings the other side bats, and the match ends when they pass the target. What changes?"

{{figure: twist-chase}}

Look at the new box: Match. It holds two Innings and hands the second a target, the first total plus 1. closed also becomes true once the runs reach it, so Rules holds the target. Only the Match says who won, and every rule of an innings stays.

### Push each delivery to fans {#live-feed}

"Fans want a push after every delivery. What changes?"

{{figure: twist-live-feed}}

Look at the new box: one small interface, a list of methods a class promises to have. The Innings tells whoever listens after each delivery, without knowing who: the **Observer pattern**. After a correction it sends one fresh copy of the figures. Send outside the lock, so a slow fan holds up no scorer.

### Keep the corrections in the log too {#kept-corrections}

{{figure: kept-corrections}}

Look at the added entries. Ours rewrites an entry; event sourcing in full never does. A correction is an entry of its own, so the app can show what was typed and what replaced it, and the replay applies the latest version of each number. It also allows a fix of several deliveries at once, such as who bowled a whole over, which one-by-one corrections refuse.

### An innings with no limit {#long-innings}

{{figure: long-innings}}

Look at the fix: it starts from a copy, not the first delivery. With no limit, every replay grows with the innings. A delivery's figures depend only on those before it, so keep a copy of the scorecard at each over's end, and replay from the last copy before the fix. The cost is a scorecard an over in memory, and copies to drop after an undo.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Java has a file for each of the seven classes. Python keeps them in five files, with CricketScorer in `solution.py`.

{{timeplan}}

Get plain deliveries right first, with the check and the over, then extras, wickets, and the replay last. Leave time for a demo of the two overs. Expect: where the check lives, why no Over class, how a fix can fail.

### In an implementation round {#stage-by-stage}

Balls is steps 1 to 5, extras 6 and 7, wickets 8, and corrections 9 and 10; step 11 has no stage. The tests that catch people: a bowler changed mid-over, the wide that opens an over, byes wrongly charged to the bowler, and a fix that breaks a later delivery.
