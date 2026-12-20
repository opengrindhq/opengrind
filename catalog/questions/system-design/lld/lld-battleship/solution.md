## The question {#question}

Design Battleship. Two players each hide ships on a grid of their own, then take turns firing at a square of the other's grid. Each shot is answered with a miss, a hit or a sunk ship: one with every square it covers hit. The game ends when one side has no ships left.

We'll follow one short game. A and B each have a grid four squares a side. Rows and columns count from 0, and a square is written (row, column).

A places Tug, 2 long, going right along row 0 from the corner. A's Sub, 3 long, goes down column 3 from row 1. B places a Tug in the very same squares, and Skiff, 1 long, at (2, 2).

{{figure: fleets}}

{{fig:fleets}} shows both grids once every ship is in. A fires first. A hits B's Tug at (0, 0), sinks it at (0, 1), misses once, and sinks Skiff with the shot that wins. In between, B hits A's Tug once and A's Sub once, and misses once.

Here's one problem to keep in mind. A's first shot hits B's Tug at (0, 0). Then A asks to see B's grid. B's grid also holds Tug at (0, 1), and Skiff at (2, 2).

{{figure: fog}}

What may A's view show, in the right half of {{fig:fog}}? Step 9 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How big is the grid, and who plays? | Size by size, at least 1, with rows and columns from 0, and a few dozen squares a side at most. The players are A and B; any other name, such as C, is refused. |
| Is there a fixed fleet? May ships touch, or share squares? | No fixed fleet: any ships that fit, placed one at a time. Ships may touch. Each player has their own grid and names, so both may use the same squares and the same name. |
| When is a placement refused? | An unknown player, an empty or reused name, a length below 1, a cell off the grid or already taken, or after the start. |
| When does play begin, and who fires first? | Once both players have at least one ship. Start works once, and A fires first. |
| What does a shot answer? | Miss, hit, or sunk when it hits the last unhit cell of a ship, in any order. The shot that sinks a player's last ship answers win instead. |
| Does a hit earn another shot? Which shots are refused? | No: every accepted shot passes the turn. A shot is refused before the start, after the win, out of turn, from an unknown player, off the grid, or at a cell that player already fired at. |
| What may each player see? | Their own ships and every shot at them. Of the enemy's grid, only what their own shots showed. Views work at any time. |
| Will ships always be straight? Can two calls come at once? | Expect ships of other shapes later. Design for one call at a time, and be ready to say what breaks with two. |

So we build six things.

- Each player places ships on their own grid, and any that don't fit are refused.
- The game starts once both players have ships, with A first.
- Each shot is answered with miss, hit, sunk or win, and passes the turn.
- Shots out of turn, repeated, off the grid or outside the game are refused.
- Each player sees their own grid, and of the enemy only what their shots showed.
- Later, ships of other shapes, without changing how shots, sinking or views work.

Two promises sit above the rest. A refused request returns false, 0, the empty string or an empty list. It never throws, and changes nothing, the turn included. And nothing is random: the same calls always give the same answers.

We leave out a screen, timers and a main program: the tests call one class. There's no random placement or fixed fleet, and a placed ship never moves. A computer player, more players and two calls at once are out too; Go deeper says how the first and last fit.

## Step 1: Make a ship the cells it covers {#ship-cells}

A places Tug, 2 long, at (0, 0), going right. Then A tries Sub, 3 long, at (0, 1), going down. Sub would cross Tug at (0, 1), and nothing yet can tell.

> Think first: Tug is placed. Sub would start at (0, 1) and go down. What must each ship remember so anyone can tell they cross?

The prompt has many nouns. Start with the one every question is about: the ship.

It's tempting to begin with a Grid class and a Square for every square. But most hold nothing. Let the grid come when something must hold the ships.

A ship is placed by a start, a length and a direction, right or down. So the first idea is to keep those three. Then every later question, such as "is (0, 1) taken?", must rebuild the squares from them.

| Option | Verdict |
|---|---|
| Keep each ship's start, length and direction | Works at a cost: crossing becomes geometry, with a case for each pair of directions, and every later question rebuilds the cells |
| Keep the list of cells each ship covers | Our pick |

{{figure: crossing}}

