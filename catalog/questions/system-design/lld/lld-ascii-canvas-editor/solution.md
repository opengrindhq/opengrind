## The question {#question}

Design an editor for drawing on a grid of characters. People add boxes, straight lines and text, and the editor shows the grid as rows of text. Every change can be undone and redone. And a new drawing tool must not change the editor's core.

We'll follow one small drawing. Noor sketches a service on a canvas 13 columns wide and 3 rows tall.

She draws a box at the top left, 7 wide and 3 tall, and writes API inside it. She writes DB to the right, at column 10. Then she joins them with a line along the middle row.

{{figure: drawing}}

{{fig:drawing}} shows her drawing once the line is in. Each shape has the id the editor gave it: the box is 1, API is 2, DB is 3 and the line is 4.

Here's one problem to keep in mind. Noor's line runs along the middle row, from the box to DB. It writes - over the box's right edge, and - over the D. Then she presses undo.

{{figure: under}}

Those two cells must show | and D again, as {{fig:under}} marks. Where does the code find them? Step 4 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How is the grid addressed, and what does render give back? | Columns and rows count from 0 at the top left. One string a row, top first, each exactly as wide as the canvas. A canvas with no cells renders as an empty list. |
| What can be drawn, and what if it can't? | Hollow boxes at least 2 by 2, straight lines across or down, and text along one row. Anything else is refused with -1 and changes nothing. Nothing throws. |
| What does each call give back? | An add gives the new shape's id, or -1. Undo, redo, move and remove give true or false. |
| What if two shapes overlap, or one runs off the edge? | The later shape is drawn on top. Cells outside the grid are simply not drawn. |
| What counts as one change for undo? | Each successful add, and later each move and removal. A refused request is no change. |
| What does redo bring back, and when is it lost? | The change undone most recently, with the same id and the same place on top or under. A new change throws away whatever could be redone. |
| Is an id ever used twice? | Never. The next shape gets a number above every id given so far, even after an undo. |
| Will people pick shapes on the grid? | Yes, later: click a cell to get a shape, then move or remove it. Only a box's border is the box. |
| How many shapes, and how many people at once? | A few hundred at most, one call at a time. Be ready to say what breaks with two people drawing. |

So we build five things.

- Boxes, lines and text drawn on a grid of a fixed size, shown as rows.
- A refusal for a shape that can't be drawn, and a new id for every other one.
- Undo and redo for every change, in order.
- Picking the shape at a cell, then moving or removing it, each undoable too.
- A new kind of shape added without editing the editor's core.

Three promises sit above the rest. A refused request returns -1 or false, records nothing and never throws. Undo puts the drawing back exactly, ids and layers included. And an id is used once, ever.

We leave out colours, fonts, a mouse and any screen: a cell holds one plain character. The canvas never changes size. There are no filled shapes, no diagonal lines and no text over several rows. Two people drawing at once waits for Go deeper.

## Step 1: Paint a box into a grid {#paint}

Noor makes a canvas 13 wide and 3 tall, and adds a box at (0, 0), 7 wide and 3 tall. Nothing can show it yet. No code holds a grid, or knows what a box looks like.

> Think first: What is the least you need to keep to show Noor's box as rows of text?

It's tempting to start with a Grid class, a Cell object for every square, and a Box class, before anything is drawn. But somebody still has to draw the box. And an object for each square holds one character. Start with rows of characters, and add a class only when something needs it.

The tests make one object and call methods on it named add_box, add_line, add_text and render.

So the design starts as one class, CanvasEditor, the class the tests call. We'll call it the front. It holds the grid: a list of rows, each a row of spaces. It also holds a counter, a number that goes up by one for each new shape and hands out ids from 1.

add_box walks the box's border. It writes + at the four corners, - along the top and bottom, and | down the two sides. The inside is left alone.

{{figure: box-rule}}

{{fig:box-rule}} shows Noor's box cell by cell. The top row is + then five - then +. The middle row is | then five spaces then |. The bottom row repeats the top, and the rest of the grid stays blank.

A cell outside the grid is skipped: one check before each write, and nothing else happens. Say a second box started at column 10 of row 1, 5 wide and 3 tall. Only four of its cells land on the grid, and the rest are dropped.

render joins each row into a string. A canvas with no cells has no rows, so it renders as an empty list. The box comes back as id 1, from the counter.

