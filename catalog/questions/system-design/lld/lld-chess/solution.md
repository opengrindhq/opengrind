## The question {#question}

Design a game of chess for two people. Each player moves one piece at a time, and the game refuses any move the rules forbid. It also says when the game is over, and lets a player take a move back.

You don't need to know chess. We'll give each rule just before we need it.

Wen plays White and Bo plays Black. They open a saved game with seven pieces left.

{{figure: saved-game}}

A square has a letter for its column and a number for its row. A piece takes an enemy piece by landing on its square, and the enemy piece is gone.

Each side has one king, and the game is about keeping it safe. If one of Bo's pieces could take Wen's king on his next move, her king is **in check**. She must deal with that now: move the king, take the attacker, or put a piece in between.

Wen's bishop stands on e2, between her king and Bo's rook. She'd like to move it, and the game says no. It is shielding her king: if it leaves, the rook attacks the king.

Here's one problem to keep in mind. Much later, Wen's king has walked up to a5, and her pawn stands on b5. Bo's pawn has just jumped two squares, from c7 to c5, and {{fig:one-row}} shows the row.

{{figure: one-row}}

One odd rule of chess lets Wen take that pawn as if it had moved only one square. Her pawn would go to c6, and Bo's would come off c5.

Two pawns stand between her king and the rook, so neither of them alone is shielding the king. May she take?

No. Both pawns leave the row in one move, and then the rook sees the king. Which part of our code should notice? Step 10 answers it.

## What we're building {#scope}

Ask which rules are wanted before you draw a class.

| You ask | They say |
|---|---|
| Which of the rules do you want? | How each piece moves, check, the ways a game ends, two special moves that come later, and an agreed draw. A draw is a game nobody wins. |
| How are squares and pieces named? | a1 to h8, with White at rows 1 and 2. A piece is its colour and kind: wK is the white king, bP a black pawn. |
| What happens to a move that isn't allowed? | It gets false and nothing changes. The same player is still to move. Nothing throws. |
| May a player leave their own king attacked? | Never. That covers stepping into an attack, uncovering one, and ignoring one. |
| When does the game end? | When the player to move has no allowed move. If their king is attacked, they've lost. If not, nobody wins. |
| What does a pawn become on the last row? | Always a queen, for now. Players may ask to choose later. |
| Can players take a move back? | Yes, as far as the start of the game or the last setup. Not past an agreed draw. |
| Can a game start from another position? | Yes, from a list of pieces and who is to move. |

That last call, setup, has its own checks. It refuses a piece written wrong, two pieces on one square, or a side without exactly one king. It refuses a pawn on the first or last row, and a side to move that isn't white or black. And it refuses a position where the side that isn't to move is already in check.

So we build four things.

- Each piece moves by its own rule, and everything else is refused.
- No move leaves the player's own king attacked.
- The game knows how it stands after every move.
- Players can castle, take in passing, and take moves back. Steps 8 to 10 explain each.

Two promises sit above the rest. A refused move changes nothing. And a new kind of piece doesn't touch the rules about kings.

We leave out clocks, written notation, player accounts and a computer opponent. Setup doesn't check that a position could arise in a real game, so nine white queens are fine. Three more kinds of draw are left out: the same position three times, fifty moves each with no capture or pawn move, and too few pieces left to win. Go deeper takes up the first two.

## Step 1: Start with a board that holds pieces {#one-board}

Wen opens the saved game and asks what stands on e2. No code can tell her yet, because nothing remembers where the seven pieces are.

> Think first: Who should know that the bishop is on e2: the bishop, the board, or both?

The question is full of nouns: game, board, square, piece, colour, player, move. Give a class to a noun that has something to remember or do.

A player here is only a colour, w or b. A square does nothing, so it's a number, from 0 for a1 to 63 for h8. Names such as e2 are turned into numbers once, as they come in.

That leaves two classes for now. Piece is a colour and a kind, such as wB for a white bishop. Board has 64 cells, one for each square, each empty or holding a piece.

One thing to settle now: who knows where the bishop is? Suppose both do. Every move must then change two places, and {{fig:two-truths}} shows a move that forgot one of them.

