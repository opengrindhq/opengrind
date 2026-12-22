## The question {#question}

Design the core of a text editor. A person types, moves a cursor, selects text, and copies, cuts and pastes it. Any edit can be undone, and undo must put back exactly what was there. New commands will keep coming, and each must undo too.

{{figure: note}}

We'll follow one person and one short note. Nia is planning a camping trip. She types "pack tent", a line break, and "wash ", with a space at the end.

She tries a word and takes it back. She types over another, and cuts "tent" to use it again on the second line. Every key she presses is the next thing our design can't do yet.

Here's one problem to keep in mind. By the end, the note says "PACK tent" and "wash tent". PACK is selected, and the cursor stands just after it. Nia replaces every "tent" with "hammock", and presses undo once.

{{figure: one-undo}}

What must come back in {{fig:one-undo}}, and what did the editor have to remember? Two places changed, and each new word is longer than the old one. Step 11 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How is the text held, and what is the cursor? | As one string, line breaks included. The cursor is a number from 0 to the length. A new note is empty, with the cursor at 0. |
| What does backspace delete? | The one character before the cursor. A line break counts, so deleting it joins two lines. At the very start it does nothing. |
| What counts as one thing to undo? | Each edit that works is one step, however long the text. A refused call or a cursor move isn't a step. |
| What does undo put back, and when can I redo? | The text, the cursor and the selection, as they were just before the step. Redo works after an undo, until a new edit works. |
| What can be selected? | Any stretch with at least one character. Typing replaces it and backspace deletes it, each as one step. |
| How long does a selection last? | A move ends it, and so does typing, backspace, cut, paste or replace all. Capitals keeps it. |
| Does undo change the clipboard? | Never. Copy and cut need a selection, and paste needs something on the clipboard. |
| What if a request can't be done? | Nothing throws and nothing changes. The call returns false, or 0 for replace all. |
| Will there be more commands? | Yes. Expect capitals and replace all, and each must undo as one step. |

So we build four things.

- Type, delete and move a cursor in a note of many lines.
- Undo and redo any edit, one step at a time.
- Select text, then copy, cut, paste or type over it.
- Take new commands without changing how undo works.

Three promises sit above the rest. Undo puts back exactly what was there. A selection never points at text that has gone. And a refused request changes nothing.

We leave out drawing the text, scrolling, reading keys, fonts and files. There's one note, and one person writing it.

## Step 1: Keep the note as one string {#one-string}

Nia types "pack tent", a line break, then "wash ". Nothing holds the note yet, or knows where her next letter goes.

> Think first: The note has two lines. How would you hold the text, and what kind of thing is the cursor?

The prompt is full of nouns: document, line, cursor, character. Give a class only to a noun that has something to do. A character does nothing, and a line only sits there. The document does something: it holds the text and lets it change.

So we start with one class, Document, and it keeps the whole note as one string. A line break is a character in that string, like any other.

The cursor stands between characters, so it can be one number. {{fig:gaps}} counts the places it can stand on the first line.

{{figure: gaps}}

That number is an **offset**, a position in the text given as the number of characters before it. The whole note has 15 characters, so its cursor can be anywhere from 0 to 15.

Typing puts the new text at the cursor and moves the cursor past it. Backspace takes out the character before it.

You might have reached for a list of lines instead, with a cursor made of a line and a column. Try it on one key. The cursor is at the start of the second line, and Nia presses backspace.

{{figure: two-lines}}

| Option | Verdict |
|---|---|
| A list of lines, and a cursor with a line and a column | Works at a cost: joining two lines and splitting one each need code of their own |
| One string, and a cursor that is one number | Our pick |

In {{fig:two-lines}}, the character before the cursor is the break. So it goes, and the note is one line, "pack tentwash ". No code mentioned lines.

Lines still matter when someone asks for one. We don't store them. We cut the string at its breaks and count from 0.

{{code: Document.line}}

{{code: Document.lineCount}}

In Java, the -1 tells `split` to keep an empty last line, which it would otherwise drop. An empty note has one line, and it's empty.

