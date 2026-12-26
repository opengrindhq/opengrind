## The question {#question}

A team shares a spreadsheet, and they all type into one grid at once. A formula reads other cells, so one typed number can change cells nobody touched. Everyone must see the same numbers, moments after each change. Design the system behind it.

{{figure: question}}

Maya and Leo plan a team trip in a small sheet called Trip, in {{fig:trip}}. It works out what each person pays. Two people drop out, so Maya changes People from 10 to 8.

{{figure: trip}}

Here's one problem to keep in mind. The obvious way is to go from People straight to the cells that use it. Each pays is one of them, so it becomes 200 / 8, which is 25.

That number is wrong. Step 3 says why, and what each person really owes.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How big does one sheet get? | Most hold a few thousand cells. The largest, the company's Ledger, holds {{ledger_cells}}, half of them formulas. |
| How soon must others see a change? | What you type shows at once. Others see it, and the results on their screen, within {{share_budget_ms}}, even on a slow line. |
| And when one change reaches millions of cells? | It may take longer, but no one may mistake an old number for a new one. |
| Two people type different values into one cell at the same moment? | The cell shows one, the same for everyone. The other must be kept, and both people told. |
| Can someone insert a row while others type? | Yes. Everyone's typing stays with the row they meant, and formulas still read the right cells. |
| How many sheets are open at once? | {{open_sheets}} at peak, with two or three people in most and up to a hundred in a busy one. |

One more promise: an edit the server has confirmed survives any one machine failing.

We're not building charts or filters, or merging the letters two people type inside one cell. We assume someone checked who may open the sheet. Days of editing with no connection are out too, but a line that drops for a few minutes is in Go deeper.

## The numbers that matter {#numbers}

Four numbers decide this design. The rates behind them are assumptions: say yours out loud, and use them the same way.

**{{full_recalc_s}}** is how long one core takes to work out every formula in the Ledger once. That's far too long for one edit, so we must know which cells a change reaches.

**{{ledger_load_s}}** is how long the whole Ledger takes to download on a good home line. So we send only the part a person is looking at.

**{{ripple_s}}** is how long one edit can keep a core busy, when it reaches every cell that uses an exchange rate. So a long change is worked out in small pieces.

**{{open_memory}}** is what all the open sheets take in memory. That's more than one server has, so the sheets are shared out.

{{all-numbers}}

## Step 1: Keep what was typed, and what it shows {#typed-and-shown}

Maya types `=B1*12` into B3, and the cell shows 120. Tomorrow, both must still be there. Start with the simplest design that does that.

> Think first: B3 holds `=B1*12` and shows 120. What do we store for it?

Store both parts. A cell has an input, what was typed, and a value, what it shows. For a plain number, the two are the same.

{{figure: cell-table}}

Keep only the value, and the formula is gone. Food could never follow People again. Keep only the input, and every formula has to be worked out before anyone can see the sheet.

The table in {{fig:cell-table}} has one row for each filled cell. An empty cell has no row at all. That's **sparse storage**, and it matters because a grid may offer a million rows, nearly all of them empty.

Maya's editor is the page in her browser. It sends what she typed to one server.

The server works out every formula in the sheet. One formula may read another's result, so it goes round again until nothing changes. Then it saves the cells and answers with their values.

This is enough for a small sheet. But the cost is that every edit works out the whole sheet, though most of it didn't change.

## Step 2: Find the cells one change reaches {#who-reads}

The Ledger has {{ledger_formulas}}. One pass over them takes {{full_recalc_s}}, for one changed number.

People were promised {{share_budget_ms}}, as {{fig:full-pass}} shows.

{{figure: full-pass}}

> Think first: Maya changes People from 10 to 8. How does the server know which cells to work out again, without looking at every formula?

A formula already names the cells it reads. Turn that around, and each cell knows who reads it. People is read by Food and by Each pays.

Draw an arrow from each cell to every cell that reads it, as in {{fig:arrows}}. The sheet is now a **dependency graph**, a map of what depends on what.

{{figure: arrows}}

The server loads the open sheet into memory and draws these arrows from the formulas. When People changes, it follows them and marks each cell it meets as out of date.