{{figure: map@paint}}

The cost is one grid of characters, as big as the canvas, and each add writes into it once. That's fine for now. But Noor wants text and a line next, and each would be one more loop that writes into the grid, with its own edge check.

## Step 2: Let each shape list its cells {#shape-cells}

Noor adds the text API inside the box, the text DB at column 10, and a line along row 1 to it. Painted in place, that's three more loops writing into the grid, each with its own edge check. And we were told new tools will come, and must not change the core.

> Think first: A fourth kind of shape arrives. What must the code that writes the grid know about it?

The first idea most people have is one record for every shape, with a field that says its kind. The drawing code then has a branch for each kind: if a box, do this; if a line, do that.

{{figure: branches}}

It draws. But {{fig:branches}} shows the price. Every new kind opens the drawing code and adds a branch, and that's the core we were told not to touch.

A second idea is to let each shape write itself into the grid. That draws too. But each shape repeats the edge check, and a shape can then only ever be drawn into a grid. A click, later, will want to ask a shape about its cells without drawing anything.

So ask each kind of shape one question: which cells do you draw, and with what character? The answer is a list of Cell(x, y, ch): x is the column, y the row, and ch the character.

{{code: Cell}}

Box, Line and Text each answer with a list of cells. They share one **interface**, Shape: a type that names the methods a class must have, and says nothing of how they work. Here, so far, it's one method, cells. Python needs no such type: any object with a cells method will do.

Now the code that writes into the grid is one loop for any shape. For each cell, if it's on the grid, write it. The edge check lives there once.

A box's cells come from its border. The code below leans on one helper, onBorder (`_on_border` in Python), which says whether a column and row lie on the box's edge. The method walks every cell of the rectangle, skips the inside, and picks the character.

{{code: Box.cells}}

Line and Text have the same shape. A line is across when its two rows match, and then it lists - for each column between its ends. Otherwise it is down, and lists | for each row.

A single cell counts as across, and the ends may come in either order. Text lists one cell per character, left to right, spaces included.

A shape drawn later writes over an earlier one. So Noor's line covers the box's | at column 6, and the D at column 10.

{{figure: kinds}}

{{fig:kinds}} lists each shape's cells on row 1, then writes them in the order Noor drew them. The line gives five cells of -, and DB gives two, the D and the B. Row 1 reads "| API -----B ".

Reading it cell by cell: column 0 is |, columns 2 to 4 are API, columns 6 to 10 are the line, and column 11 is the B.

{{figure: map@shape-cells}}

The cost: each shape builds a small list of cells to be drawn, instead of writing straight into the grid. That list is a few dozen cells at most.

But Noor's first try at the line slipped a row. Nobody yet says whether a shape can be drawn at all.

## Step 3: Refuse a shape before it gets an id {#refuse}

Noor's first line slips a row: add_line(6, 1, 10, 2). It's neither across nor down. Drawn anyway, it's a crooked line nobody can name. It must come back -1, change nothing, and leave the next line id 4.

> Think first: Noor's line is diagonal. Who notices, and when must they notice so that no id is used?

There's a wrong order to avoid first. Say the code takes the next id, then checks the shape. The slipped line uses 4, and the good line comes back as 5. A refused add must use no id, so the check comes first.

Then, where does each rule live?

| Option | Verdict |
|---|---|
| Check every kind's rule in one shared add method | Works at a cost: it gives the right answers, but that method now names every kind, and a new tool edits it |
| Let the constructor throw, and catch it in the front | Works at a cost: we were told nothing throws, so every add needs a catch only to say -1 |
| A method on each kind that returns the shape or nothing | Our pick |

Each kind knows its own rule, so each gets a small method, of, that returns the shape or nothing.

A box must be at least 2 by 2. A line must be across or down. Text can't be empty, and can't hold a newline. The rule lives next to the cells it protects.

{{code: Box.of}}

A method like this is a **static factory**: a method on the class itself that makes an object, or refuses and returns nothing. Line.of and Text.of have the same shape, each with its own rule. Here, nothing means null in Java and None in Python.

CanvasEditor gets one small helper, add, which takes any shape or nothing. Nothing means -1, before any id is taken. A shape takes the next number from the counter and is drawn. add_box is now one line: Box.of, handed to the helper. And the helper never asks which kind it was given.

{{figure: refused}}