This has a price. Asking for a line reads the whole string, and an edit may copy or move most of it. A note of a few thousand characters doesn't notice, and Go deeper takes a big one. In Java, an emoji can also count as two characters.

Every key so far was a sensible one. Next, Nia presses backspace at the very start.

## Step 2: Put the checks in a class of their own {#say-no}

The cursor is at 0, and Nia presses backspace. Our code takes out the characters from -1 to 0. In Java the call throws. In Python it's worse: nothing throws, and most of the note appears twice.

{{figure: off-the-start@alone}}

> Think first: Which class should notice that there's nothing to delete, and what should come back?

Someone must say no before the text is touched. One `if` would do it, so the question is where it lives.

The document could check, since it knows its own length. That gives the right answers. But then one class stores the text and also decides the rules, and every new rule opens it again.

So we add a second class, Editor. The editor knows what is allowed, and the document only does as it's told.

{{figure: off-the-start}}

Backspace at 0 is refused. So are typing nothing, and moving to a place outside the note, such as -1 or 16. Each call returns false before anything has changed. "Refused" always means the same thing: the document was never told to change.

One more class stands in front, TextEditor. It only passes each call along. Callers keep one small front, and the classes behind it are free to change.

{{figure: map@say-no}}

The cost is some trust. Handed a bad range directly, the document still spoils the text or throws. So only the editor may tell it to change.

Bad keys are safe now. A good key can still be a mistake. Nia types "big " before "tent" and wishes she hadn't, and nothing remembers how the note looked before.

## Step 3: Write each edit down as a swap {#one-swap}

Nia typed "big " at 5, and the first line says "pack big tent". She wants it back as it was, and all we have is the new text.

> Think first: What is the least an edit must remember, so that it can be taken back later?

Copying the whole note before every edit would work. Undo is then exact, and there's almost nothing to write. But one letter typed into a long note keeps another copy of all of it.

{{figure: copies}}

{{fig:copies}} shows three small edits remembered both ways. The copies keep the parts that never changed, three times over.

Now look at what the edits do to the text. Typing takes nothing out and puts "big " in. Backspace takes one character out and puts nothing in. Both are the same move: at some start, swap one stretch of text for another.

{{figure: swaps}}

So one object can describe either edit, with three values: the start, the text taken out, and the text put in. To do the edit, swap the old text for the new. To undo it, swap the new for the old.

| Option | Verdict |
|---|---|
| Copy the whole note before every edit | Works at a cost: it keeps all of a long note for one letter |
| An Insert class and a Delete class, each with its own undo | Works at a cost: each one's undo is the other's apply, so the same two moves are written twice |
| One swap: the start, the text out and the text in | Our pick |

Remembering only where it happened and how many characters isn't enough. That takes back typing. But after a backspace the deleted character is gone, and a count can't bring it back.

The document needs one way to change, and a swap uses it in both directions.

{{code: Document.replace}}

{{code: ReplaceRange}}

An edit kept as an object that can do and undo itself is the **Command pattern**. In Java, the class says it implements Command, a type that names those two methods. Step 10 gives that type a second class, and a reason to exist.

The swap doesn't touch the cursor. The editor made the swap, so the editor also says where the cursor goes after it: past the new text.

An edit now keeps the text it took out for as long as it can be undone. Its size follows the edit, not the note.

So each edit can take itself back. But Nia has made several, and nothing says which one goes first.

## Step 4: Take back the newest edit first {#history}

After "big ", Nia moves to the front and types "re". The first line says "repack big tent". We take back the older edit first, and it leaves "repacg tent".

> Think first: Which edit must undo take back first, and what goes wrong the other way round?

{{figure: wrong-order}}

The swap for "big " says to take out 5 to 9. That was right when it was made. But "re" at the front moved "big " along by two, as {{fig:wrong-order}} shows, so the swap took out the wrong four characters.

A swap's start is only sure to be right for the text as that edit left it. So undo must go backwards, newest first. Each swap then finds the text just as it left it.

That's a **stack**, a pile where the last thing put on is the first taken off.

{{figure: pile}}