1. From People, it marks Food and Each pays.
2. From Food, it marks Total.
3. From Total, it reaches Each pays, which is already marked, so it stops.

No arrow leads from People to Bus, so Bus is left alone. Now the server works out the marked cells only. For the moment it still goes round them until nothing changes, as in step 1.

| Option | Verdict |
|---|---|
| Work out the whole sheet on more cores | Works at a cost: every edit pays for the whole sheet |
| Search the formulas for the changed cell's name | Breaks: it reads every formula on every edit, and misses Total, which never mentions People |
| Keep arrows from each cell to the cells that read it | Our pick |

When a formula itself changes, its old arrows go and new ones are drawn. The arrows are never saved, since the formulas can redraw them. The cost is memory: an open sheet and its arrows stay loaded while anyone has it open.

## Step 3: Work out each cell after the cells it reads {#right-order}

Going round until nothing changes does the same work many times. So let's work out each marked cell once, in the order the arrows lead. Now we get the wrong answer from the start.

{{figure: two-answers@as-reached}}

From People, the arrows lead to Food and Each pays first, and to Total after them. So Each pays divides the old Total by the new People: 200 / 8 = 25. When Total changes to 176 a moment later, nobody goes back.

> Think first: Food, Total and Each pays are marked. Which do we work out first, and what rule decides it?

Keep the two passes apart. The first pass only marks. The second works out the marked cells, with one rule: before a cell, first work out any marked cell it reads.

Start at Each pays. It reads Total, which is marked, so go there. Total reads Food, which is marked, so go there.

1. Food reads People, which isn't marked: 8 × 12 = 96. Take its mark off.
2. Total: 80 + 96 = 176. Take its mark off.
3. Each pays: 176 / 8 = 22. Take its mark off.

{{figure: two-answers@in-order}}

An order like this, where every cell comes after the ones it reads, is a **topological sort**.

The rule gives us a promise that the rest of the design leans on: a cell with no mark is right.

Working from the top of the sheet to the bottom also gives 22 here, but only because each formula happens to stand below the cells it reads. A total written above its numbers would read old ones.

The cost is a second pass. And a chain, such as a running balance, can be a million cells long. So the server keeps its own list of cells still waiting, rather than a function that calls itself a million deep. A cell that leads back to itself has no order at all; Go deeper has that case.

## Step 4: Draw one arrow for a whole range {#ranges}

One column of the Ledger holds {{running_totals}}. Each adds up everything from the first row down to its own. With an arrow for each cell read, that single column needs {{range_arrows}}.

> Think first: The Ledger has {{running_totals}} that each add up a long column. How do we record what they read without an arrow for every cell?

A range such as B2:B3 is one block, with a first row and a last row. So keep it as one: a single arrow from the range to the formula that reads it. The column in {{fig:range-arrows}} now needs one arrow for each formula.

{{figure: range-arrows}}

That raises a new question. When a cell changes, which ranges hold it? A long change asks that for every cell it marks, so we can't look through them all.

So each column keeps its ranges in an **interval tree**: a tree that finds every range holding a given row, without looking at the others.

{{figure: range-find}}

In {{fig:range-find}}, six running totals read column B, each down to its own row. When B4 changes, the tree finds the three that reach row 4: C4, C5 and C6.

Trip works the same way. Total reads B2:B3. When Food in row 3 changes, column B's tree finds the range from row 2 to row 3, and marks Total.

When People in row 1 changes, the tree finds no range that holds row 1. Only the plain arrows count.

The second pass needs the other direction. Before it works out Total, it asks which cells inside B2:B3 are still marked. Each column keeps its marks in row order, so one search finds them, even in a range of a million rows.

A range also covers its empty cells. So typing into an empty cell inside it reaches the total too.

The cost is a lookup in the tree for each marked cell, slower than following an arrow. And one arrow saves memory, not work: a total over a million cells still reads them all when one changes. Go deeper has a quicker way to add them up.

## Step 5: Show Leo the same numbers {#same-numbers}

Leo has Trip open too. Right now only Maya sees the new numbers. He must see them within moments, and never a mix of old and new.

> Think first: Maya's change gives three new results. Who works them out for Leo's screen, and what is sent to him?

The server works them out once, for everyone.

