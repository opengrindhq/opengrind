## Check every substring

What's hard here: the string has a huge number of pieces, and you don't know which is longest. The direct answer is to try them all.

Take every start and every end. Cut out that piece and check it for a repeated character. Keep the longest piece that passes. Nothing is skipped, so the answer is correct.

The picture below does this on the first example. The grid has a cell for every piece: its row is the start, its column the end. Each step checks one whole row. `dvd` and the pieces after it hold two `d`s, so they fail and are crossed out. A new longest piece turns green.

<figure data-figure="pieces"></figure>

There are about n²/2 pieces, and checking one costs up to n. That is O(n³) time and O(n) space. With 50,000 characters there are over a billion pieces, which is far too slow.

The waste is in the first row. A piece with a repeat stays broken however far you stretch it. So once `dvd` fails, the longer pieces from that start need no check.

## Extend from each start

Fix a start and walk right, remembering the characters you pass. Stop at the first character you already hold. No longer piece from this start can be valid, so move to the next start.

The picture below walks the same grid, one row a step. The first walk meets a second `d`, and the rest of its row is crossed out with no check.

<figure data-figure="walks"></figure>

A walk holds different characters only, so it never passes k of them. Here k counts the different characters, at most 95 for ASCII text. That gives O(n·k) time and O(k) space.

It is fast enough, but it repeats work. The second walk already passed `d`, `f` and `z` together. The last three walks only read them again, and each comes out shorter.

## Slide a window with last positions

The insight: when a repeat appears, only the old copy and what's before it must go. The rest of the run is still free of repeats, so keep it.

Keep a window from `left` to `right` with no repeats inside. Also keep a table of where each character was last seen. Move `right` one character at a time.

If the new character was last seen inside the window, move `left` just past that copy. Then record the new position, and measure the window. This technique is called a sliding window.

In the picture below, the window is blue, in the string and in the grid. Each step now settles a whole column: every piece with the same end. Watch the second `d` arrive. The table says the first one is at 0, so every piece that holds both is crossed out. `left` jumps past the first `d`, and `v` stays in the window.

<figure data-figure="window"></figure>

It is correct because `left` is always as far back as it can be for this `right`. An earlier start holds a repeat, so it is crossed out. A later start gives a shorter piece, in grey. So the longest piece for every end gets measured, and one of those is the answer.

### The trap: an old copy behind the window

The table still remembers characters that have left the window. The picture below runs the same code on the second example, `a b a`, where the two spaces repeat.

At the last step, the table points to the first `a`. The second space has already pushed `left` past it.

<figure data-figure="behind"></figure>

That old copy is behind `left`, so `left` stays put. Jump past it anyway and `left` is dragged back, to the red piece. That piece was crossed out already, because it holds both spaces. The same slip on `abba` takes both `b`s in: it returns 3, but the answer is 2.

So move `left` only if the old copy is at `left` or later. Then `left` never moves back.

`right` visits each character once, and `left` only moves forward. Each step does one lookup and one write, so the time is O(n). The table holds one entry per different character, so the space is O(k).