{{fig:crossing}} shows both ways. Kept as a start, a length and a direction, Tug and Sub share nothing you can see. Kept as cells, Tug is (0, 0) and (0, 1), and Sub would be (0, 1), (1, 1) and (2, 1). Both hold (0, 1), so they cross.

So a ship keeps the squares it covers. A Cell is a row and a column. Two cells with the same row and the same column must be equal, even when they are two different objects.

Each piece of code is shown in Java and in Python. Names are written the Java way here; Python spells them in snake_case, such as ship_count.

{{code: Cell}}

Compared the default way, by which object it is, Tug's (0, 1) and Sub's (0, 1) are two objects. They'd compare as different, and the crossing would be missed.

In Java, Cell writes equals by hand. It also writes hashCode, the number a lookup table files an object under, so equal cells must give the same number. In Python, a frozen dataclass, a class whose fields can't change once set, writes both for us.

A Cell is a **value object**: a small object known only by what it holds, so two with the same values are equal. It never changes once made. Later, that lets a cell serve as a key, the value something is looked up by.

A Ship is a name and a list of cells. Ship.line builds the list from a name, a length, the start's row and column, and a flag, horizontal. For Tug, that's Tug, 2, 0, 0 and true, so it runs right. False would run down.

{{code: Ship.line}}

{{figure: map@ship-cells}}

The cost: a ship holds a cell for each square of its length, not three numbers.

Two ships cross when they share a cell. But nothing yet keeps A's ships, or checks a new one against them.

## Step 2: Check a ship against the board before writing it {#board}

A's next try at Sub starts at (2, 3), going down. Its last cell, (4, 3), is off a grid four squares a side. A then tries a second ship called Tug. Nothing knows the grid's size, A's names, or which squares are taken.

> Think first: A's Sub runs off the grid at its last cell. What must be true of the board after it says false?

A tempting order to rule out first: write each cell as it's checked, and stop at the first bad one.

{{figure: write-first}}

{{fig:write-first}} runs that on A's grid. The Sub at (2, 3) writes (2, 3) and (3, 3), then finds (4, 3) off the grid and says false. Those two squares stay taken.

Then A tries the good Sub, at (1, 3). It writes (1, 3), finds (2, 3) taken, and is refused too. Now (1, 3) is left behind as well, and A can't place Sub anywhere in column 3.

So check everything first, and write only after the last check passes. That needs a class that knows the grid: Board, one player's grid. It keeps its size, the ships by name, and a map from each covered cell to the ship on it.

A map is a lookup: give it a key, here a cell, and it gives back what was stored, here the ship on it. That's why equal cells had to be equal as objects.

{{figure: checks}}

The method place makes six checks, in the order {{fig:checks}} shows. The ship has a name, the name isn't used yet, and it has at least one cell. No cell is named twice. Every cell is on the grid, and none is in the map.

Only then does it write. The ship goes in under its name, and each of its cells goes into the map.

{{code: Board.place}}

{{code: Board.inGrid}}

The board checks the list it's handed, however it was made. A length of 0 gives an empty list, and place refuses it. A cell named twice is refused too, though a straight ship never makes one.

Here is A's whole placement, call by call.

- Tug: true.
- Sub at (0, 1) going down: false, because (0, 1) is in the map.
- Sub at (2, 3) going down: false, because (4, 3) is off the grid.
- Sub at (1, 3) going down: true, with cells (1, 3), (2, 3) and (3, 3).
- A second ship named Tug: false, since the name is used.
- Raft, 0 long: false, since it has no cells.

A has 2 ships.

Why a map, and not the list of ships? Reading every ship's cells for each new cell gives the right answers too. The map answers in one lookup.

{{figure: map@board}}

The cost: the map holds one entry for each ship cell, never more than the grid has squares.

One board works for A. But B wants a Tug in A's Tug's very squares.

## Step 3: Give the game a board for each player {#two-boards}

B places a Tug too, 2 long, at (0, 0), going right: the same name and the same squares as A's. One board would refuse it, and B has done nothing wrong.

> Think first: B wants a Tug in the same squares as A's. Where must B's ships live, and who finds them?

| Option | Verdict |
|---|---|
| One grid for both players, each cell marked with its owner | Breaks: B's Tug is refused at (0, 0), and every later rule must filter by owner; one slip shows A where B's ships are |
| A board for each player, held by a game | Our pick |

