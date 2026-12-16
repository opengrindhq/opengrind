## The question {#question}

Design a game of snakes and ladders. Two to four players take turns moving counters up a numbered board. Land on the foot of a ladder and you climb; land on a snake's head and you slide down. The first to reach the last square exactly wins.

{{figure: board}}

We'll follow one small game, on a board of 12 squares. A ladder runs from 3 up to 9, and a snake from 10 down to 4. Nia is player 1 and Omar is player 2, and both start off the board, on square 0.

Nia rolls 3, lands on the ladder and climbs to 9. Then Omar rolls 5. You can play every case on this page with a finger on that board.

Here's one problem to keep in mind. Each player rolls on a phone, and the phone sends the roll to our code. Nia's first roll goes out, and no answer comes back. So her phone sends it again.

{{figure: two-threes}}

She rolled once, and two rolls arrived. Who moves, and where to? Step 11 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How big is the board, and where do players start? | Squares 1 to the size given. Two to four players, numbered from 1, all start on square 0. |
| Who goes next, and can two counters share a square? | Player 1 first, then in number order, round and round. Counters can share a square. |
| Can one snake or ladder lead to another? | No. You go to the other end at once and stop there. The board refuses a jump that would lead into another. |
| Must a player land exactly on the last square? | Yes. A roll that goes past it is wasted: they stay, and the turn passes. |
| Who rolls the die? | You are handed the roll, so any game can be played again. It's 1 to 6 for now. Expect other dice. |
| What comes back for a roll of 9, or a player who isn't there? | -1. Nothing throws, and a bad roll changes nothing, not even whose turn it is. |
| Will the rule for who goes next change? | Yes. Expect a roll that earns another turn. |
| Can two calls arrive at once, or the same one twice? | Build for one call at a time. Then be ready to say what goes wrong. |

So we build four things.

- A turn for the player whose turn it is, which says where they end.
- A board that holds snakes and ladders, and refuses one that doesn't fit.
- Answers to three questions: whose turn, where is a player, and who won.
- Dice and a board that can change without touching the turn.

We leave out drawing the board, names and colours, and second place. Nobody can take a snake away once it's there. And no die rolls itself yet: Go deeper adds one.

## Step 1: Write one turn on an empty board {#one-turn}

Nia rolls 3, and nothing happens. No code knows that it's her turn, or that she's on square 0.

> Think first: Nia rolls 3. What does one turn have to work out, in order, before Omar can roll?

It's tempting to start from the nouns, with a class for each: Square, Snake, Ladder, Counter, Die. Ask what a Square object could do that the number 7 can't. Nothing yet, so a square stays a number.

Start from what a turn does. It asks four questions, always in this order.

{{figure: four-questions}}

With no snakes or ladders, each answer is short. The roll says how far, and the square plus the roll says where the move ends. Nobody has won yet. The next number goes next, and after the last player it's player 1 again.

The code must remember only two things between turns: where each player is, and whose turn it is. So there's one class, Game. It keeps a small Player for each person, with a number and a square, and an index that points at the player whose turn it is.

```java
Player play(int roll) {
    Player player = players.get(index);
    player.square = player.square + roll;
    index = (index + 1) % players.size();
    return player;
}
```

```python
def play(self, roll):
    player = self.players[self.index]
    player.square = player.square + roll
    self.index = (self.index + 1) % len(self.players)
    return player
```

{{figure: map@one-turn}}

Nia goes to 3, Omar goes to 5, and it's Nia's turn again. "Is the game over?" has no line here yet.

The danger is that this method works. Every rule we add now has a tempting place to go, right inside it. Watch which ones really belong there.

And look where Nia stands. Square 3 is the foot of a ladder, and our game doesn't know that the ladder exists.

## Step 2: Keep snakes and ladders in one map {#one-map}

Nia should be on 9, not on 3. Our turn answers "where does the move end?" with a sum, and a ladder isn't a sum.

> Think first: What does a ladder do to a counter that a snake doesn't, and what does that say about how to store them?

A snake moves a counter from one square to another. So does a ladder. They differ only in which end is higher. So both are one thing, a **jump**: a start square and an end square.