Each editor keeps a **WebSocket** open: a connection that stays up, so the server can send at any moment. The server takes a sheet's edits one at a time, and gives each the next number. Maya's is edit 41.

{{figure: edit-to-leo}}

Both editors get the same message, with all four cells. An editor puts it on screen at once, so nobody sees half a change. Two people at the same edit number see the same sheet.

| Option | Verdict |
|---|---|
| Send the input, and let each editor work out its own copy | Works at a cost: every phone must hold the whole sheet, and one machine must still decide the time for `NOW()` and the random number for `RAND()` |
| Each editor asks for changes every few seconds | Works at a cost: Leo is seconds behind, and most of the asking finds nothing new |
| The server works it out once, and sends inputs and results together | Our pick |

The cost is a wait. Maya sees her own 8 as she types, and for a round trip it stands beside the old results. So her editor shows a small sign that the edit is on its way.

## Step 6: Make an edit safe before anyone sees it {#store-first}

Maya's 8 is on both screens. Then the server dies, before it has saved the cells. After a restart the table says People is 10, and an edit two people saw is gone.

> Think first: The server is about to show Maya's 8 to Leo. What must be stored first, so that a crash can't take it back?

The edit itself. It's one short line, and the results can always be worked out again from the inputs.

So before the server does anything else, it appends the edit to a **write-ahead log**, a list that only grows. An entry says its number, who typed it, which cell, and what they typed.

{{figure: safe-first}}

The log is copied to three machines. An edit counts as stored once two of them have it. So if any one fails, another still has the edit.

| Option | Verdict |
|---|---|
| Send first, save after | Breaks: a crash in between loses an edit people have already seen |
| Save every changed cell, then send | Works at a cost: everyone waits while each result is written, and a big change writes millions |
| Append the edit to a log, then send, and save the cells behind | Our pick |

With the edit safe, the server now saves changed cells to the table in the background.

The cost is a short wait before others see an edit, about {{append_ms}} when the write is slow. Replies can get lost too, and then the editor sends its edit again. So each editor also counts its own edits, and the entry holds that count. When the same count comes twice from one editor, the server skips the second.

## Step 7: Keep both edits to one cell {#same-cell}

Bus shows 80. Maya types 128 and Leo types 112, at the same moment. The later one quietly replaces the other. Maya walks away sure that the sheet says 128.

{{figure: collision@last-wins}}

> Think first: Maya types 128 and Leo types 112 into the same cell at the same moment. What does the cell show, and what happens to the other value?

A cell can show only one value, and nobody can merge 128 and 112. The log already keeps both. What's missing is that the server doesn't notice they met.

So each edit now carries one more thing: the last edit number its editor had seen. And each cell keeps the number and the author of its last edit.

1. Both editors have seen edit 41, where Bus is 80.
2. Maya's 128 arrives first and becomes edit 42.
3. Leo's 112 arrives and says "I had seen 41". Bus last changed at 42, by someone else. So Leo never saw 128: the two edits met.
4. The server still takes his, as edit 43. Everyone sees Bus at 112, Total at 208 and Each pays at 26.

{{figure: collision@both-kept}}

The cell gets a note that both can see: Leo's 112 replaced Maya's 128. A button puts hers back, which is one more edit like any other.

Letting everyone type freely, and checking afterwards whether two edits met, is **optimistic concurrency**. It suits a sheet, where two people rarely type in one cell at once.

| Option | Verdict |
|---|---|
| Let the last one win, and say nothing | Breaks: Maya's 128 is off the sheet, and nobody knows |
| Lock the cell while someone types in it | Works at a cost: typing waits for a lock, and a sleeping laptop holds the cell until the lock runs out |
| Refuse the second edit | Works at a cost: nothing is overwritten, but Leo has to type his again |
| Keep both in the log, show the later one, and tell them | Our pick |

The cost is a number and an author on each cell, and a note to read. A coloured border shows who is in a cell, which makes these meetings rare.

## Step 8: Keep each edit on the row it was meant for {#row-ids}

Leo inserts a row for the hotel, between Bus and Food. At the same moment Maya changes Food, in B3, to `=B1*15`. Her edit arrives second.

By then, B3 is the hotel's row. So Hotel shows 120, Food keeps its old 96, and each person is asked for 41.