A new class, History, keeps the pile. The editor hands it every edit that is allowed. The history applies the edit and puts it on top. Undo takes the top one off and tells it to undo itself. With an empty pile, undo returns false.

Keep the order of the work in mind: check first, then add to the pile. If a refused backspace left a step there, Nia's next undo would seem to do nothing.

The history never asks what kind of edit it holds. It only calls apply and undo, and steps 9 and 10 depend on that.

The pile grows with every edit, and it never shrinks by itself. Go deeper puts a limit on it.

The text now comes back right. We haven't looked at where the cursor ends up.

## Step 5: Save the cursor with each step {#cursor-back}

Nia types "big " at 5, moves to the end of the note, at 19, and presses undo. The text is right again, and 15 characters long. The cursor still says 19.

{{figure: lost-cursor@text-only}}

That's four places past the end. If she types now, Java throws. Python adds her letter at the end and moves the cursor to 20, in a note of 16.

> Think first: Where should the cursor be after this undo, and who should have remembered it?

An edit changes two things, the text and the cursor, and we took back only one.

It's tempting to work the cursor out: put it where the edit started. That's right for typing. But a backspace at 9 starts at 8, and before it the cursor was at 9.

You could mend the sum, by adding the length of the text taken out. It's right for typing and for backspace, but only because both happen at the cursor. An edit that happens somewhere else would need another rule.

So don't work it out. Save it. Just before the history applies an edit, it asks the document for a snapshot, a small object that holds the cursor. The step on the pile becomes an entry: the edit, together with the snapshot from before it.

{{figure: lost-cursor}}

Undo now has two parts. Swap the text back, then give the snapshot to the document. The cursor goes to 5, where it was when she typed, and not to where she had wandered since.

A saved state that is handed back later is the **Memento pattern**.

Could each edit save the cursor itself? Yes, but every kind of edit would then have to remember to do it. The history does it once, for all of them.

{{figure: map@cursor-back}}

This costs two small classes, Entry and Snapshot, and one saved number a step. And since moving the cursor makes no step, undo skips over moves.

Then Nia presses undo once too often. The step has left the pile, and nothing can repeat it.

## Step 6: Keep undone steps for redo {#redo}

Nia took back "big ", and now she wants it after all. We threw the step away when it left the pile.

> Think first: She undoes "big ", then types "re" at the start. What should redo do now?

Don't throw the step away. Move it to a second stack. Redo takes the top step from there, applies its edit again, and moves it back.

The cursor must land where the edit first left it, after "big ", at 9. The first snapshot can't say that, because it's from before the edit. So an entry keeps a second one, from just after.

The editor already says what that state is when it makes the edit. The history sets it on the first run, and again on every redo.

{{figure: two-stacks}}

One rule remains, and the last frame of {{fig:two-stacks}} shows it. After the undo, Nia types "re" at the front, and the redo stack is emptied. {{fig:stale-redo}} shows why.

{{figure: stale-redo}}

The undone step still says 5. But the text has moved along, so "big " would land inside a word. The undone steps belong to a text that no longer exists, so a new edit that works throws them away.

A refused edit is different. It changed nothing, so the undone steps still fit, and the redo stack is left alone. This falls out of step 2, since a refused edit never reaches the history.

That finishes the class.

{{code: History}}

The cost is that one new edit loses every undone step for good. That's the rule we were given, and it's what most editors do.

Every edit so far happened at the cursor. Now Nia wants to replace a whole word.

## Step 7: Let an edit cover the selection {#selection}

Nia wants "bring" in place of "pack". With the keys we have, she backspaces four times and types: five steps. One undo gives her " tent", with no first word at all.

She would rather select "pack" and type.

> Think first: She selects "pack" and types "bring". What does the swap hold, and how many steps is it?

A swap can already take text out and put text in at once. We only ever gave it an empty stretch, or one character. So let the selection choose the stretch.

{{figure: cover}}

A Selection is a start and an end. The document holds it, next to the cursor. In {{fig:cover}} it covers 0 to 4, so one swap takes out "pack" and puts in "bring". That's one step, and one undo brings back the word.

Deleting the selected text first and then typing would be two steps. One undo would then leave the note with neither word.