| Option | Verdict |
|---|---|
| A Snake class and a Ladder class, with a list of each | Works at a cost: two lists to search, and two classes that differ only in which way they point |
| An object for each square, which knows its jump | Works at a cost: twelve objects to hold two jumps, and ten of them have nothing to say |
| One map from start to end | Our pick |

A map is a table that looks up one value by its key. Here the key is the start square, and the value is the end.

{{figure: two-lists}}

A square that isn't in the map ends where it is. So a landing is one lookup, whatever is on the board.

{{figure: lookup}}

The map and the size belong together, in a new class called Board. It answers one question for the game: if you land here, where do you stop?

{{code: Board.landOn}}

The turn changes in one place. The new square is now whatever the board gives back for the square plus the roll.

{{figure: map@one-map}}

The game is handed its board when it's made. So another layout is another Board, and the turn stays as it is.

There's a small loss: the map no longer says "snake" or "ladder". If a screen needs the word, compare the two ends.

But this map takes any pair of squares we give it, and some pairs make trouble.

## Step 3: Refuse a jump that leads into another {#no-chains}

Someone adds a ladder from 4 up to 10. Nia, on 9, rolls 1 and lands on the snake's head. The snake drops her to 4, and the new ladder lifts her to 10, where the snake has her again.

{{figure: jump-loop}}

If the code keeps following jumps, her turn never ends.

> Think first: A new ladder from 4 to 10 would meet the snake from 10 to 4. Where in the code should that be stopped?

We were told the rule: one jump, then stop, and no jump may lead into another. We could watch for it on every landing. Or we could check once, when the jump is added.

Check when it's added. The board is free of chains from that moment on, and a landing stays one lookup. A new jump must pass these checks.

1. It points the right way: down for a snake, up for a ladder.
2. It starts on the board, but never on the last square. It ends on the board too.
3. No jump starts on that square already.
4. It doesn't start where another jump ends.
5. It doesn't end where another jump starts.

The last two are the ones that stop chains. If any check fails, the answer is false, and the map is untouched.

{{figure: jump-checks}}

The first check is the only difference between the two kinds. A snake's method is the same as this one, with the test turned round.

{{code: Board.addLadder}}

The other four checks are shared.

{{code: Board.addJump}}

{{figure: map@no-chains}}

A jump may be added in the middle of a game. A player already standing on its start stays put until they move again, because only a landing asks the board.

Each add looks through the ends of all the jumps. Boards have a few dozen at most, and adding is rare, so that's cheap.

The board now refuses a bad jump. The turn still takes any roll it's given.

## Step 4: Refuse a bad roll before anything moves {#refuse-first}

A roll of 8 arrives on Nia's first turn. No die in this game shows an 8. Our turn moves her there all the same, and then it's Omar's go.

> Think first: A roll of 8 arrives on Nia's turn. What should be different once the call returns?

Nothing at all, not even whose turn it is. So every check must come before every change.

{{figure: refused}}

In {{fig:refused}}, the first design finds out too late: a player has moved and the turn has passed. The second asks first whether this is a roll at all, from 1 to 6. Only then does it touch anything.

For a refused roll, the game gives back nothing: `null` in Java, `None` in Python. Callers shouldn't have to know that. They were promised -1.

So put one thin class in front, SnakeAndLadder. It owns the board and the game, passes each call along, and turns "nothing" into the answer that call promised. For a square that's -1. For "who won?" and "whose turn?" it's 0, which means nobody.

{{figure: map@refuse-first}}

A player who isn't in the game is the same "nothing". The game looks the number up.

{{code: Game.player}}

And the front turns a missing player into -1. A small helper does it, `squareOf`, or `_square_of` in Python.

{{code: SnakeAndLadder.position}}

A turn's answer goes through the same helper.

```java
int takeTurn(int roll) {
    return squareOf(game.play(roll));
}
```

```python
def take_turn(self, roll):
    return self._square_of(self.game.play(roll))
```

Now Nia's 8 returns -1. She's still on 0, and it's still her turn. She rolls 3, climbs the ladder to 9, and the turn passes to Omar.

This costs one more class with no rule of its own. And -1 says only "refused", not why.

So an 8 isn't a roll. But what about a fair roll of 6 that there's no room for?