{{figure: row-insert@by-position}}

> Think first: Leo inserts a row above Food while Maya's change to B3 is on its way. How do we make sure her change still reaches Food?

B3 is a position, and positions move. So give each row and column a **stable id**, a name that never changes, and use positions only on screen. A row list says which id stands at each position.

Maya's editor now sends "the Food row, column B". Leo's insert is edit 44, and hers is edit 45. It lands on Food, wherever Food now stands. Total is 232, and each person pays 29.

{{figure: row-insert@by-id}}

Formulas are stored the same way. Food reads the People row. Total, typed as `=SUM(B2:B3)`, reads from the Bus row down to the Food row. Leo's new row stands between those two, so Total takes it in, and nothing stored for Total changes.

{{figure: row-list}}

The interval trees from step 4 hold ids too. They only ever ask which of two rows stands first, and the row list answers. An insert never changes that for two old rows. So it updates the row list, and nothing else.

Moving a row can change it, so a move also rewrites the ranges that start or end at that row, and their places in the trees.

On screen, ids are turned back into names. Total now reads `=SUM(B2:B4)`.

| Option | Verdict |
|---|---|
| Send B3 as it is | Breaks: it lands on the hotel's row |
| Shift each late edit past the row inserts it missed | Works at a cost: every kind of edit needs its rules, and everything below an insert must still be moved or rewritten |
| Name rows and columns by ids that never change | Our pick |

The cost is a lookup between position and id, in both directions. The list stays short, because rows made together are one entry, filled or not. A million rows are one line, until someone adds, deletes or moves one in the middle. So every editor can hold it.

If the row was deleted meanwhile, the edit stays in the log and its author is told.

## Step 9: Send only the part on screen {#on-screen}

Leo opens the Ledger. All its cells come to {{ledger_bytes}}, which takes {{ledger_load_s}} on his home line. His screen shows a tiny part of them.

> Think first: The Ledger takes {{ledger_load_s}} to download. What should Leo's editor ask for when he opens it?

Only what he can see. Cut the sheet into blocks of neighbouring rows and columns. His editor asks first for the blocks under his screen, then for their neighbours.

{{figure: blocks}}

Each block is taller and wider than a screen, so a screen lies across four at most. That's about {{first_load_bytes}}, which {{fig:load-size}} draws beside the whole sheet. Fetching a thing only when it's needed is **lazy loading**.

{{figure: load-size}}

The server remembers which blocks each editor holds. After an edit, it sends each editor the edit's number, and only the changed cells in those blocks.

An editor never works out a formula, so it never needs the cells a formula reads.

Compressing the whole sheet still takes many seconds, and a phone must hold it all. Sending exactly one screen goes too far the other way: every small scroll is a new request and a blank strip.

On a long jump, Leo sees empty cells for a moment, until the blocks arrive. A block belongs to rows, not positions. So an inserted row joins its neighbours' block, and a block that grows too big is cut in two.

## Step 10: Work out what people are looking at first {#long-ripple}

In the Ledger, {{rate_cells}} use one exchange rate. Leo changes it. Working them all out takes {{ripple_s}}.

Finish it all before answering, and nobody sees a result until then. Maya's next edit waits too.

> Think first: One edit reaches {{rate_cells}} and takes {{ripple_s}} to work out. What should people see in the meantime?

Marking a cell is much quicker than working it out. So use step 3's marks, and show them.

1. The server marks everything the edit reaches, in about {{mark_ms}}.
2. It sends each editor the new rate, and the marks for its blocks. A marked cell keeps its old number, in grey.
3. A calculator, a worker on the same server that only works out cells, runs in short slices. It takes the marked cells on anyone's screen first, and any marked cells they read.
4. Between slices, the server sends what is done, and takes in waiting edits.
5. The rest is worked out behind.

{{figure: marked-screen}}

Step 3's promise still holds: a cell with no mark is right, for everyone at the same edit number. Grey means "this number is old, and a new one is coming".

{{figure: ripple-wait}}

Is that fast enough for the cells on screen? Add up a slow case, for one converted amount on Maya's screen.