{{figure: two-truths}}

| Option | Verdict |
|---|---|
| Each piece keeps its square, and the game keeps a list | Works at a cost: "what is on f1?" searches the list, and a moving rook asks that at every square |
| Both the board and the piece keep it | Works at a cost: one forgotten line, and the bishop is on two squares |
| Only the board knows | Our pick |

So a piece doesn't know where it stands. Anyone who asks it a question tells it the square.

The cost is small: to find a king, we look through 64 cells. But this board would let Wen put her bishop anywhere. Nothing knows how a bishop moves.

## Step 2: Share the ways of moving {#shared-walks}

We wrote a class for each kind of piece, and Bo's rook walks off the edge of the board. We fix the loop in Rook. The same loop is in Bishop and in Queen, with the same mistake, so we have to find it twice more.

> Think first: What is really different between how a rook moves and how a bishop moves?

A rook walks in a straight line, one square after another. It stops at the edge, or at the first piece it meets, which it may take if that piece is the other side's.

{{figure: walks}}

Bo's rook on e8 walks down its column: e7, e6, e5, e4, e3, e2. Wen's bishop is on e2, so it stops there. It may take the bishop, and it can't see the king behind it.

A bishop does the same walk on the slant. Only the directions differ. A queen walks all eight of them.

So that's one class, Slider, which is given its directions. A king steps one square any way, and a knight jumps two squares one way and one across. Neither walks. Each has a fixed set of jumps, so they share a second class, Leaper.

{{figure: kinds}}

Both answer the same question: from this square, which squares can you reach? So they share a parent, Movement. It's an abstract class: a shared shape that other classes fill in.

The method is called `attacks`. For now, read it as "the squares it reaches". Step 3 earns the name. In the code a row is a *rank* and a column is a *file*, as chess players call them.

{{code: Slider.attacks}}

{{code: Leaper.attacks}}

A piece may not land on its own side. Movement drops those squares once, for both classes, in a second method called `moves`.

Each Piece holds the Movement of its kind, looked up in one small table. R is a Slider with four straight directions, and N is a Leaper with eight jumps. This shape is the **Strategy pattern**: one way of doing a job in a class of its own, held by another class, so it can be swapped.

The cost: to see how a rook moves, you read a line of data and a class with another name. And pawns don't fit. They move one way and take another.

## Step 3: Give pawns two lists {#pawns}

Much later in the same game, Wen's king is on a5 and she steps it to b6. The square was empty, and no piece of Bo's listed it as a move. But his pawn on c7 takes slantwise, and it would have taken her king there.

> Think first: Bo's pawn is on c7 and b6 is empty. Is b6 a square that pawn can move to, or a square it attacks?

Every other piece takes where it moves. A pawn goes straight ahead, onto an empty square. From its starting row it may go two, if both are empty. But it takes one square slantwise forward.

So the one question was really two. Which squares do you attack? And which may you move to now?

{{figure: pawn}}

The pawn on c7 attacks b6 and d6, always, even when they're empty. Today it can go to neither, since there's nothing there to take. It may move to c6 or c5, and it attacks neither of those. Wen's king must stay off b6 and d6.

That's why Movement has two methods, `attacks` and `moves`. For a Slider or a Leaper, the moves are the attacks less the squares of its own side. PawnMoves is the third way of moving, and the only one that writes its own `moves`.

{{code: PawnMoves.attacks}}

{{code: PawnMoves.moves}}

A White pawn goes up the board and a Black one goes down, so its colour sets the direction.

We now have two methods where one looked enough, and five kinds out of six don't need the difference.

Each piece can now say which squares it attacks. Nobody has asked whether the king's square is one of them.

## Step 4: Ask if a square is attacked {#attacked}

Wen's king is in check when a piece of Bo's could take it next. The game must say so after every move, and it can't. Each piece knows its own squares, and no one gathers the answers.

> Think first: How can the board tell whether Wen's king is attacked, using only what the pieces already say?

Let the board answer one question: is this square attacked by that side? It goes through that side's pieces, and asks each one for the squares it attacks. If any of them names the square, the answer is yes.

{{figure: reach}}