{{fig:refused}} follows both of Noor's tries. The box, API and DB are already drawn. The slipped line: Line.of gives nothing, the helper says -1, and the counter stays at 3. The line across gets 4.

{{figure: map@refuse}}

The cost is small. A refused request is turned into -1 in one place, so no shape class ever passes -1 around. The helper and the counter live in CanvasEditor for now; the next step gives them a home.

Every drawing test passes now. Then Noor presses undo, and her line has written over two cells she wants back.

## Step 4: Keep the shapes, and draw them again {#keep-shapes}

This is the problem from the start. Noor undoes the line. The cell under the line's left end must show the box's | again, and the cell under its right end the D. Our grid holds - in both, and nothing anywhere remembers what was there.

> Think first: Which is the truth of the drawing, the grid of characters or the shapes, and why?

The quick fix is to undo the line by writing spaces over its cells.

{{figure: undo-paint}}

{{fig:undo-paint}} tries it. Compare the two marked cells of row 1 with the row she wants. Column 6 comes back blank, not |, and the D is gone. The space was never there.

| Option | Verdict |
|---|---|
| Write spaces over the line's cells | Breaks: column 6 comes back blank, and the D is lost |
| Copy the whole grid before each change | Works at a cost: undo is right, but every change keeps a grid as big as the canvas, and a grid still can't say which shape sits at a cell, which a click will need |
| Keep the shapes, and draw the rows from them | Our pick |

The characters are only a picture. What Noor drew is four shapes.

So keep the shapes, in a new class, Canvas. It holds its size, a map from id to shape, and the counter that names them. A map here is a lookup: give it an id, and it gives back the shape.

Beside it, the helper add moves out of the front into a class of its own, Editor. That's the core: it owns the canvas, and later more.

CanvasEditor now only passes calls along. The counter has moved once, from CanvasEditor into Canvas, beside the shapes it names. The class map at the end of this step shows both moves.

{{code: CanvasEditor.addBox}}

render starts from blank rows every time. It draws the shapes lowest id first, so a later shape lands on top. That order is the **z-order**: the order shapes are drawn in, so the last one drawn is on top. Here it's simply the id.

{{code: Canvas.render}}

In Java the map is a TreeMap, which hands its shapes back in id order. Python's dictionary doesn't, so render sorts the ids. put stores a shape under an id, and take removes one; each is one line.

{{figure: redraw}}

{{fig:redraw}} draws row 1 again from blank, one shape at a time. The box gives its two |. API goes inside, and DB to the right. The line goes last, over the | and the D.

Undoing an add is now taking one shape out of the map. Take line 4 out and draw again, and row 1 reads "| API |   DB ". The | and the D come back, because the box and DB never stopped being there.

Why a map, and not a list in the order drawn? A list draws just as well. But finding a shape by its id means a search, and a shape put back later must find its old place by hand. The map's order is the id's order, so a shape put back under its id is back in its layer.

{{figure: map@keep-shapes}}

The cost: every render draws every shape again. A few hundred shapes of a few dozen cells each is nothing to draw.

Undo can now take the latest shape out. But redo has to put it back, as the same id, and something must remember which one.

## Step 5: Undo and redo with two stacks {#two-stacks}

Noor undoes the line, then presses redo. It must come back as line 4, on top as before. Then say she had drawn something new instead. What could redo still bring back?

> Think first: Noor undoes the line and draws a new one. What is on each stack, and what id does the new line get?

Add a class, History, that keeps two stacks. A **stack** is a pile where the last thing put on is the first taken off. The stack called done holds what's in force. The one called undone holds what was taken back.

For now each entry is an added shape and its id. The editor's add hands both to the history's method run, which puts the shape in the canvas and pushes the entry on done.

1. undo pops done, takes that shape out of the canvas, and pushes it on undone.
2. redo pops undone, puts the shape back under its id, and pushes it on done.

Put back under the same id, the shape lands in its old layer, with no extra record. The map's order did that for us.

{{figure: stacks}}

{{fig:stacks}} follows the stacks call by call. After the line, done holds all four adds. Undo moves the line's add to undone. Redo puts it back on done and leaves undone empty.

Now the second half of the table. Say she undoes again, then draws a shorter line along the same row. It gets 5, not 4.

Why not 4? Because the counter never goes back. An id once given stays used. Giving the next shape "the number of shapes plus one" would hand out 4 again after the undo, an id already given, and we were told never twice.