Typing now has one method behind it, called `write` here. When something is selected, it swaps that stretch. When nothing is, it uses the empty stretch at the cursor, as before.

{{code: Editor.insert}}

{{code: Editor.write}}

Backspace over a selection is the same swap with nothing to put in.

{{code: Editor.backspace}}

The swap and the history didn't change. The state around a step did: a snapshot now holds the cursor and the selection. So undo puts "pack" back, with the cursor after it, and selects it again.

A selection must never point at text that has gone. Say it stayed at 0 to 4 after she typed "bring". It would now cover "brin", which nobody selected. So typing ends the selection, and a move ends it too. {{fig:life}} is its whole life.

{{figure: life}}

{{code: Editor.select}}

{{code: Editor.move}}

A bad range is refused, and an earlier selection stays as it was.

{{figure: map@selection}}

One cost falls on the caller. A selection must have its start before its end. Someone who drags from right to left has them the other way round, so the caller must swap them first. Select from 4 to 0 is refused.

Next, Nia wants "tent" on the second line too, without typing it again.

## Step 8: Keep the clipboard out of undo {#clipboard}

Nia cuts "tent" from the first line, then sees that she wants it on both. She presses undo, moves to the end and pastes. If undo had also emptied the clipboard, there would be nothing to paste.

> Think first: She cuts "tent", presses undo, then pastes. What should happen, and where must the clipboard live?

The clipboard is one string, the text last copied. It isn't part of the note. So no snapshot saves it, and undo never touches it. It belongs to the editor.

{{figure: cut-undo-paste}}

Copy puts the selected text there. It changes nothing in the note, so it's no step.

The other two need no new kind of edit. Cut is a copy, then the swap that backspace makes. Paste is typing whatever the clipboard holds, over a selection too.

{{code: Editor.cut}}

{{code: Editor.paste}}

So cut is one step. Making it two, the copy and then the delete, would leave one undo that seems to do nothing.

The checks stay in the editor, with the others. Copy and cut need a selection. Paste needs some text on the clipboard.

After {{fig:cut-undo-paste}}, the note says "pack tent" and "wash tent", and the cursor is at the end, at 19.

This clipboard belongs to one editor. Pasting from another program needs the computer's own clipboard instead, read and written in the same two places.

Now someone asks for a command nobody planned.

## Step 9: Add a command without touching undo {#new-command}

Nia selects "pack" and asks for capitals. New commands will keep coming, and each must undo like the rest.

> Think first: Which classes change for a "capitals" command, and which don't?

You might write an edit class whose undo turns the letters back to small ones. Say Nia had typed "Pack", with one capital.

{{figure: letters-back}}

In {{fig:letters-back}}, small letters can't tell you which one was a capital. The old text can.

So ask what the command does to the text. It takes "pack" out and puts "PACK" in. That's a swap again. The editor gains one method that works out the new text and builds the swap.

{{code: Editor.upper}}

The method has two decisions of its own. If the new text equals the old, it returns false, so asking twice leaves no step that undoes nothing. And the word stays selected afterwards.

The second one is why `upper` doesn't call `write`. Typing the capitals over the selection gives the right text, and it undoes. But the selection is lost, and we were told that capitals keeps it. The editor already tells the history what the state after an edit is. So here it says: the same cursor, the same selection.

{{figure: twist-new-commands}}

{{fig:twist-new-commands}} is what to say when you're asked what a new command costs. The editor gains a method, and TextEditor passes one more call along. There's no new edit class. The history and the document stay as they were.

That holds for a command that swaps one stretch of text. One that changes something else, such as a bookmark, needs a class of its own with apply and undo. And what it changes has to be put back there.

One command, one swap. Replacing a word everywhere is many.

## Step 10: Make many swaps count as one {#one-step}

Nia replaces every "tent" with "tarp". Two places change. As two swaps that's two steps, and one undo leaves the note half changed.

{{figure: half-changed}}

> Think first: One undo must bring back both words. How, if the history only knows single edits?

The history calls an edit's apply and undo, and never looks inside. So give it one object that holds many. A Batch is a list of edits, with the same two methods. Its apply applies each one. Its undo undoes each one, last first.