{{figure: shared}}

{{fig:shared}} shows both. On one shared grid, B's Tug meets A's Tug at (0, 0) and (0, 1), and is refused. On a board for B alone, B's Tug and Skiff go straight in.

So each player gets a board of their own. A new class, Game, holds one board for A and one for B, in a map from the player's name. A call for any other name finds no board.

The tests also ask how many ships a player has placed. The board counts the ships it holds. The game first looks up the player's board. There's no board for C, so the lookup finds nothing, and C's count is 0.

{{code: Board.shipCount}}

{{code: Game.shipCount}}

The second new class is Battleship, since the tests are written against a class of that name. We'll call it the front: the class the tests call. It builds the ship with Ship.line and passes the call on.

{{code: Battleship.placeShip}}

When the game has no answer, it gives null in Java and None in Python. The front turns that into an empty answer. For a placement that's false, and in later steps it's the empty string or an empty list.

The front holds no rule of its own. That makes it a **facade**: one small class in front that passes calls on, so the classes behind it can change.

Why not a Player class? It would hold one name and one board, which the game's map already does. It earns its place once a player decides something, as a computer does in Go deeper.

B's Tug goes in, and so does Skiff at (2, 2). B has 2 ships.

{{figure: map@two-boards}}

The cost: every call passes through two more classes, each pass one line.

Both fleets are in. But nothing says when placing ends.

## Step 4: Close the fleets when the game starts {#start}

Start, pressed before B has a ship, must say false. And once play is on, B tries to slip in Raft at (3, 3). That must be refused too.

> Think first: When may ships still be placed, and what must be true for start to say true?

One idea is to start the game by itself once both players have a ship. It breaks: the game would start the moment B placed Tug, and B's Skiff would then be refused.

So a call, start, marks when placing ends. Game keeps a flag, started, a field that is only true or false. start sets it once, and only when both boards hold a ship.

start also names the player on turn, who fires next: A. Before the start, nobody is on turn.

{{code: Game.start}}

Game.place now refuses every placement once started is set, before it asks the board.

{{code: Game.place}}

{{figure: phases@playing}}

{{fig:phases}} shows the game's first two phases. It's placing until start says true. Then it's playing, and no call takes it back.

In our game, start with only A's ships says false. Once B's two ships are in, start says true, with A on turn. Start again says false, and so does B's Raft at (3, 3). B still has 2 ships.

{{figure: map@start}}

The cost: one flag and one player's name more in Game.

A is on turn. But no board knows yet how to answer a shot.

## Step 5: Let the target's board answer a shot {#receive}

A fires at (0, 0). It's a shot at B's grid, and only B's board knows what is there.

> Think first: A fires at (0, 0). Which board answers, and what does it look at?

The game hands the cell to the other player's board, which answers. It refuses a cell off the grid, and a cell it has been fired at before.

For the second, the board keeps a set of shots. A set is a collection that holds each cell once, and says at once whether a cell is in it.

Otherwise the board adds the cell to its shots, and looks it up in the map. No ship there is a miss. A ship there is a hit. A refused shot records nothing at all.

Two wrong homes for the shots come up often.

- Mark a fired cell in the map. It breaks: a miss has no entry in the map to mark, so A could fire at the same water again and again.
- Keep one set of shots in the game, for both players. It breaks: B's shot at (0, 0) would be refused because A fired there.

{{figure: shot}}

{{fig:shot}} follows three shots. A fires at (0, 0), and B's map says Tug, so hit. B fires at (0, 0) too, and that goes to A's board. There the map says A's Tug, so hit.

A fires at (0, 0) again. It's in B's shots already, so it's refused.

Board.receive is shown whole in step 7, where its last line arrives.

{{figure: map@receive}}

The cost: each board remembers every cell fired at it.

But nothing stops A firing twice in a row, or out of turn.

## Step 6: Pass the turn only after a shot counts {#turns}

A hits B's Tug at (0, 0), and at once fires again, at (1, 1). A hit doesn't earn another shot here. So B should be on turn, and A's second shot should do nothing.

> Think first: A has just hit. A fires again at once. What happens, and when does the turn move?