## Step 5: Waste a roll that goes past the end {#exact-finish}

Omar is on 7 and rolls 6. That makes 13, and the board stops at 12. Our turn puts him on a square that isn't there.

{{figure: past-the-end}}

> Think first: Omar is on 7 of 12 and rolls 6. Where does he end, and who goes next?

The finish must be exact. So a roll that would pass the last square leaves the player where they are. Putting him on 12 would hand him a win he didn't earn.

But it was a fair roll, so his turn is used up, and it's Nia's go. If we refused it instead, he could keep rolling until a 5 came, while she waits.

That makes three kinds of roll, and it pays to keep them apart.

{{figure: three-rolls}}

A refused roll wasn't a roll, so nothing changes. A wasted roll was a roll with no room: nobody moves, and the turn passes. It returns 7, the square he's on, not -1. A used roll moves the player and passes the turn.

In the code it's one test, which you'll see in the whole turn at the end of step 6. Only if the new square is on the board does the player move. The line that passes the turn stays outside that test.

{{figure: map@exact-finish}}

A player near the end may wait many turns for the right roll. That's the game's rule, not our fault. And the game now compares a square with the board's size, which is really the board's business. Go deeper moves it, when that rule changes.

Omar's next roll is a 5, and he lands on 12. Nothing notices.

## Step 6: Look for a winner after the jump {#one-winner}

Say we add a check: you win if your square plus the roll is the last square. Now take a board with one ladder, from 6 up to 12. Omar is on 5 and rolls 1. The check sees 6 and no win, and then he climbs.

He's standing on the last square, and the game goes on. He never moves again, because every roll he makes goes past the end.

> Think first: A ladder can end on the last square. At what moment in a turn should the code ask whether someone has won?

Ask last, from the square where the player stopped, after the board has answered.

{{figure: ladder-home}}

Then remember the winner. That one field, `wonBy`, is empty until someone wins. It's the whole "game over" state.

{{figure: game-life}}

While it's empty, we're playing. Once it's set, every roll is refused before anything else is looked at. The turn doesn't pass after a win, because there's no next turn.

{{code: Game.winner}}

Here's the whole turn so far, with every rule we've met.

```java
Player play(int roll) {
    if (wonBy != null || roll < 1 || roll > 6) {
        return null;
    }
    Player player = players.get(index);
    int target = player.square + roll;
    if (target <= board.size) {
        player.square = board.landOn(target);
    }
    if (player.square == board.size) {
        wonBy = player;
    } else {
        index = (index + 1) % players.size();
    }
    return player;
}
```

```python
def play(self, roll):
    if self.won_by is not None or roll < 1 or roll > 6:
        return None
    player = self.players[self.index]
    target = player.square + roll
    if target <= self.board.size:
        player.square = self.board.land_on(target)
    if player.square == self.board.size:
        self.won_by = player
    else:
        self.index = (self.index + 1) % len(self.players)
    return player
```

{{figure: map@one-winner}}

The cost is one more check at the top of every turn. And each rule has only been tried alone. Nobody has played a whole game through them.

## Step 7: Play the whole game by hand {#trace}

An interviewer will say "show me it works". Play eight rolls, then a ninth after the win, with a line for each. Do it before they ask. A trace finds mistakes while they're cheap to fix.

> Think first: Nia is on 9 and Omar on 7, and it's Omar's turn. He rolls 6, Nia rolls 2, he rolls 5. What does each call return?

After each roll, say four things aloud: who rolled, what came back, where both players are, and who's next.

Choose rolls that visit every rule: the ladder, the snake, the roll with no room, the exact finish, and one roll after the win.

{{figure: trace}}

Slow down in three places, since code usually goes wrong there.

1. Nia's second landing on 9. It's the top of the ladder, and nothing happens. The map is looked up by start squares, and 9 isn't one.
2. Omar's 6. It's wasted, not refused. The call returns 7, and the turn passes to Nia.
3. The roll after the win. It returns -1, both players stay put, and "whose turn?" answers 0.

That's a few minutes of the round, well spent. The game is right for one die with six faces.

Then someone puts two dice on the table.

## Step 8: Let the dice say how far {#other-dice}