{{fig:reach}} asks it of e1 in the saved game. The rook attacks down to e2 and stops. The pawn attacks b6 and d6, and the king the squares round it. Nobody names e1, so Wen isn't in check.

{{code: Board.attacked}}

Check is then nothing new. It's this question, asked of the king's own square, and a short method `kingOf` finds that square by looking through the cells.

You could look the other way, outward from the king. It's faster, but every way of moving is then written a second time, backwards.

The board asks for attacks, not for allowed moves. A rook that is shielding Bo's king still gives check, because it would take Wen's king first. And if an attack depended on allowed moves, we'd go round for ever, as {{fig:round}} shows.

{{figure: round}}

The cost: every time we ask, all the pieces of one side list their squares again.

And the answer is only about the board as it is now. Wen wants to move the very bishop that is stopping the rook.

## Step 5: Try the move on a copy, and look {#try-it}

Wen moves her bishop from e2 to d3. We checked first that her king wasn't attacked, and it wasn't. Now Bo's rook looks straight down the column at it. We asked the right question at the wrong moment: before the move.

> Think first: The bishop stands between Wen's king and the rook, and nothing attacks her king now. How does our code find out that the bishop may not leave?

What matters is the board after the move. So play the move on a copy, and ask there: is my own king attacked? If it is, drop the move.

{{figure: try}}

| Option | Verdict |
|---|---|
| Ask whether the king is attacked before the move | Breaks: nothing attacks it now, so the bishop may leave, and the rook has the king |
| One rule for shielding pieces, one for answering check, one for the king's steps | Works at a cost: three rules to get right, and the two-pawn capture from the start slips between them |
| Play each move on a copy, and ask once | Our pick |

That one question covers a piece that shields its king, a king that steps into an attack, and a check that's ignored. We write no rule for any of them.

A board and whose turn it is make a Position, one moment of the game. Its method `after` takes a Move, two squares, and returns the next Position. It copies the board, moves the piece and hands the turn over. A pawn that reaches the last row becomes a queen there.

We treat a Position as **immutable**: never changed once it's made. So trying a move costs a copy, and nothing needs putting back.

{{code: Position.exposesKing}}

The *mover* is the player whose turn it is. The allowed moves are everything the mover's pieces offer, less the moves that fail this test. In the list below, `castles` and `enPassant` add the two special moves. Read past them for now.

{{code: Position.legalMoves}}

In the saved game Wen's pieces offer 24 moves, and each is tried. All nine of the bishop's open the column, so they go. 15 are left.

Castling isn't counted yet: step 8 adds one move to both, 25 offered and 16 left.

{{figure: sift}}

You could play the move on the real board, look, and put it back. That saves the copy, but one slip in putting back spoils the real game.

The cost is the copying: 64 cells for every move offered, and all the enemy's pieces asked again. Two people playing won't feel it. *What the copies cost*, in Go deeper, says who would.

We can now list every allowed move. One day that list is empty, and the game must say what that means.

## Step 6: Read the end from an empty list {#no-moves}

At the end of the game Bo has only a king, on h8. Wen's queen goes to g6, one square short of where she meant. Our code looks for a king that's attacked and can't step away. Bo can't step away, but nobody attacks him, so the game waits for a move he doesn't have.

> Think first: Wen's queen goes to g6 or to g7. Bo has no allowed move either way. What tells the two endings apart?

Start from what Bo can do. Is his list of allowed moves empty? If not, the game goes on. It stands at *check* if his king is attacked, and at *playing* if it isn't.

If it is, one more question decides: is his king attacked now? If so it's **checkmate**, or mate for short, and Wen has won. If not it's **stalemate**, and nobody has. Players count that as a draw, but our code gives it its own word.

{{figure: mate-or-not}}

Work through {{fig:mate-or-not}}. With the queen on g6, Bo's king could reach g7, g8 and h7, and all three are refused. The list is empty and h8 isn't attacked: stalemate.

With the queen on g7, the same three are refused. That includes taking the queen: Wen's king on f7 stands next to g7, so Bo's king would be attacked there. The list is empty and h8 is attacked: White wins.