Firing goes through the game. It checks, in order, that the game has started and the player is on turn. Only then does it ask the target's board.

{{figure: fire}}

{{fig:fire}} numbers the steps of A's first shot. If the board refuses, the turn stays where it is. Only a shot the board answers passes the turn, to the other player.

The turn moves last, after every check. A name not on turn fails the same check, so C needs no rule of its own.

Game.other gives the other player's name. It's only asked about the player on turn, so it never sees C.

{{code: Game.other}}

Two other orders come up.

- Pass the turn first, then fire. It breaks: A's repeat at (0, 0) is refused, yet B would be on turn.
- Let each board keep whose turn it is. It works at a cost: a board must then know the other player.

Here are the shots so far, in order. After the start, A is on turn.

- B fires at (0, 0): refused, still A.
- A fires at (0, 0): hit, now B.
- A fires at (1, 1): refused, still B.
- B fires at (0, 0): hit, now A.
- A fires at (0, 0) again: refused, still A.
- A fires at (4, 0), off the grid: refused, still A.
- C fires: refused, still A.

Game.fire is shown in step 8, where its last check arrives.

{{figure: map@turns}}

The cost: nothing new is kept, but fire must finish every check before it changes anything.

A now fires at (0, 1), the last cell of B's Tug not yet hit. The board says hit.

## Step 7: Let a ship say when it has sunk {#sunk}

A fires at (0, 1). Both of Tug's cells have now been hit, and the board says hit. A should hear sunk.

> Think first: A has hit both of Tug's cells. Who knows that Tug has sunk, and how?

A quick rule is that Tug sinks when its last cell, (0, 1), is hit. It breaks: hit at (0, 1) first and then (0, 0), Tug would never sink. A ship sinks when every cell is hit, in any order.

| Option | Verdict |
|---|---|
| Count the hits on each ship | Works at a cost: the ship trusts the board never to send a cell twice |
| Ask the board for any cell of that ship not yet fired at | Works at a cost: each hit reads the board's cells, though the ship knows its own |
| A set of the cells hit, kept by the ship | Our pick |

So the ship keeps the set of its cells that have been hit. The board, finding a ship at the cell, tells the ship, which adds the cell. A ship has sunk when it has as many hits as cells.

{{code: Ship.hit}}

{{code: Ship.isSunk}}

The board answers sunk if the ship has now sunk, and hit if not. Here is receive whole.

{{code: Board.receive}}

{{figure: sinking}}

{{fig:sinking}} shows Tug after each of A's shots. After (0, 0), Tug's hits hold one of its two cells, so hit. After (0, 1), they hold two of two, so sunk.

A ship not yet sunk is afloat. So B now has 1 ship afloat, Skiff.

The order of hits doesn't matter. In another game, A fires at (0, 1) first and hears hit. After B's turn, A fires at (0, 0) and hears sunk.

{{figure: map@sunk}}

The cost: each ship keeps a set of hits, never bigger than the ship.

Skiff is B's last ship. The shot that sinks it will say sunk and pass the turn, as if the game went on.

## Step 8: Turn the last sinking into a win {#win}

The game goes on. B misses at (3, 0), A misses at (1, 1), and B hits A's Sub at (1, 3). Then A fires at (2, 2) and sinks Skiff, B's last ship. Our fire says sunk and hands the turn to B, who fires at (2, 3) into a game that is over.

> Think first: A's shot sinks B's last ship. What does it answer, and whose turn is it after?

One idea is to answer sunk, and let the caller ask winner(), the method that names the winner, whether it's over. It breaks the brief: we were told that win is the answer to the shot that sinks the last ship.

| Option | Verdict |
|---|---|
| Keep a count of ships afloat in the game, and lower it on each sunk | Works at a cost: a second record of what the ships already say, and every new way to sink a ship must remember to lower it |
| Ask the target's board after each shot it answers | Our pick |

So after the board answers, the game asks it how many ships are afloat. The board counts the ships not sunk.

{{code: Board.remaining}}

None left means the shooter has won, so the game stores the winner in a field, victor. Nobody is on turn, and the answer is win instead of sunk.

Firing now checks a third thing first: nobody has won. Here is fire whole. Battleship.fire turns its null into the empty string.