The new line also empties undone. Keeping it would let redo bring line 4 back, on top of a drawing it was never part of, next to the line that replaced it. A new change means the old future is gone. So redo says false.

One thing doesn't empty undone: a refused add. It's no change, so it records nothing. A slipped line in that gap would say -1, and leave redo able to bring 4 back.

{{figure: map@two-stacks}}

In Java both stacks are a Deque, a list you can add to and take from at either end; we push and pop at one end only. In Python they're lists, with append and pop.

The cost: every change since the start is kept, so the history grows by one entry with each change. Later, each move and removal adds one too. An entry holds one small shape, so a long session still takes little memory.

If the interviewer wants a cap, say the last 50 changes, drop the oldest entry from the bottom of done once it holds more. That change can no longer be undone, and redo works as before.

But look at what an entry is. The stacks hold added shapes, and undo means "take it out". Every change so far has been an add.

## Step 6: Ask each shape whether it covers a cell {#pick}

Users want to click a shape, then move it or delete it. That's the first change of plan, and it brings three new calls. The tests name them select, move and remove_shape. Noor clicks column 6 of row 1, where her line lies over the box's edge. Which shape is that?

> Think first: Two shapes cover the cell Noor clicked. Which one is picked, and how does the code find it without asking what kind each is?

| Option | Verdict |
|---|---|
| Read the character at the cell from render | Breaks: the - at column 6 is the line's, and the box's edge lies under it; a character has no owner |
| Ask each shape for its cells, and look for the click among them | Works at a cost: right answers, but every click builds the whole list of cells for every shape it asks |
| Ask each shape whether it covers the cell, highest id first | Our pick |

Give Shape a second question: do you cover this cell? The canvas asks the shapes from the highest id down. The first that says yes wins, because it's the one on top.

Finding the shape at a clicked cell like this has a standard name, a **hit test**: asking which shape, if any, sits at the point that was clicked.

Why from the top? Asked from the lowest id up, column 6 would give the box, though the line lies over it. The shape you see is the last one drawn.

A cell off the grid picks nothing, before any shape is asked. Canvas does all of this in one method, hit.

{{code: Canvas.hit}}

Each kind answers in a few comparisons. A line covers its own cells. Text covers each of its characters, spaces too. A box covers only its border.

{{code: Box.covers}}

{{figure: border}}

{{fig:border}} shows why the border matters. A box that covered every cell inside its corners would pick itself on a click at column 1, which is blank. We were told only the border is the box. So a click on its blank inside isn't on the box, and the click goes to the shape underneath, if there is one.

{{figure: clicks}}

{{fig:clicks}} tries four clicks on row 1 of Noor's drawing. Column 6 is covered by the line and the box. The line is on top, so it gives the line's id.

Column 1 is inside the box, and nothing else is there, so it gives 0. Column 10 is the line over the D, so the line again. Column 11 is the B, so DB's id.

{{figure: map@pick}}

The cost: a click asks shapes one by one, from the top. With a few hundred shapes, that's quick.

The change of plan has a second half: moving and removing are changes that undo must reverse too. Steps 7 and 8 answer it. Noor can name the line now. Next she wants to remove it, and to be able to undo that.

## Step 7: Make each change undo itself {#remove}

Noor removes the line to see the D under it, then presses undo. Our stacks know only adds, so the removal was never recorded.

The top entry still says "added line 4", and undoing it takes the line out. It's already out, so nothing happens. A second undo takes DB away.

{{figure: remove-undo@adds-only}}

> Think first: Noor removes the line, then undoes. What must the undo do, and who should know that?

Undoing an add takes a shape out. Undoing a removal puts one back. So the history needs to know which is which, and there are two ways to tell it.

The first is a mark on each entry, "added" or "removed", and a branch on the mark in undo and redo. The second lets each change say for itself how to go forward and back.

| Option | Verdict |
|---|---|
| A mark on each entry, and a branch on it | Works at a cost: right for two kinds, but each new kind of change opens the history's undo and redo, the same branch we took out of drawing |
| A change object with its own apply and revert | Our pick |

A tempting shortcut is to undo a removal by adding the shape again. It breaks: the shape would get id 5 and be drawn on top. Remove the box and undo, and its | would land over the line.

So let each change carry its own way back. A change is a small object with two methods, apply and revert.