{{code: Position.status}}

`inCheck` is step 4's question, asked of the mover's own king.

It's tempting to say that mate is a king that is attacked and can't step away. But put Wen's king in a corner on h1, behind her own pawns, with a rook checking it from e1. Her bishop on b5 can still go to f1 and block. Mate means that no piece has an answer, and the empty list says that.

The cost: after every move we list the next player's moves, even when the end is nowhere near.

A Position can now say how it stands. But nobody holds the current one, and no one refuses Bo when he moves twice.

## Step 7: Put one game in charge of the turns {#game}

Bo moves twice in a row. Then Wen moves after they've agreed a draw. Nothing stops them: a Position knows one moment, and can't know that two people have shaken hands.

> Think first: Wen asks for a move. What must the game check before it changes anything, and how much of that is already done?

Add the class that lives through time: Game. It holds the current Position, and the result, a word such as playing or draw. A move comes to it as two names, b2 and b4.

1. If the game is over, the answer is false.
2. It looks for the move in the position's list of allowed moves.
3. If it isn't there, the answer is false. Nothing was touched, so nothing has changed.
4. If it's there, the game takes the position after it, and asks that one how it stands.

{{figure: refusals}}

One search gives every refusal in {{fig:refusals}}. The list holds only the mover's moves, so a wrong turn isn't on it. Neither is an empty square, a shielding bishop, or a name that is no square. Checking each by hand would be a second copy of the rules, and the two could disagree.

After b2 to b4 it's Black's turn, and they agree a draw. That's the one ending the board can't show, so it lives in the result. The call returns true, and `turn` gives an empty word, since nobody is to move. After that, c7 to c5 is false, and so is a second draw.

{{code: Game.turn}}

{{code: Game.agreeDraw}}

{{figure: life}}

Setup lives here too. It reads the list of pieces and refuses it whole, with the game in play left alone, or starts afresh.

Callers use one thin class, Chess, which only passes each call on to the game.

The cost: the result is kept beside the position, so every call that changes one must set the other.

Everything so far can be read off the board. The next rule can't.

## Step 8: Remember which pieces never moved {#castling}

Wen steps her king to f1, then back to e1 on her next turn. The board looks just as it did. She asks to castle, and our code says yes, because it looked at the board. The rules say no: her king has moved.

To **castle**, the king moves two squares towards a rook, and the rook jumps to the square the king crossed. It has four conditions.

1. Neither of the two has ever moved.
2. The squares between them are empty.
3. The king isn't in check now.
4. The king doesn't cross an attacked square, or land on one.

> Think first: Which of the four conditions can the board answer, and which does somebody have to remember?

{{figure: castle}}

The last three are about now, and the board already answers them. Only the first is about the past.

So remember only that: a set of the king and rook squares that nobody has moved from, kept in the Position. When a game starts, a king or rook on its home square counts as never moved. Every move takes two squares out of the set: the one the piece leaves and the one it lands on.

So a king that left has lost the right for good. So has a rook that was taken at home.

{{figure: same-board}}

In the saved game the set holds e1 and h1. f1 and g1 are empty. The bishop stops the rook, so e1 isn't attacked, and nothing attacks f1 or g1. So the list gets e1 to g1.

{{code: Position.castles}}

The position adds castling to its list, and the test from step 5 runs on it like on any other move. On the other side, towards a1, the rook crosses a third square. It must be empty, but it may be attacked, since the king never goes there.

Wen plays it: king on g1, rook on f1. It counts as the king's move, so e1 and g1 come out of the set. The rook's old square, h1, stays in. That does no harm: without e1, White can't castle.

The bishop shields nobody now, so it may move on her next turn.

You could search a list of all past moves for the king instead. But a game from setup has no earlier moves, and each copy would have to carry the list.

The cost is one more field that every move must carry forward. But Wen castled by accident, and wants her move back. Two pieces moved, and a right was lost.

## Step 9: Keep the old positions {#undo}

Wen takes back her castling. We move the king back to e1, and forget the rook. We fix that, and forget that she may castle again. Each special move needs its own way back, and the board doesn't show that last mistake.

> Think first: What's the least work that surely restores everything?