{{code: Game.fire}}

So the game has three phases: placing, playing and won. Only start and a winning shot move it on, and never back.

{{figure: phases}}

That is a **state machine**: a fixed set of states, and the only moves between them. {{fig:phases}} shows all three. Each call checks the phase it needs: place works only while placing, and fire only while playing.

A fires at (2, 2): win. The turn is now empty, and the winner is A. B has 0 ships afloat, and A still has 2. B fires at (2, 3): refused, and nothing changes.

{{figure: map@win}}

The cost: each accepted shot counts the target's ships again. A fleet never has more ships than its grid has squares.

The game can be won. But no player can see anything yet.

## Step 9: Draw a board for whoever is looking {#views}

This is the problem from the start. A's first shot hits B's Tug at (0, 0), and A asks to see B's grid. B's board knows Tug also covers (0, 1), and nothing yet stops A seeing it.

> Think first: A has hit B's Tug once. What may A see of B's grid, and which class decides?

One answer shows the enemy a ship's cells once any is hit. It breaks: after A's hit at (0, 0), A would see Tug's (0, 1), and know where to fire next.

The board draws every square from its map and its shots. It can draw for its owner, or for the enemy.

{{figure: symbols}}

{{fig:symbols}} lists each kind of square. To the owner, a square is a dot for water, o for water fired at, S for a ship, and x for a ship hit.

To the enemy, a square not fired at is a dot, whatever is there. Then it's o for a miss, x for a hit on a ship still afloat, and # for every cell of a sunk ship.

| Option | Verdict |
|---|---|
| Draw the owner's view, then turn every S into a dot | Breaks: B's sunk Tug shows as xx, not ##, so A can't tell it has sunk |
| Keep a grid of characters for each viewer, changed on every shot | Works at a cost: a sinking must rewrite every cell of the ship, and two grids must agree with the map |
| One method that draws from the map and the shots, with a flag for whether the viewer owns the board | Our pick |

So one method draws both. The two views come from the same facts, so they can't drift apart.

{{code: Board.render}}

{{code: Board.symbol}}

The game finds the owner's board, and says whether the viewer is that owner. An unknown name gets nothing, and the front turns that into an empty list.

{{code: Game.view}}

So after A's first hit, A sees B's row 0 as x... and every other square as a dot. That answers our first question. This is **fog of war**: each player sees the other's grid only where their own shots have been.

{{figure: two-views}}

{{fig:two-views}} is B's grid just after Tug sinks. B sees xx.. on row 0, and Skiff as S on row 2. A sees ##.. on row 0, and a dot everywhere else, Skiff's square too.

Views work at any time, and a refused shot never changes one.

{{figure: map@views}}

The cost: each view draws every square again, a few thousand at most.

Every part works on its own. Nobody has played a whole game through them.

## Step 10: Play the game by hand {#trace}

An interviewer will say "show me it works". Do it before they ask. A trace is a test you run with a pen, and it finds mistakes while a fix is small.

> Think first: A fires out of turn at (1, 1), and later fires at (1, 1) on turn. What does each shot answer, and why?

Run every call of the game in order, and say each one aloud.

{{figure: trace}}

Read each row of {{fig:trace}} left to right: the call, what it returns, the turn after, and how many ships each side has afloat.

Slow down at three places, where code usually goes wrong.

1. The refused shots. A's out of turn at (1, 1), and A's repeat at (0, 0), each return the empty string and leave the turn alone. A's later shot at (1, 1) is a plain miss, because the refused one recorded nothing.
2. The sinking at (0, 1). It says sunk, B's ships afloat drop to 1, and the turn passes to B.
3. The win at (2, 2). It says win, not sunk. Nobody is on turn, and B's shot at (2, 3) is refused.

End on both views. A sees B's grid as ##.., .o.., ..#. and a row of dots. B sees A's grid as x..., ...x, a row of dots, and o... on the last row.

B hit Sub only at (1, 3), and Sub is still afloat. So B sees one x there, not a #, though the game is over.

The cost: a few minutes of the round, and it often saves more.

The game is right for straight ships. But the brief said other shapes will come.

## Step 11: Let a ship be any set of cells {#shapes}