| Part of the wait | Time |
|---|---|
| Leo's edit travels to the server | {{slow_hop_ms}} |
| The log stores it | {{append_ms}} |
| Everything it reaches is marked | {{mark_ms}} |
| The first slice is worked out | {{slice_ms}} |
| The result travels to Maya | {{slow_hop_ms}} |
| In all | {{screen_ms}} |

That's inside the {{share_budget_ms}} we promised. It holds for a cell that waits on few marked cells, when no other long marking is running.

More cores help only where cells don't read each other. In a running balance, each row reads the one above it, all the way down.

Some cells can't come early. A grand total reads every converted amount, and the bottom of a running balance waits on every row above it. Both stay grey until nearly the end.

An edit that arrives during a long marking is stored, but it waits for the marking to end. That can take its results past half a second.

## Step 11: Give each open sheet one server {#one-home}

So far one server holds every open sheet. At peak there are {{open_sheets}}, and in memory they take {{open_memory}}. One server has {{server_memory}}.

> Think first: The open sheets need {{open_memory}} of memory and a server has {{server_memory}}. How do we share them out?

Split them by sheet. Each open sheet lives whole on one sheet server, which numbers its edits and works out its cells. Splitting data over servers like this is **sharding**.

| Option | Verdict |
|---|---|
| Any server takes any edit, with a shared database behind | Breaks: two servers would each number the same sheet's edits, and disagree |
| Split one sheet's cells over several servers | Works at a cost: a change would cross the network at almost every arrow |
| One server for each sheet, found through a directory | Our pick |

- A directory records which server holds which sheet. It gives a sheet to a server when the first person opens it.
- A gateway is a server that only holds the editors' connections. It asks the directory where a sheet is, and passes messages on.

{{figure: sheet-homes}}

So a sheet can move to another server without anyone's connection dropping.

We fill each server's memory to {{fill_share}}, which takes {{sheet_servers}}. The free room is there to take in a lost server's sheets.

Memory runs out first, not the processor. At peak there are {{peak_edits}} over all the sheets, so one server takes about {{server_edits}}. A usual edit reaches a few dozen cells, so that's a small part of one core's work. The rare huge change is held to a few of the server's cores, so it can't freeze the small sheets beside it.

A message now takes one more hop, a millisecond or two. A sheet can't grow past what one server holds, so we cap its cells. The directory keeps its records on several machines, as the log does. A change counts once most of them have it, so losing one loses nothing.

The big risk is still ahead: a sheet, its arrows and its marks all live in one machine's memory.

## Step 12: Bring a sheet back after a crash {#recover}

Since step 6, the server has saved changed cells to the table in the background. Now it dies halfway through a save. The table says Total is 232, beside Each pays at 26 from the edit before.

No input is lost, because the log has them all. But no result in the table can be trusted, as {{fig:half-saved}} shows.

{{figure: half-saved@cell-by-cell}}

> Think first: A sheet server dies with the sheet in its memory. What must be stored elsewhere to bring the same numbers back?

A copy that is whole. Every {{snapshot_every}}, and when the last person leaves, the server writes a **snapshot**: a full copy of the sheet as it stood at one edit number. For each cell it holds the input, the value and any mark. It also keeps what steps 6 and 7 check:

- each cell's last edit number and author, and any note still showing
- the last count from each editor

Without the first, an old edit that arrives after a crash replaces a newer one, and nobody is told. Without the second, an edit sent twice may be stored twice.

{{figure: half-saved@one-moment}}

People keep typing while it's written. So before the server changes a block it hasn't written yet, it sets a copy of that block aside.

Only the blocks that changed since the last snapshot are written, under new names. One last write then says "this snapshot, at this edit". A crash before that write leaves the old snapshot whole. Snapshots now do the job the cell table has had since step 1, so the table goes.

How does anyone notice the crash? The directory gives each server a lease, a hold it must keep renewing, of {{lease_s}}. When it runs out, the directory gives the server's sheets to others.

1. The new server loads the snapshot.
2. It draws the arrows again from the formulas.
3. It reads the later edits from the log. For each, it puts the input in, and brings the cell's last edit and the editor's count up to date.
4. It marks what they reach, and works it out as always.

{{figure: come-back}}