```java
interface Command {
    void apply(Canvas canvas);

    void revert(Canvas canvas);
}
```

```python
def apply(self, canvas): ...   # no Command type in Python: each change has
def revert(self, canvas): ...  # these two, and History calls nothing else
```

AddShape keeps an id and a shape: apply puts the shape in, and revert takes it out. RemoveShape keeps the same two, the other way round: apply takes the shape out, and revert puts it back.

{{code: RemoveShape}}

{{figure: changes}}

{{fig:changes}} sets the two side by side. Both keep the shape, so either can put it back under its own id.

The history now stacks changes, and only calls apply and revert. It never asks what kind of change it holds.

History's run applies a change. Then it pushes the change on done and empties undone. Its undo is below. Redo is the same, the other way round.

{{code: History.undo}}

The editor makes each change, and checks it first. An add that got nothing says -1. A removal of an id that isn't in the drawing says false. Either way nothing is recorded, so undone is left alone.

{{code: Editor.add}}

{{code: Editor.remove}}

Two kinds of change behind one interface, each knowing how to reverse itself: that's the **command pattern**. Each change is an object that knows how to apply itself and how to undo itself.

{{figure: remove-undo}}

{{fig:remove-undo}} runs Noor's calls again with the removal recorded. remove_shape(4) says true, and row 1 shows "| API |   DB ". Undo reverts the removal: line 4 is back, on top. A second undo, in the last row, takes back the add of line 4, so the line is gone again and DB stays.

Say she had removed the box instead. Undo puts the box back under its own id, so it's drawn first again, and the line still covers its edge.

{{figure: map@remove}}

The cost: one small object per change, and in Java an interface and a class per kind of change.

The D is still under the line's end, though. Noor wants to move DB one cell right.

## Step 8: Move a shape by making a new one {#move}

The line still covers Noor's D. She moves DB one cell right, move(3, 1, 0), and wants undo to put it back. DB must keep id 3 and its layer. And an undo must know how far to shift it back.

> Think first: DB moves one cell right. What does the change keep, so that undo can put it back?

The quick way is to remove DB and add it again, moved. It breaks: the new add takes id 5, so DB changes id and jumps to the top layer.

| Option | Verdict |
|---|---|
| Change the shape's x and y in place | Works at a cost: the same object is held by the canvas and by the add and remove changes, so a move edits what each of them would put back too; to trust undo, you must check every holder |
| A new shifted shape, and a change that keeps the amounts | Our pick |

Give Shape a third question: what do you look like, shifted by dx and dy? It returns a new shape, and leaves itself alone. A shape is **immutable**: never changed once made. A change makes a new object instead.

That's the whole of Shape now: three questions, and every kind answers each.

```java
interface Shape {
    /** Every cell this shape draws, with its character. */
    List<Cell> cells();

    /** Whether a click at this cell hits the shape. */
    boolean covers(int x, int y);

    /** The same shape, shifted. */
    Shape moved(int dx, int dy);
}
```

```python
def cells(self): ...         # no Shape type in Python:
def covers(self, x, y): ...  # Box, Line and Text each
def moved(self, dx, dy): ... # have these three methods
```

MoveShape is one more change. It keeps the id and the two amounts. apply swaps the shape for its shifted copy under the same id, and revert shifts it by the opposite amounts.

{{code: MoveShape}}

Both methods share one private helper. It's called shift, or `_shift` in Python, and it puts the shifted copy under the same id.

The id is unchanged, so the layer is too. The editor checks first: a move of 0 and 0, or of an id that isn't there, says false and records nothing.

{{code: Editor.move}}

{{figure: shift}}

{{fig:shift}} runs it. move(3, 1, 0) says true, and row 1 reads "| API -----DB". Undo shifts DB back one cell, and the D is under the line again. Redo moves it back.

Right after that undo, try two moves that do nothing: move(9, 1, 0), an id never given, and move(3, 0, 0). Both say false. Neither empties undone, so redo still brings DB's move back.

{{figure: map@move}}

The history didn't change for this step. A third kind of change is one new class.

{{figure: twist-select}}

{{fig:twist-select}} is what to say when you're asked what clicking, moving and removing changed. Four classes are new: the change interface and its three kinds. Shape, Canvas and History each learned one thing, and the editor three calls. How a shape lists its cells, render, and each of method stayed as they were.