Some ships are L-shaped or T-shaped. In a new game with the same fleets, before the start, B wants Hook, an L that covers (2, 0), (3, 0) and (3, 1).

> Think first: B's Hook is an L of three cells. What has to change to place it, and what doesn't?

A ship was always a list of cells, and a straight ship is one way to make it. Ship.ofPairs is a second way, from row and column pairs. It gives nothing if a pair doesn't hold exactly two numbers.

{{code: Ship.ofPairs}}

The front gets one method, placeShape. It hands the ship to the same placement as before.

{{code: Battleship.placeShape}}

The checks on the board already work for any list: an empty one, a cell twice, a cell off the grid or taken, and a name used. The cells need not touch each other.

Two ideas come up here.

- A subclass for each shape, a class that extends Ship, such as LShip and TShip. It works at a cost: they'd all hit and sink the same way. The shape only decides which cells the ship covers.
- Refuse a shape whose cells don't touch. It breaks: we were told the cells need not touch.

B's first tries all say false: Hook with no cells, with a pair holding one number, and with (2, 0) twice. So do a shape called Tug, one on Skiff at (2, 2), and one with (3, 4), off the grid.

Hook at (2, 0), (3, 0) and (3, 1) says true, and B has 3 ships.

{{figure: hook}}

{{fig:hook}} follows A's shots at Hook once play starts, with B firing in between.

1. A fires at (3, 1): hit.
2. B hits A's Sub at (3, 3).
3. A fires at (2, 0): hit.
4. B misses at (3, 2).
5. A fires at (3, 0): sunk.

A then sees B's row 2 as #... and row 3 as ##..

Shots, sinking and views never asked whether a ship was straight, so none of them changes. That is the **open-closed principle**: open to new kinds of a thing, closed to edits of the code that already works.

{{figure: twist-shapes}}

{{fig:twist-shapes}} is what to say when asked what the shapes changed. Board, Game, Ship.hit and Ship.isSunk stay as they were.

{{figure: map@shapes}}

The cost: one new way to make a ship, and one method on the front. Nothing else.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the top. Tests talk to Battleship, which builds ships and passes calls on. Game owns a board for each player, and decides who may place, who is on turn and who has won.

Each Board keeps one player's ships, the map of their cells and the shots fired at it. It answers a shot and draws itself for its owner or the enemy. A Ship is its cells and the cells hit.

Here's A's shot that sinks B's Tug, through all of it.

{{figure: shot-flow}}

Each class has one reason to change. A new rule about whose turn it is opens Game. A new rule about where ships may go opens Board.place. A new kind of ship is a new way to build a list of cells.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the grid, the players, what's refused |
| 12 | Steps 1 to 4: a ship as cells, the board's checks, a board each, the start |
| 14 | Steps 5 to 8: answering a shot, the turn, sinking, the win |
| 6 | Step 9: the two views |
| 4 | Step 10: the game by hand |
| 4 | Step 11, or another change from Go deeper |

Say early why a ship is its cells: every later step leans on it. Write Board.place, Game.fire and the symbol for a square in full, where people slip. The rest can be a name and a line of talk.

If time runs short, speak the shapes instead of writing them. But keep the trace, which is worth more than another class.

Then expect a push or two. The usual ones are a computer player, a salvo, a hit that earns another shot, ships that may not touch, and two shots at once. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one ship and let each move of A's and B's game break the design.

1. Sub crossing Tug: a ship is the cells it covers.
2. Sub off the edge: the board checks every cell before it writes one.
3. B's Tug in A's squares: a board for each player, held by a game.
4. A start before B had ships, and Raft after it: a flag that closes the fleets.
5. A's first shot: the target's board answers, and keeps its shots.
6. A's shot out of turn: the turn passes only after a shot counts.
7. Tug's second hit: the ship keeps its hits and says it has sunk.
8. Skiff's sinking: the last one answers win, and play ends.
9. A's look at B's grid: one method draws for the owner or the enemy.
10. The whole game: traced by hand.
11. Hook: one more way to make a list of cells.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change and the ones that don't, before any detail.

### A computer plays one side {#computer-player}

"A computer should play one side. How do you add it without touching the game loop?"

{{figure: twist-computer-opponent}}

Add a Player interface with one method, pick the next shot. An interface names the methods a class must have, not how they work. A human and a computer both stand behind it.