We already have the answer. A move never changes a Position, so the one before Wen castled still exists, whole and right. We were only throwing it away.

| Option | Verdict |
|---|---|
| Reverse each move by hand | Works at a cost: less to keep, but castling, a capture and a new queen each need their own way back |
| Replay the game without the last move | Works at a cost: always right, but every undo plays the whole game again |
| Keep each position before it's replaced | Our pick |

So let the game keep it. Before each move, it puts the current position on a **stack**: a pile where the last one in is the first one out.

{{figure: stack}}

This is the whole of the game's `move`. The search is step 7's, and one line keeps the old position.

{{code: Game.move}}

To undo, take the top one and make it current. The board, the turn and the right to castle come back together, because they were never taken apart. Then ask it how it stands.

{{code: Game.undo}}

In {{fig:stack}}, Wen castles and takes it back. Her king is on e1 again, her rook is on h1, and both squares are in the set. The bishop is stuck again, and castling is offered again. A second undo says false, since nothing is left on the stack.

This is close to the **Memento pattern**: keep whole snapshots of a thing, and go back to one. In its textbook form, an object that changes makes a snapshot of itself and later restores itself from it. Our Position never changes, so it is its own snapshot.

An agreed draw isn't a move, so it can't be taken back. A setup empties the stack.

The cost: one position kept for each move played, so a long game is a few hundred small boards. It's all in memory, so a game that must survive a restart has to save the stack as well as the board.

One special move is left, the one from the start of this page.

## Step 10: Take a pawn in passing {#in-passing}

Bo's pawn has just jumped from c7 to c5, beside Wen's on b5. The rules let her take it as if it had stopped on c6, on this turn only. Our list offers her pawn only b6: c6 is empty, and nothing remembers the jump.

> Think first: What must the position remember so Wen can take in passing, and what new code stops her when it uncovers her king?

This capture is called **en passant**, French for "in passing". Like castling, it needs one fact from the past: the square a pawn has just jumped over.

So Position gets its last field, `passed`. A move that jumps two squares sets it, and any other move leaves it empty. It lasts exactly one turn.

{{figure: jump}}

If one of the mover's pawns attacks that square, the capture goes on the list.

{{code: Position.enPassant}}

Then `after` must play it. This is the only move that takes a piece from a square nobody lands on, so the jumped pawn is lifted off by hand. Here's the whole method.

{{code: Position.after}}

Now follow Wen's capture through it.

1. Bo plays c7 to c5, so `passed` is c6.
2. Wen's pawn on b5 attacks a6 and c6, so b5 takes c6 is listed.
3. The test from step 5 plays it on a copy. Her pawn is on c6, and b5 and c5 are both empty.
4. From h5, the rook runs along the row to a5. Her king is attacked, so the move is dropped.

{{figure: last-try}}

That answers the problem we started with. The line we wrote in step 5 notices, with no change. A careful rule for shielding pieces would have looked at one pawn, seen the other still standing there, and said yes.

One thing has to be right: the copy must play the real move. Try it as an ordinary move from b5 to c6, and Bo's pawn stays on c5, still blocking the rook. The test then passes a move it should refuse.

Wen may still play b5 to b6, or move her king to a4, a6 or b6. Were the rook on h4 instead, the capture would be allowed. Undo needs no change either: `passed` is a part of the position, so it comes back with the rest.

The cost is a third kind of move that `after` must know.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the top. Callers talk to Chess. Game lives through time: it holds the current position, the old ones and the result.

Position is one moment. It lists the allowed moves, plays one to make the next position, and says how it stands. Board answers questions about squares, and never about whose turn it is. A Piece knows its way of moving, and nothing about kings.

Here's one move through all of it.

{{figure: pawn-move}}

The counts are one higher than in step 5, because castling is now on the list.

A new way of moving is a new Movement. A rule that depends on the past is a new field in Position.

## In the interview {#interview}