| Option | Verdict |
|---|---|
| Note the last edit saved, put the later ones back from the log, and work out every formula | Works at a cost: no result can be shown until a full pass is done, another {{full_recalc_s}} for the Ledger |
| Keep only the log, and replay it from the first edit | Works at a cost: an old sheet replays years of edits before it opens |
| A snapshot at one edit number, then the log after it | Our pick |

The snapshot's values are right for its edit, so nobody works them out again. The same copy makes an ordinary open quick.

The Ledger takes edits again in about {{ledger_back_s}}, and Trip in little more than the lease. Meanwhile people see their last numbers, with a "reconnecting" note. Their editors hold what they type.

When the sheet is back, each editor fetches its blocks, marks and row list again, then sends what it held. So an edit that was stored just before the crash, but never shown, reaches every screen.

The dead server held about {{server_sheets}}. The directory spreads them over all the others. Each loads when one of its editors asks again, after a short random wait, so they don't all come at once.

The log before a snapshot moves to cheap storage, as the sheet's history. And if the old server was only paused, the log refuses its writes. Go deeper shows how.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, one edit, end to end: Maya types 160 for Hotel.

{{figure: flow-edit}}

Second, Leo opens the Ledger.

{{figure: flow-open}}

Why hold that early edit back? Without arrows, the server can't tell which cells it reaches, so it couldn't mark them. Until the arrows are ready, the sheet stays whole at the snapshot's edit, and every number on it is right.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how big, how soon, what happens when two people meet |
| 12 | Steps 1 to 4: inputs and values, arrows, the order, ranges |
| 13 | Steps 5 to 8: one server decides, a stored edit, one cell, a moved row |
| 8 | Steps 9 and 10: blocks on screen, and a change that reaches millions |
| 7 | Steps 11 and 12: sharing the sheets out, and a crash |

Start with five cells on the board, and show the wrong 25.

Expect a push on one of these. Each is answered under Go deeper.

- Two formulas read each other. What do people see?
- What does `NOW()` show on two screens?
- Someone's line drops for five minutes. What happens to their typing?
- A total reads a million cells, and one changes. How much work is that?
- A server freezes, then wakes up. Can it do harm?
- Why not a CRDT?
- Someone pastes a million cells. What is stored?

What each level should show:

{{levels}}

## Recap {#recap}

We built one idea on five cells: mark, then work out in order. The rest is that idea with more people and more cells.

1. A cell keeps its input and its value.
2. Arrows find what a change reaches, and each cell waits for the cells it reads.
3. A range is one arrow, found through a tree.
4. One server numbers the edits, stores each one, and sends everyone the results.
5. Two edits to one cell are both kept, and both people are told.
6. Rows have ids, so an edit stays on the row it was meant for.
7. Editors hold a few blocks, and a long change does the screens first, with the rest in grey.
8. Each sheet has one server, and comes back from a whole copy and the log.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### When a line drops for a few minutes {#dropped-line}

Maya's train goes into a tunnel. Her editor shows that she's offline, and lets her keep typing. She sees what she types, with a sign that it hasn't been sent. The results on her screen stay as they were.

{{figure: back-online}}

The last edit she saw was 46. She types 144 for Hotel. Meanwhile Leo types 176 for the same cell, and his is edit 47.

When she's back, her editor fetches its blocks, their marks and the row list again. Then it sends her waiting edits in order, each with its count and the last edit she had seen when she typed it.

So step 7 catches the clash. Hers becomes edit 48, everyone sees 144, and the cell's note says it replaced Leo's 176. If an edit did get through before the line dropped, the server knows its count, and skips it.

After a few minutes, the editor stops taking typing, since a long absence would come back as a pile of notes. The same steps cover a gateway that dies: its editors connect to another one, and catch up.

### When formulas go in a circle {#circles}

Maya sets Bus to read Hotel. At the same moment, Leo sets Hotel to read Bus. Each edit is fine alone, and together they make a circle.

{{figure: circle}}

Step 3's rule finds it. To work out Bus, it first needs Hotel. To work out Hotel, it first needs Bus, which it is still working on. A cell that comes back to itself has no order.

So the cells in the circle show an error, and so does every cell that reads them, such as Total. The server works that out, so everyone sees the same error. Both edits stay in the log, and neither is refused. When someone changes either formula, the circle is gone and the numbers come back.