A small loop asks whoever is on turn for a shot, and calls fire with it. Game, Board, Ship and every rule stay as they are.

The computer gets its view of the enemy grid, never the board, so it can't cheat. For tests, its pick is a rule, such as the first dot row by row, never chance.

### A shot for every ship afloat {#salvo}

"Each turn, a player fires one shot for every ship they still have afloat. What changes?"

{{figure: twist-salvo}}

Only Game. The turn keeps a count of shots left, set from the shooter's ships afloat when the turn begins. Each accepted shot lowers it, and the turn passes at 0. A win still ends it at once.

The board, Ship and the views stay the same, and a refused shot spends nothing. Ask whether a ship lost in a salvo lowers the count now, or from the next turn.

### A hit earns another shot {#hit-again}

"A hit earns the same player another shot. Where does that go?"

{{figure: twist-hit-again}}

One line in Game.fire, the one that passes the turn. Pass it on a miss, and keep it on a hit or a sunk. The answer is known before the turn moves, so nothing else changes. A win still clears the turn.

### Ships may not touch {#no-touching}

"Ships may no longer touch, not even at a corner. How do you add that?"

{{figure: twist-no-touching}}

One more check in Board.place, before any write. No cell of the new ship may have a neighbour in the map, corners included. It sits with the other checks, so a refused ship still leaves nothing behind. Nothing else changes.

### Two shots at once {#two-callers}

The tests make one call at a time. Say two fire calls from A land at once, from a doubled click.

{{figure: race}}

{{fig:race}} shows what goes wrong. Both calls see A on turn before either passes it, so A fires twice in one turn.

Each call runs on its own thread: one line of work the computer runs alongside others. So let one call in at a time, with a lock: something only one thread can hold while the others wait.

Put one lock on Game, taken in every public method, views and counts too. Without it, a view can read the shots while one is being added.

```java
synchronized String fire(String player, int row, int col) {
    if (!started || victor != null || !player.equals(onTurn)) {
        return null;
    }
    // the rest of fire, as in step 8
}

synchronized List<String> view(String viewer, String owner) {
    // as in step 9
}
```

```python
def fire(self, player, row, col):
    with self.lock:  # threading.Lock(), made in __init__
        if not self.started or self.victor is not None or player != self.on_turn:
            return None
        ...  # the rest of fire, as in step 8

def view(self, viewer, owner):
    with self.lock:
        ...  # as in step 9
```

In Java, the keyword synchronized on a method takes the object's lock for the whole call. In Python, `with self.lock` does the same for the lines under it.

{{figure: race-locked}}

{{fig:race-locked}} is the same moment with the lock. The first call takes it, fires and passes the turn to B. The second waits, then finds B on turn and is refused.

Board and Ship need no lock, since only Game reaches them. The reference leaves the lock out, because its tests never call from two threads.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each class, named after it. The reviewer opens the file tree before any code.

- The class the tests call: `solution.py`, or `Battleship.java`.
- The turn, the start and the win: `game.py`, or `Game.java`.
- One player's grid, its checks and its views: `board.py`, or `Board.java`.
- A ship and a cell: `models.py`, or `Ship.java` and `Cell.java`.

{{timeplan}}

Get placement right first, then shots and the win, then the views. Shapes come last, and should take minutes: if they change the board, the split was wrong.

Write a small demo that plays A's and B's game and prints each answer and both views. The reviewer runs that first.

Then expect "why a board each?" (step 3), "why is a ship its cells?" (steps 1 and 11) and "where is a refused shot stopped?" (steps 5 and 6).

### In an implementation round {#stage-by-stage}

The work comes in four parts, each adding to the last without rewriting it. Read the code in the steps as the finished version, and leave out what a later part adds.

Placement is steps 1 to 4. Its tests that catch people are a reused name, a length of 0, a ship off the edge, both players in the same squares, and start twice.

Shots is steps 5 to 8: a repeat, a shot out of turn, a refused shot that must keep the turn, and the last sinking, which answers win.

Views is steps 9 and 10: a sunk ship, which the enemy sees as # on every cell, and an unknown name.

Shapes is step 11: an empty list, a pair of three numbers, and a cell named twice.