Nobody expects all of chess in 45 minutes. Write only the methods that carry a rule, and talk through the rest.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which rules, what a refused move does, what's left out |
| 9 | Steps 1 to 3: the board, the ways of moving, pawns |
| 10 | Steps 4 and 5: an attacked square, and the move tried on a copy |
| 5 | Step 6: mate and stalemate |
| 4 | Step 7: the game and its turns |
| 7 | Steps 8 and 9: castling and undo |
| 5 | Step 10, or a change they ask for |

Get to step 5 by the middle. It's the idea the rest stands on, and writing six piece classes first can use up the time for it. Write `exposesKing` and the list of allowed moves in full.

If time runs short, speak castling and the capture in passing: one remembered fact each, and the same test. Say the trap with the two pawns aloud.

Then expect a push or two. Go deeper answers the usual ones.

What each level should show:

{{levels}}

## Recap {#recap}

The whole story is one question: after this move, is my king attacked?

1. A bishop nobody could find: only the board knows where pieces stand.
2. The same loop three times: ways of moving, given their data.
3. A king taken from an empty square: what a pawn attacks isn't where it moves.
4. A king in check that nobody reported: one question about a square.
5. A bishop that uncovered its king: play the move on a copy, then ask.
6. A game that waited for ever: an empty list, and one question more.
7. Two moves in a row: a game that searches the list.
8. A king that went away and came back: a set of squares never moved from.
9. A castling taken back by halves: keep the old position whole.
10. Two pawns gone from one row: one remembered square, and the same test.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first five are changes an interviewer may ask for. Name the classes that change, and the ones that don't, before any detail.

### A piece that moves like a knight or a rook {#new-piece}

"A variant adds a piece that moves like a knight or like a rook, as it chooses. What changes?"

{{figure: twist-new-piece}}

Write one new Movement that holds two others, and returns the squares of both. Give it a rook's Slider and a knight's Leaper, and add a line to the table of kinds. From d4 on an open board, it has 22 moves: a rook's 14 and a knight's 8.

One more place changes, and it's easy to miss. `Board.read` accepts only the six letters it knows, so setup refuses the new piece until you add its letter. Add the letter and forget the table, and Java quietly moves it like a pawn.

Check, mate, the turns and undo stay as they are: they only ask pieces for their squares. That holds for any piece whose moves depend only on the board. One that must remember something, as a king does to castle, needs a field in Position.

### The same position three times {#three-times}

"The same position three times should be a draw. How would you add that?"

Game already keeps every old position, so count how many are the same as the current one. You must write what "the same" means, because our Board doesn't compare itself with another. It's the same pieces on the same squares, the same player to move, and the same special moves open to them.

{{figure: twist-repetition}}

Comparing our two fields as they stand is the trap. `passed` is set after every jump, even when no pawn can take. In {{fig:twist-repetition}} the two positions count as one by the rules, and the fields say they differ.

The set of unmoved squares has the same fault. Say Wen's king steps to f1 and back, so the set holds only h1. Later her rook steps to g1 and back, and the set is empty. The board is the same and she can't castle either time, yet the sets differ.

So compare which special moves could still be played. Compare the pieces by their codes, such as wB, and not as objects.

Undo takes a position off the stack, so the count goes down by itself. But give this ending its own word in the result. `undo` refuses when the result is an agreed draw, and this draw came from a move.

Another rule draws the game after fifty moves each with no capture and no pawn move. That's a counter in Position.

### Choosing what a pawn becomes {#pawn-choice}

"Players now choose what a pawn becomes on the last row. What changes?"

{{figure: twist-promotion-choice}}

Move carries one more thing, the kind the pawn becomes. Position lists four moves where it listed one, and `after` uses the kind in place of the queen. The call changes too: Chess and Game take the kind with the move, and a missing one can still mean a queen.

`movesFrom` now finds the same square four times, so it must drop the repeats.

The ways of moving don't change, and neither does the test from step 5. The choice matters, though. On f8, a knight checks a king on h7, and a queen doesn't.

### A clock for each player {#time-limit}

"Each player now has a clock, and running out of time loses. Where does that go?"

{{figure: twist-clocks}}

In a class beside the position, held by Game. It keeps the time left for each side. `move` takes the time now as an argument, so a test can say what time it is. Game charges the mover, and has one more way to end. A refused move charges nothing: the player's clock just keeps running until a move is accepted.