The cost: a move makes a new shape object. A shape is a few numbers.

Every part works on its own now. But nobody has run Noor's whole session through them.

## Step 9: Run Noor's drawing by hand {#trace}

An interviewer will say "show me it works". Do it before they ask. A trace is a test you can run with a pen, and it finds mistakes while they're cheap to fix.

> Think first: Noor removes the line, undoes, then moves DB. Walk through the stacks after each call.

Take every call of Noor's session in order. After each one, say three things aloud: what it returned, what row 1 shows, and what's on the two stacks.

{{figure: trace}}

Slow down at three places, since code usually goes wrong there.

1. The slipped line. It says -1, and the stacks don't change. Undone was empty anyway, but a refused add must leave it alone even when it isn't.
2. The undo straight after the line. Row 1 shows the | and the D again, because the canvas draws from the shapes. Undone holds the add of 4.
3. The removal, its undo and the move. After the removal, undone is empty, since a removal is a new change. After the undo, undone holds the removal of 4. The move is a new change too, so it empties undone, and redo can no longer bring the removal back.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the top. Tests talk to CanvasEditor, which only makes shapes and passes calls along. Editor turns each request into one change, or into -1 or false.

Canvas keeps the shapes by id, draws them, and finds the one at a cell. History keeps the two stacks of changes.

Below them sit the two families. Every shape answers three questions, and every change knows how to apply and revert itself.

Here's Noor's move and its undo through all of it.

{{figure: move-undo}}

Each class has its own reason to change. A new kind of shape is a new class beside Box. A new kind of change is a new class beside MoveShape. A new rule about what is refused opens that kind's of, or the editor, and nothing else.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the grid, what's refused, what counts as a change |
| 10 | Steps 1 to 3: the grid, shapes that list their cells, refusing |
| 10 | Steps 4 and 5: keep the shapes, and the two stacks |
| 12 | Steps 6 to 8: picking, then removing and moving as changes |
| 4 | Step 9: Noor's session by hand |
| 4 | Another change or two from Go deeper |

Say early why the grid isn't stored: undo is the reason, and the interviewer will ask. Write render, the two stacks and one change in full, since those are where people slip. The rest can be a name and a line of talk.

If time runs short, speak the move instead of writing it: one new method on each shape, one new change. But keep the trace, which is worth more than another class.

Then expect a push or two. The usual ones are a new tool, bringing a shape to the front, a paste undone in one step, saving to a file, and two people drawing at once. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one class and a grid of characters, and let each of Noor's clicks break it.

1. One box on a grid: a class that paints it.
2. A line and two texts: shapes that list their own cells.
3. A slipped line: each kind refuses its own, before an id.
4. An undo that lost two cells: keep the shapes, and draw again.
5. Redo, and a new line after undo: two stacks, and ids never reused.
6. A click on two shapes: ask each, from the top.
7. Undo after a removal: changes that revert themselves.
8. DB one cell right: a new shape, and a change that keeps the amounts.
9. The whole session: traced by hand.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### A new tool, such as a filled box {#new-tool}

"A new tool arrives, say a filled box or a diamond. How is it added?"

{{figure: twist-new-tool}}

One new class, FilledBox, with of, cells, covers and moved. Its cells are every cell inside its corners, and it covers all of them. CanvasEditor gets one method, add_filled_box, which hands FilledBox.of to the editor.

Editor, Canvas, History and every change stay as they are. None of them ever asked what kind of shape it held, so none of them has a branch to add.

Say the limit too. This holds only while a tool needs nothing but those three questions. A tool that needs a fourth, such as a shape that sizes itself to the grid, changes Shape and every kind.

### Bring a shape to the front {#layers}

"Users want to send a shape to the back or bring it to the front. What changes?"

{{figure: twist-layers}}

The layer stops being the id. Canvas keeps an order of ids beside its map, and render and hit walk that order, not the ids. Its put adds a new id at the top and leaves a known one where it stands.

A new change moves a shape in the order, and remembers its old place so revert can put it back. RemoveShape must now remember where the shape stood, too. CanvasEditor gets two calls.

Every shape, History, AddShape and MoveShape stay the same. An undone add leaves the drawing as it was before the add, so a redo that puts the shape on top is right.

### Several shapes undone as one {#paste-group}

"Pasting a group of shapes should undo as one step. How would you do that?"

{{figure: twist-group-undo}}