Nia and Omar start a new game with two dice. Nia shows 3 and 5, which makes 8, and our turn refuses it. The rule "a roll is 1 to 6" is written inside the turn.

> Think first: Two dice show 3 and 5, and our game refuses the roll. Whose rule was "1 to 6", and where should it live?

It was never the turn's rule. It belongs to the dice.

| Option | Verdict |
|---|---|
| Change 6 to 12 in the turn when two dice are in use | Works at a cost: each new set of dice is one more branch in the method every roll goes through |
| Take only the total, and check it against the smallest and the largest | Works at a cost: a total hides the faces. If a faulty die reads 7 beside a 1, we're told 8 and can't refuse it |
| A cup of dice that is given each face | Our pick |

So "how far?" gets a home, a class called DiceCup. It knows how many dice there are, and how many faces each has. Give it the face shown on each die. It answers with the squares to move, or with -1 if that isn't a roll of these dice.

{{figure: cup}}

{{code: DiceCup.steps}}

The game holds a cup, and its `play` now takes the list of faces and hands it to the cup. To change dice, it swaps in another cup, from the next turn on, and nobody loses their square. The cup's `fits` method says which sets are allowed: 1 to 4 dice, with 2 to 12 faces. For any other choice the answer is false, and the old cup stays.

{{code: Game.useDice}}

What about `takeTurn`, the call from step 4, with its one number? One roll of one die is a list of one value. With two dice in use the cup refuses that list, so this call needs no check of its own.

{{code: SnakeAndLadder.takeTurn}}

In Java, the game's field is a Die, and DiceCup is the one kind of Die we have. Die is an **interface**: a type that names the methods a class must have, and not how they work. Here it's one method, `steps`. Python needs no such type: any object with that method will do.

{{figure: map@other-dice}}

We pay one more class, and in Java an interface with only one class behind it for now. Game still names DiceCup in `useDice`, where it makes one.

How far is now the dice's answer, and where a move lands is the board's. Who goes next is still a line inside the turn.

## Step 9: Give "who goes next" a class of its own {#who-is-next}

Now a house rule: roll a six, and you go again. Nia is on 9 and Omar on 5. She rolls 6, there's no room, and our turn passes to Omar. By the house rule it's still hers.

> Think first: A six now earns another turn. Which of the turn's four questions changed, and where should its answer live?

Only "who goes next?" changed. The dice, the board and the win are as they were.

| Option | Verdict |
|---|---|
| An `if` in the turn itself | Works at a cost: fine for one rule, but the next one lands in the same method |
| A flag on the player, "goes again" | Works at a cost: it must be cleared when the turn passes, so two classes hold one rule |
| A class that is told each roll, and says who is next | Our pick |

So that line moves out of Game into TurnOrder. It holds the index, and the total that earns another go, with 0 for none. After each turn the game tells it the roll's total, and it decides.

The total is all it needs to hear. Whether the player could move doesn't matter, so a wasted six still earns a turn.

Callers set the total through `setExtraTurn`, or `set_extra_turn` in Python. A total below 0 is refused with false, and changes nothing.

Here's the finished turn.

{{code: Game.play}}

Read it against step 1. It's the same four questions, but each is now asked of the class that knows.

{{figure: play}}

The order of the lines does the rest. A refused roll returns before the turn order hears of it. A winning roll never reaches it either, so a six that wins earns no extra turn.

"Whose turn is it?" asks the same class, unless the game is over.

{{code: Game.current}}

{{figure: map@who-is-next}}

When an interviewer asks what changed for the house rule, {{fig:twist-extra-turn}} is the answer.

{{figure: twist-extra-turn}}

TurnOrder is new. Game hands its index over and asks, and the front passes one more call along. The board, the dice and the player don't change.

It's one more small class, and a reader must open it to learn who goes next.

Then Nia rolls a six, and another, and another. Omar hasn't touched the dice for a while.

## Step 10: Stop after two extra turns {#two-in-a-row}

Nia, on 9, rolls 6 again and again. There's no room for any of them, and each one earns another turn. Omar can't play until she stops.

So the rule needs an end: two extra turns in a row, and no more.

> Think first: At most two extra turns in a row. Where do you keep the count, and when does it go back to 0?