{{code: Batch}}

The history puts it on the pile like any other edit. {{fig:one-press}} shows one undo reaching both swaps.

{{figure: one-press}}

Now the type from step 3 has a job.

```java
interface Command {
    void apply(Document doc);

    void undo(Document doc);
}
```

```python
command.apply(doc)   # no type is needed: a command is
command.undo(doc)    # any object with these two methods
```

Command is an interface: it names the methods a class must have, and says nothing of how they work. ReplaceRange and Batch both keep that promise, and the history needs only the promise.

A group used just like one of its members is the **Composite pattern**.

| Option | Verdict |
|---|---|
| Run each swap as a step of its own | Breaks: one undo takes back one word of two |
| One swap of the whole note, old text for new | Works at a cost: it keeps the whole note twice to change two words |
| A batch: a list of swaps that is itself an edit | Our pick |

Before it changes anything, the editor finds every match. It reads from left to right, and after a match it goes on past it. So matches never overlap, and new text is never searched. With no match, the call returns 0 and makes no step.

The price is one small swap for each match. A word found a thousand times is a thousand of them, each with its old and new word.

There's one thing we got away with. "tarp" is as long as "tent", so no match moved. "hammock" is longer.

## Step 11: Change the last match first {#last-first}

This is the problem from the start. "tent" is found at 5 and at 15. We change them in that order, and the second line comes out as "wahammockent".

> Think first: In what order do you change the two matches, and why?

The first swap made the note three characters longer. So 15 is no longer where "tent" begins.

A swap moves everything after it, and nothing before it. So start from the end: change the match at 15, then the one at 5. Each start is still right when its turn comes, whatever the lengths.

{{figure: shift}}

| Option | Verdict |
|---|---|
| Left to right, with the starts we found | Breaks: later matches have moved when the new word has another length |
| Left to right, adding up how far the text has moved | Works at a cost: right, but there's a running sum to keep, and to get wrong |
| Right to left, with the starts we found | Our pick |

Changing one match and then searching again from the start isn't safe either. Replace "tent" with "big tent", and the search finds the same word for ever.

{{code: Editor.replaceAll}}

The last lines give the state after. We were told that replace all clears the selection and leaves the cursor at its offset. If the note is now shorter than that, the cursor goes to the end.

Now press undo once.

{{figure: payoff}}

The batch runs in reverse: 5 first, then 15. Each swap again finds the text as it left it. Then the history puts back the snapshot, as it does for every step.

So in {{fig:payoff}} both words are back, the cursor is just after PACK, and PACK is selected again. That answers the question we started with. The editor had to remember two small swaps, their order, and one snapshot.

Say one more thing aloud. After replace all, the cursor keeps its number, not its place. Had it been after the last "tent", it would now be inside "hammock". That's the rule we agreed.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the top. Callers talk to TextEditor. Editor checks each request, builds the edit, and says where the cursor goes after it. It also holds the clipboard.

Document holds the text, the cursor and the selection, and decides nothing. History keeps the order of the steps, and the state around each one. Below it are the edits themselves, and a Command is all the history ever sees.

Here's one edit and one undo through all of it. "wash" is selected, and Nia types "dry" over it.

{{figure: type-undo}}

Each class has its own reason to change. A new rule about what's allowed opens Editor. A new way to hold the text opens Document. A new kind of edit is a new class, and undo never hears of it.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what one undo puts back, what counts as a step, what's left out |
| 7 | Steps 1 and 2: one string, and who says no |
| 9 | Steps 3 and 4: the swap, and the order of undo |
| 8 | Steps 5 and 6: the cursor, and redo |
| 7 | Steps 7 and 8: the selection and the clipboard |
| 3 | Step 9: one new command |
| 6 | Steps 10 and 11: replace all as one undo |

Say early that typing and deleting are the same swap. It's the idea the rest stands on. Write the swap and the history in full. The rest can be a name and a line of talk.

Trace one undo aloud, with the text, the cursor and the selection after each call. Pick one where the cursor has moved since the edit, because that's the one people get wrong.