Make a change that holds a list of changes. apply runs them in order, and revert runs them in reverse order. The history keeps it as one entry and doesn't change at all.

Take the ids when the group is made, one per shape, before anything is applied. Each inner AddShape keeps its id, so a redo brings back the same ids.

### Save the drawing as text, and load it {#save-load}

"A drawing must be saved as text and loaded again. How would you do that?"

{{figure: twist-save-load}}

Each shape writes itself as one line, starting with its kind's name. A table from a name to that kind's of reads a line back. So a new tool now also adds one entry to that table.

Save the ids and the last id given, so no id is ever reused after a load. Then decide about the history, and say it out loud: here it starts empty after a load, so undo can't reach back past it.

### Two people drawing at once {#two-callers}

The tests make one call at a time. Say Noor and Omar share one canvas, and both add a shape at the same moment.

{{figure: race}}

{{fig:race}} shows what goes wrong. Both calls ask the canvas for a new id, and both read the last id, 4, before either writes. So both get 5.

The second put replaces the first shape in the map, and one of them is gone. A render running at the same time can also read the map while it changes, and fail halfway.

Each person's calls run on their own thread: one line of work that the computer runs at the same time as others. So let one call in at a time, with a lock: something only one thread can hold, while the others wait.

One lock on the editor, taken in every public method, render and select too. Those only read, but without the lock they'd see a half-made change. In Java, the keyword synchronized on a method takes the object's lock for the whole call. In Python, `with self.lock` does the same for the lines under it.

```java
synchronized int add(Shape shape) {
    if (shape == null) {
        return -1;
    }
    int id = canvas.newId();
    history.run(new AddShape(id, shape));
    return id;
}

synchronized List<String> render() {
    return canvas.render();
}
```

```python
def add(self, shape):
    with self.lock:  # threading.Lock(), made in __init__
        if shape is None:
            return -1
        shape_id = self.canvas.new_id()
        self.history.run(AddShape(shape_id, shape))
        return shape_id

def render(self):
    with self.lock:
        return self.canvas.render()
```

{{figure: race-locked}}

{{fig:race-locked}} is the same moment with the lock. Noor's add takes it, gets 5 and puts her box. Omar's add waits, then gets 6. The canvas, the history and the changes need no lock of their own, since they're reached only through the editor.

The reference code leaves the lock out on purpose, because its tests never call from two threads. The price of adding it: a slow render on a big canvas holds up every add while it runs.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the tests call: `solution.py`, or `CanvasEditor.java`.
- The core that makes each change: `editor.py`, or `Editor.java`.
- The shapes by id, render and hit: `canvas.py`, or `Canvas.java`.
- The two stacks: `history.py`, or `History.java`.
- The changes: `commands.py`, or `Command.java`, `AddShape.java`, `RemoveShape.java` and `MoveShape.java`.
- The shapes: `shapes.py`, or `Shape.java`, `Cell.java`, `Box.java`, `Line.java` and `Text.java`.

{{timeplan}}

Get drawing right first, then undo, then clicking. A canvas that draws every shape right beats a clever history on a canvas that loses a cell. Moving comes last, and it should take minutes: if it changes the history, the split was wrong.

Write a small demo that runs Noor's session call by call, and prints what each call returns and the rows after it. The reviewer runs that first.

Then expect these.

- "Where would I add a new tool?" Next to Box, as one class, and one method on CanvasEditor.
- "Why isn't the grid stored?" Undo the line over the D, as step 4 does.
- "Why is an id never reused?" Undo, add, then redo, as step 5 does.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version: leave out what a later part adds until you get there.

**Draw** is steps 1 to 3. Each add asks a shape for its cells, and render writes them onto blank rows. These tests catch people:

- a box 1 wide, and a line from a cell to itself
- a line whose ends come in the other order
- text with spaces, which write over what's under them
- cells off the grid, on any side

**Undo and redo** is steps 4 and 5. Each change is one push, and undo and redo are one pop each. These tests catch people:

- a refused add between an undo and a redo, which must leave redo alone
- the id after an undo, which is never the one undone
- a redo after a new change, which says false

**Select, move and remove** is steps 6 to 8. A click asks every shape at most once. These tests catch people:

- a click inside a box, which picks nothing
- a move by 0 and 0, and a move of an id that isn't there
- a removed shape put back by undo, in its old layer
