## Check every substring

What's hard here: the string has a huge number of pieces, and you don't know which is longest. The direct answer is to try them all.

Take every start and every end. Cut out that piece and check it for a repeated character. Keep the longest piece that passes. Nothing is skipped, so the answer is correct.

The picture below shows two pieces of the first example. One fails on its second `d`, and one passes.

<figure data-figure="pieces"></figure>

There are about n²/2 pieces, and checking one costs up to n. That is O(n³) time and O(n) space. With 50,000 characters there are over a billion pieces, which is far too slow.

The waste is that a piece with a repeat stays broken however far you stretch it. So longer pieces from that start need no check.

## Extend from each start

Fix a start and walk right, remembering the characters you pass. Stop at the first character you already hold. No longer piece from this start can be valid, so move to the next start.

The picture below shows the first three walks on the first example. The third one only rereads old characters.

<figure data-figure="walks"></figure>

A walk holds different characters only, so it never passes k of them. Here k counts the different characters, at most 95 for ASCII text. That gives O(n·k) time and O(k) space.

It is fast enough, but it repeats work. The second walk already checked `d`, `f` and `z` together.

## Slide a window with last positions

The insight: when a repeat appears, only the old copy and what's before it must go. The rest of the run is still free of repeats, so keep it.

Keep a window from `left` to `right` with no repeats inside. Also keep a table of where each character was last seen. Move `right` one character at a time.

If the new character was last seen inside the window, move `left` just past that copy. Then record the new position, and measure the window. This technique is called a sliding window.

In the picture below, watch the second `d` arrive. `left` jumps past the first `d`, which gets crossed out. `v` stays in the window.

<figure data-figure="window"></figure>

It is correct because `left` is always as far back as it can be for this `right`. So the longest window ending at every position gets measured.

### The trap: an old copy behind the window

The table still remembers characters that have left the window. Take `abba`. At the last `a`, the table points to the first `a`.

The picture below shows the two choices at that moment.

<figure data-figure="behind"></figure>

That old copy is already behind `left`, so `left` should stay put. Jump to it anyway and `left` is dragged back, taking both `b`s in. You would return 3, but the answer is 2.

So move `left` only if the old copy is at `left` or later. Then `left` never moves back.

`right` visits each character once, and `left` only moves forward. Each step does one lookup and one write, so the time is O(n). The table holds one entry per different character, so the space is O(k).