A player who runs out may never move again. So something outside must also tell the game that time has passed, and the game decides whether anyone has lost. One simplification: in real chess it's a draw if the other side could never mate, say with only a king left.

Then ask about undo: does the time come back? If it does, put the two times on the stack with the position. If it doesn't, undo leaves the clock alone.

### A screen and a move log that follow {#followers}

"A screen and a move log should follow the game as it happens. How?"

{{figure: twist-watchers}}

Add an interface, a type that only names its methods, with one method. Its call carries two things: what happened, and the new position. What happened is a move with its two squares, an undo, a setup or a draw. The log needs that part, because a Position doesn't hold the move that led to it, or a handshake.

Game keeps a list of followers and tells each one after every change. It tells them last, when its position and result are both set, or a follower would read a half-changed game.

Nothing below Game knows that anyone is watching. But our Position is only unchanged by agreement: `Board.put` is open to anyone who holds the board. So hand followers a read-only view, a small object that says what stands on a square and has no `put`.

A slow or broken follower must not stop the game. Catch what it throws, and give slow ones a queue, a waiting line they read in their own time. The screen may then show a move a moment late.

### Two moves at the same moment {#two-callers}

Wen has the game open on her phone and her tablet. Each sends a move at the same instant, b2 to b4 and b2 to b3.

{{figure: race}}

Both calls read the same position, and both moves are on its list. Both put that position on the stack, and both work out the next one from it. Both get true, and the second write wins.

The pawn is on b3, and the phone was told b4. The stack holds one position twice. The first undo is right, and the second says true and changes nothing.

Finding the move and writing the new position must be one step that nobody can enter halfway. So give each game a **lock**, something only one caller can hold while the others wait. Every public method takes it, the ones that only read too, since position and result are written one after the other.

```java
synchronized boolean move(String origin, String target) {
    // the same body as in step 9
}
```

```python
def move(self, origin, target):
    with self.lock:  # threading.RLock(), made in __init__
        ...  # the same body as in step 9
```

The second call then finds that it's Black's turn, and gets false. Two games have two locks, so they never wait for each other.

The tests make one call at a time, so the reference code leaves the lock out. The lock also doesn't say who is calling. Whether this phone may move White's pieces is a question for the part that knows the players.

### What the copies cost {#copy-cost}

{{figure: copy-or-back}}

Every offered move copies 64 cells, and then asks every enemy piece for its squares. A position usually offers a few dozen moves. Two people playing never notice.

A program that looks for good moves is different, since it may try millions of positions. It changes one board and puts it back, as on the right of {{fig:copy-or-back}}. It pays with a careful way back for each special move, the very thing step 9 avoided.

There's a cheaper step to take first. `status` only needs to know whether there's one allowed move, so it can stop at the first it finds.

### In a machine coding round {#coding-round}

You have about two hours, and code that has to run. Write one file for each job.

- The class the callers use: `solution.py`, or `Chess.java`.
- The turns, the result and the old positions: `game.py`, or `Game.java`.
- One moment, with the list of allowed moves: `position.py`, or `Position.java` and `Move.java`.
- The squares, and their names: `board.py`, or `Board.java`.
- The ways of moving: `pieces.py`, or `Piece.java`, `Movement.java`, `Slider.java`, `Leaper.java` and `PawnMoves.java`.

{{timeplan}}

Inside the first part, build the ways of moving, then the test from step 5, then the endings, then setup. Castling, undo and the capture in passing come after, and they should only add. If undo takes you long, a move is changing a position somewhere.

Write a small demo that plays the saved game and prints the board after each call. The reviewer runs that first.

Then expect these.

- "Where's the rule for a shielding piece?" There isn't one. Open `exposesKing`, from step 5.
- "How do I add a piece?" One line in the table of kinds, and its letter in `Board.read`. *A piece that moves like a knight or a rook* does it.
- "Why isn't castling in the king's way of moving?" It would have to know the rook, the past and the attacked squares. Step 8 keeps those in Position.
- "Which tests matter?" The bishop on e2, the two pawns on one row, the king that came back, and stalemate beside mate.