### NOW, RAND and data from outside {#clocks}

`NOW()` changes when no cell has. So does `RAND()`. No arrow says when to work out a **volatile function** like these.

The server decides these values once, for everyone. For a sheet that uses `NOW()`, it adds a refresh to the log, at most once a minute. The refresh is numbered like an edit, and carries the time and a seed for the random numbers.

Every formula uses the last refresh, even one typed since. The first `NOW()` or `RAND()` in a sheet brings a refresh with it.

A snapshot keeps the last time and seed too. So after a crash, a new server gets the same time and the same random numbers.

Data from outside, such as a stock price, is slow and can fail. So a separate worker fetches it, and the answer goes in as an edit. Until then the cell says it's loading. If the fetch fails, it keeps the last price, with a sign that it's old.

### Adding up a million cells for one change {#long-sums}

One arrow for each range keeps memory small. But when one cell changes, a total over a million cells still reads a million cells.

{{figure: block-sums}}

So cut the column into pieces, and keep a subtotal for each. These aren't step 9's blocks. When one cell changes, add up its piece again, then add up the subtotals.

With a thousand cells in a piece, a million cells have a thousand subtotals. That's about two thousand additions instead of a million.

Why not add the difference to the old total? Computers round decimals a little at each step. So after a day of differences, the total depends on the order the edits came in, and a server that rebuilt the sheet would show other last digits. Subtotals are always added up the same way, so every server agrees.

A formula with no such shortcut, such as a median, still reads its whole range.

### The other way: shifting positions {#shifting}

Step 8 set aside a common answer: keep positions, and fix each late edit when it arrives. Maya's edit says B3, and had seen edit 43. The server knows edit 44 added a row above Food. So it shifts hers to B4, and it lands on Food.

Shifting an edit past the ones it had not seen is **operational transformation**. It's right, and it's a good fit for letters in a text, where naming every letter would cost more than the letters.

In a sheet it needs a rule for each pair of kinds, such as an insert past a delete. It must also rewrite the formulas that name the cells below. With ids, an insert touches one list, and a late edit to a cell needs no rule.

Ids have their own cases. A formula that names a deleted row shows a reference error. A range whose last row is deleted ends on the row above it.

Sorting moves no rows. It writes the inputs into new places, as one edit with many cells. So a formula elsewhere that reads B3 still reads B3.

Another common answer is a **CRDT**, a kind of data whose copies can take edits in any order and still end up the same. It needs no server to order the edits, which suits days of work offline.

We need that server anyway, to work out the formulas once for everyone. And a CRDT would still pick one of 128 and 112 by a rule, so people would still need the note.

### Undoing your own edit {#undo}

Maya presses undo. She means her own last edit, not Leo's.

So undo is a new edit. It puts the old input back in the cells she changed, and it's numbered and stored like any other. If someone has typed in one of those cells since, undo leaves that cell alone and says so.

A paste is one edit with many cells. So one undo takes it all back.

A paste of a million cells is too big for one line in the log. So the server first stores the pasted cells in a file beside the snapshots, and the log entry names that file. Then it marks and shows them as in step 10.

To see an old version of the sheet, take the last snapshot before that moment, and put in the edits from the log up to it. Restoring it is one more edit, so even a restore can be undone.

### A server that wakes up too late {#paused-server}

A server can freeze for longer than its lease, then wake up with an edit in hand. By then the sheet has moved. The old server doesn't know it, and tries to append.

{{figure: late-writer}}

Each time a sheet changes hands, the directory gives the new holder a higher number. This is a **fencing token**: a store refuses any number lower than the highest it has seen.

The order matters. The new server first writes its number to the log, and only then reads the log to the end. After that write, the log refuses the old server's edits, so nothing can slip in unread.

The old server is told no, and drops the sheet. Maya's editor heard no answer for that edit, so it sends it again, this time to the new server. The write that names a new snapshot checks the same number.

The old server may also have results still to send. So every message to a gateway carries the number, and a gateway drops one that's lower than the highest it has seen for that sheet. An editor fetches its blocks again when the sheet moves, so any old result that got through first is replaced.