The count is about turns in a row, so it lives in the turn order. A count on each player would work, but only one of them could ever be above 0. The code calls it `streak`.

{{figure: sixes}}

Follow {{fig:sixes}}. The count goes up by one each time the same player goes again. At two, the turn passes whatever the roll.

Whenever the turn passes, for any reason, the count goes back to 0. Leave that out, and Nia's count is handed to Omar, whose first six then earns him nothing.

{{code: TurnOrder.advance}}

A refused roll isn't a turn. This method never hears of it, so the count stays as it was.

{{figure: map@two-in-a-row}}

It's one more number to keep, and to save if a game is stopped halfway.

Every rule is right now, for rolls that arrive once. Nia's phone sent hers twice.

## Step 11: Say which turn a roll is for {#sent-twice}

This is the problem from the start. Nia's phone sends her 3 and gets no answer, so it sends the 3 again. The first one put her on 9 and passed the turn. The second one moves Omar, who hasn't rolled, up the ladder to 9.

{{figure: sent-twice}}

> Think first: Nia's 3 arrives twice. After the first, it's Omar's turn. How can the code tell that the second isn't his?

It can't. Our call says how far, and never says for which turn. So any roll that arrives belongs to whoever is next.

We can't ask the phone to stop, either. It got no answer, and it can't tell a lost roll from a lost reply. Sending again is the right thing to do.

| Option | Verdict |
|---|---|
| Ignore a roll that comes soon after the last one | Breaks: a retry can come after any wait, and Omar may roll quickly |
| Send the player's number with the roll | Breaks: with the house rule, Nia, on 0, rolls 6 and stands on 6. It's still her turn. The same 6 sent again takes her to 12, and she wins |
| Send the turn's number with the roll | Our pick |

So number the turns from 1, and let each roll carry its number. TurnOrder keeps the number of the turn being played. The game refuses a roll for any other turn before it asks the dice.

```java
// in Game
Player play(int turn, List<Integer> values) {
    if (turn != turns.number()) {
        return null;
    }
    return play(values);
}

// in TurnOrder
int number() {
    return number;
}

// the first line of its advance
number++;
```

```python
def play_for(self, turn, values):  # in Game
    if turn != self.turns.number:
        return None
    return self.play(values)

self.number += 1  # in TurnOrder, the first line of advance
```

The number goes up on every used turn, extra ones included. A refused roll doesn't reach `advance`, so it doesn't count.

{{figure: sent-twice-numbered}}

Now the roll is **idempotent**: sending it twice changes the game no more than sending it once. The second try gets -1. So the phone asks for Nia's position and shows 9, which is right. Then Omar rolls 5, for turn 2, and goes to 5.

{{figure: map@sent-twice}}

The call has changed, and that's the price. A phone must first ask which turn it is, with a new call, `turnNumber()`. When it sends again, it must send the number it used the first time, not ask for a new one.

The code the tests run leaves this step out on purpose, since they send a roll alone, one call at a time. In the final design, each line this step brings starts with the word "added".

A check followed by a change has one more gap, when two calls land at the same instant. *Two rolls at the same instant*, in Go deeper, closes it.

## The final design {#final}

Here's the whole game. The lines that start with "added" are step 11's, and the rest is the code the tests run.

{{figure: map}}

Read it from the left. Callers talk to SnakeAndLadder, which owns a board and a game. Game runs the turn, keeps the players, and remembers who won.

A solid line out of a box is also a field in that class, so the box doesn't repeat it. Game's lines stand for its players, turn order, dice and board. Only `wonBy` is written inside.

Now follow one ordinary turn through the tested code, the third of our game.

{{figure: snake-turn}}

Each question has one home, so each change has one place to start. A new kind of dice is a new class that implements Die, handed to Game. A new layout is another Board, and a new rule for who's next goes in TurnOrder. Some changes reach Game as well, and Go deeper says which.

## In the interview {#interview}

Everyone knows this game, so interviewers watch how you split the turn. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: exact finish, no chains, who rolls |
| 10 | Steps 1 to 3: one turn, the map, the checks on a jump |
| 8 | Steps 4 to 6: refused, wasted, won |
| 4 | Step 7: the game by hand |
| 6 | Step 8: other dice |
| 6 | Steps 9 and 10: another turn, and its limit |
| 6 | Step 11: the same roll twice |