If time runs short, speak the clipboard and capitals. Keep replace all, since it shows why the order inside a batch matters.

Then expect a push or two. The usual ones are one undo for a whole word, several cursors, a very long text, and two threads. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one string and a number, and let each key break it.

1. A note with nowhere to live: one string, and a cursor that counts characters.
2. A backspace at the start: a class that says no first.
3. A word to take back: an edit written down as a swap.
4. Two edits, undone in the wrong order: a stack, newest first.
5. A cursor past the end: a snapshot from before each edit.
6. A word wanted after all: a second stack, emptied by a new edit.
7. A word to type over: a swap that covers the selection.
8. A cut, undone and then pasted: a clipboard that undo never touches.
9. A command nobody planned: one more method that builds a swap.
10. Two words changed at once: a list of edits that is itself an edit.
11. A new word longer than the old: the last match first.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change before any detail.

### One undo for a whole word {#typing-groups}

"Typing a word letter by letter makes one undo step for each letter. A person expects one undo to take back the whole word. What changes?"

{{figure: letters}}

In {{fig:letters}}, nine keys become three steps. The history can join a new edit to the last step, as a Batch of the two. The joined step keeps the first one's state from before, and the last one's state from after. So undo is still exact.

{{figure: twist-typing-groups}}

The editor says which edits may join: one letter, typed with nothing selected. It also says when a word ends. A move, a select or an undo ends it.

You might compare states instead: join when the cursor is where the last edit left it. That fails when Nia moves away and comes back to the same place. The cursor looks the same, but she has started something new.

### Several cursors at once {#multiple-cursors}

"Users want several cursors, each typing at once. How would you support that?"

{{figure: cursors}}

One key press now makes one swap for each cursor. That's a Batch with the last place first, so one undo takes back all of it.

Then each cursor must move. It moves by its own new text, and by the text typed before it. That's why the second one in {{fig:cursors}} moves twice as far.

{{figure: twist-multiple-cursors}}

The cursor and its selection become a list, in the document and in the snapshot. TextEditor gains calls to add a cursor and drop one. The way the document changes its text stays the same, and so do the swap, the batch and the history.

Then say what happens when two cursors meet. After a few backspaces they can stand in the same place, and from then on they're one cursor. Selections that overlap join too.

### Find the next match {#find-next}

"Add a find command that selects the next match after the cursor. What does it touch?"

{{figure: twist-find-next}}

The editor gains one method. It searches from the cursor and selects what it finds. The search itself comes out of replace all into a small helper that both use.

Nothing in the text changes, so there's no step, and anything that could be redone still can.

In Nia's last note, from the top, find selects the first "tent". Selecting puts the cursor at its end, so the next find gets the second one. Then there are none left. Ask which they want: return false, or start again from the top.

### Show a line and a column {#line-and-column}

"The cursor should be shown as a line and a column, and a person can jump to one. Where does that go?"

{{figure: twist-line-and-column}}

The offset stays the one real position. Line and column are worked out from it, by two short methods in the document: one each way. Storing both would mean two facts to keep in step on every edit.

We count from 0, and people count from 1. So the end of "wash " is line 1, column 5 to us, and line 2, column 6 on the screen. Add the one where it's shown, and nowhere else.

A jump past the end of a line stops at its end. The up and down keys use the same two methods. They also need the column she started from, so that a short line on the way doesn't lose it. The editor can keep that until any other key is pressed.

### A million characters, and a limit on undo {#big-note}

"The document now has a million characters. What does each key cost, and what would you change first?"

{{figure: storage}}

In Python, each edit copies the whole string. In Java, it moves everything after the cursor. Three well-known ways to hold the text avoid most of that.

- A gap buffer keeps empty room at the cursor, as {{fig:storage}} shows. Typing fills the room. Jumping far away has to move the gap.
- A piece table never changes the text it was given. It keeps a list of pieces: this stretch of the original, then this stretch of what was typed.
- A rope cuts the text into a tree of short strings, so an edit touches only a few of them.

Whichever you pick lives inside Document. The edits, the editor and the history don't change, because all they ask for is a stretch to read or to replace. Finding a line would need help too, such as a list of where the lines start.