Say early why there's no Snake class. Write `play` and the checks on a jump in full, since that's where the rules are. The rest can be a name and a line of talk.

Don't open with Die and TurnOrder. Write the turn plainly, and move a line out when a rule outgrows it. If time runs short, speak step 10 and keep the trace.

What each level should show:

{{levels}}

## Recap {#recap}

We wrote one turn, and let a small game break it line by line.

1. A roll that nobody remembered: four questions, and two things to keep.
2. A ladder the game couldn't see: one map from start to end.
3. A ladder that met a snake: checks when a jump is added.
4. A roll no die can make: check first, then change.
5. A roll with no room: wasted, and the turn still passes.
6. A win at the top of a ladder: look after the jump.
7. Every rule together: a game played by hand.
8. Two dice: a cup that says how far.
9. A six that earns a turn: a class for who goes next.
10. A six after a six after a six: a count that stops at two.
11. A roll sent twice: a number for each turn.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### A roll that bounces back from the end {#bounce}

"A roll that goes past the last square should now bounce back by the squares left over."

{{figure: twist-bounce-back}}

Where a move ends is the board's question. So the board gets one method that takes the square a roll reaches, even past the end.

Nia, on 9, rolls 5 and reaches 14, two past the end. The method bounces her to 10, then looks 10 up in the map as usual. That's the snake's head, so she stops on 4.

Game changes too: it gives up its own test for passing the end, and always asks the board. The dice, the turn order and the player stay the same. No roll is wasted any more.

Then ask about a bounce longer than the board. Four dice of twelve faces can move 48, far past both ends of our 12 squares. Should it bounce again off the start, or leave the player where they are? Agree on one before you write it.

### A square that costs you a turn {#lost-turn}

"Some squares now make you miss your next turn."

{{figure: twist-miss-a-turn}}

Two classes get new work. The board keeps which squares cost a turn, beside the map of jumps. The turn order keeps who owes one. When it reaches a player who owes, it clears the debt and moves on to the next.

Game passes the news from one to the other, so its turn gains a line. The front gets a call to mark such a square. The dice and the player don't change.

If everyone owes a turn, each is skipped once, every debt is cleared, and play goes on. Ask what happens when a six lands you there. We'd let the extra turn come first, and take the missed turn later.

Some interviewers want more: a small Effect class for what a square does, with a jump and a lost turn as its two kinds. Both designs keep that knowledge in one part of the board, which is what matters.

They differ in when the class pays. With two kinds, two small tables are easier to read. At three, we'd write the class.

### Dice that roll themselves {#random-dice}

"In a real game the die must be random, but the tests must stay repeatable."

{{figure: twist-random-die}}

Today a Die turns faces into squares. It can't make a roll. So the interface gains a second method, `roll`, which gives back a list of faces, and the game gets a turn with no values. That turn asks the dice for a roll, and plays it as usual.

A new class, RandomCup, makes its faces from a random source. DiceCup must have the method too, and it has no faces of its own to give. So it gives back an empty list, and `steps` already refuses that. Asking a plain cup to roll is a refused turn, with nothing changed.

The source is handed in, made from a **seed**: a number that fixes every random value after it. The same seed gives the same rolls, so a test can play the same game twice.

There's one more change. `useDice` makes a DiceCup itself, so Game needs a way to be handed any Die.

With two kinds of dice, say the shape's name, the **strategy pattern**. It means things with the same method in classes of their own, so one can be swapped for another.

### A game stopped tonight, carried on tomorrow {#stop-tonight}

"Players want to stop a game tonight and carry on tomorrow. What do you keep?"

{{figure: twist-save-and-resume}}

All of it is in memory, so a restart loses everything. Each class writes down its own part, and Game collects them.

- Board: the size and the jumps.
- Player: a number and a square, for each.
- TurnOrder: whose turn it is, the total that earns a turn, and the count so far. With step 11, the turn's number too.
- DiceCup: how many dice, and how many faces.

The winner needs no line of its own: it's whoever stands on the last square. The count is the one people forget. Without it, a player who has had two extra turns can get two more after a restart.