The undo pile is a separate cost. A limit goes in History alone: after so many steps, drop the oldest one from the bottom. Those first edits can then never be undone, so say so. One huge paste is still one step, so a limit on characters kept may suit better than a limit on steps.

### Two threads on one editor {#two-callers}

"A plug-in edits the note from another thread while the person types. What breaks?"

Say the first line is "pack big tent", with the cursor after "big ". Nia presses backspace. The editor has built its swap, to take out the space at 8. Then the plug-in calls undo.

{{figure: race}}

The undo takes out "big ". Then Nia's swap runs on a text it wasn't made for. In {{fig:race}} it takes the last letter off "tent". The history still believes a space was taken out, so undoing that step gives "pack ten ", with a space at the end.

This is a **race condition**: a result that depends on which of two callers gets there first. Checking, building the swap and running it must be one piece that nobody can enter halfway. So put one lock on the editor, something only one thread can hold while the others wait.

```java
synchronized boolean cut() {
    if (doc.selection == null) return false;
    clipboard = selected();
    write("");
    return true;
}
```

```python
def cut(self):
    with self.lock:  # threading.RLock(), made in __init__
        if self.doc.selection is None:
            return False
        self.clipboard = self.selected()
        self._write("")
        return True
```

{{figure: race-locked}}

Every public method of the editor takes it, the ones that only read too. Today TextEditor asks the document directly for the text, the cursor and the lines, so move those into the editor first.

Cut calls `selected`, which takes the same lock again. In Java, `synchronized` allows that. In Python, use an RLock, because a plain Lock would wait for itself for ever.

The reference has no lock, on purpose. The tests make one call at a time, and an editor on a screen usually takes every key on one thread.

Two people editing one note is a different problem. A lock can't help when each has a copy. Every edit then has to be shifted past the edits it didn't know about, and that's a design of its own.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the callers use: `solution.py`, or `TextEditor.java`.
- What is allowed, and the clipboard: `editor.py`, or `Editor.java`.
- The text, the cursor and the selection: `document.py`, or `Document.java`.
- The edits: `commands.py`, or `Command.java`, `ReplaceRange.java` and `Batch.java`.
- The two stacks: `history.py`, or `History.java`.
- The small things they pass around: `models.py`, or `Entry.java`, `Snapshot.java` and `Selection.java`.

{{timeplan}}

Finish undo before you start on the selection. A selection added to a working undo is a few lines. An undo added to six finished commands is six different pieces of code. Replace all comes last, and it should take minutes.

Keep the last minutes for a small demo that types Nia's note and prints the text, the cursor and the selection after every call. The reviewer runs that first. Then expect these.

- "Why is there no Insert and no Delete?" Show that each one's undo is the other, as step 3 does.
- "Who saves the cursor?" The history, for every edit. Step 5 says why.
- "Where would I add a new command?" Open `upper`, the method step 9 added.
- "How would you test one edit?" Make a document, apply a swap, undo it, and compare the text. No editor needed.

### In an implementation round {#stage-by-stage}

The work comes in four parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version: leave out what a later part adds until you get there.

**Typing and lines** is steps 1 and 2. Each edit, and each question about a line, does work that grows with the length of the note. These tests catch people:

- backspace at 0, and at the start of a line
- moving to exactly the length, which is allowed, and one past it, which isn't
- a line number below 0, and an empty note, which has one line

**Undo and redo** is steps 3 to 6. An undo costs one swap. These tests catch people:

- undo of a backspace, which must put the cursor back after the character
- undo after the cursor has moved away
- a refused edit, which must leave the redo steps alone

**Selection and clipboard** is steps 7 and 8. These tests catch people:

- a bad range, which must keep the old selection
- typing over a selection across a line break
- paste after undoing the cut
- undo, which must select the text again

**More commands** is steps 9 to 11. Replace all reads the note once, then makes one swap for each match. These tests catch people:

- capitals on text that has no small letters: false, and no step
- an empty word to find, which returns 0
- a new word that contains the old one
- a cursor past the end once the text has got shorter