When do you save? After each used turn, and after a new jump, new dice or a new house rule. Always save before answering. Otherwise a crash can lose a turn that a player has already seen on the screen.

### Two rolls at the same instant {#two-callers}

Step 11 stops a roll that comes later. Now both copies of Nia's 3 arrive together, on two threads: two callers that run at the same time.

{{figure: one-roll-wins}}

Each copy checks the number before the other has moved anyone, so both pass.

The first takes her from 0 to 9. Before it can pass the turn, the second asks who is playing, and it's still Nia. So it finds her on 9 and takes her to 12. She wins the game with one roll.

The check and the change must happen as one step. So give each game a lock, something only one caller can hold while the others wait. Hold it for the whole turn.

```java
synchronized int takeTurn(int turn, int roll) {
    return squareOf(game.play(turn, List.of(roll)));
}
```

```python
def take_turn(self, turn, roll):
    with self.lock:  # threading.Lock(), made in __init__
        return self._square_of(self.game.play_for(turn, [roll]))
```

{{figure: one-roll-locked}}

The second copy waits, finds the game at turn 2, and is refused.

Every public method of SnakeAndLadder takes the same lock. The ones that only read need it, or they could see a player moved and the turn not yet passed. Adding a jump needs it too. The lock belongs to one game, so two games never wait for each other.

You need both fixes. A lock alone still lets a late copy move Omar. A number alone still lets two copies in together. The tests make one call at a time, so the tested code has neither.

### A board nobody can finish {#fair-board}

A layout is only data: a size, and pairs of squares. Read them from a file, and add them one by one. Once it's built, one Board can serve many games, because it knows nothing about players.

But every jump can pass our checks, and the board can still be impossible.

{{figure: snake-wall}}

Six snakes start on six squares in a row. From the square before them, every roll of one die lands on a head. From further back no roll clears the row, so nobody gets past.

A ladder over the row would open it, and so would two dice. So the answer depends on the dice in use as well as the board.

Check it when a layout is loaded. Start from 0 and try every total the dice can make, through the board's own landing rule. Do the same from each new square you reach. If the last square never turns up, refuse the layout.

### In a machine coding round {#coding-round}

You have about two hours, and the code must run. The reviewer opens the file tree first, so give each job a file.

- The class the callers use: `solution.py`, or `SnakeAndLadder.java`.
- The turn and the winner: `game.py`, or `Game.java`.
- The squares and the jumps: `board.py`, or `Board.java`.
- The dice: `dice.py`, or `Die.java` and `DiceCup.java`.
- Whose turn it is: `turns.py`, or `TurnOrder.java`, with `Player.java` beside it.

{{timeplan}}

Finish a whole game with one die before you touch the dice. Extra turns come last, and they should leave the board and the cup alone.

Write a demo that plays our eight rolls and prints a line for each: who, what came back, both squares, who's next. Keep ten minutes for a change made live.

Then expect these.

- "Why is there no Snake class?" Ask what it would do that a ladder wouldn't, as step 2 does.
- "Where do other dice go?" A new class with a `steps` method, and a way to hand it to Game.
- "What comes back after a win?" A refused roll, -1, and 0 for whose turn it is.
- "How would you test the board alone?" Make one, add two jumps, and ask where landings end. It needs no game.

### In an implementation round {#stage-by-stage}

You write working code against tests, in three parts. The code in the steps is the finished version, so leave out what a later part adds until you get there.

**Board and turns** is steps 1 to 7. A turn is one lookup, however big the board is. Adding a jump looks through the jumps already there. These tests catch people:

- a wasted roll, which passes the turn, and a refused one, which doesn't
- a ladder that ends on the last square
- a jump added under a player, who must stay put

**Other dice** is step 8. A turn now adds up one face for each die. These tests catch people:

- one value for two dice, and an empty list
- a face that the die doesn't have, hidden in a fair total
- dice changed in the middle of a game, which must move nobody

**Roll again** is steps 9 and 10. Deciding who's next is one comparison. These tests catch people:

- a wasted roll that still earns a turn
- a third six in a row, and then the next player's first
- a winning six, which ends the game

Step 11 isn't tested, so leave it out unless you're asked.
