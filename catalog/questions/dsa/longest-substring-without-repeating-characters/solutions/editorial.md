## Check every substring

Try every piece of the string. A piece runs from one start to one end. Test each piece for a repeat, and keep the longest piece that has none. The picture below checks one piece from end to end.

<figure data-figure="piece"></figure>

Each piece is easy to check, so this is correct. But a string of n characters has about half of n squared pieces, and each check reads its piece again. That is O(n³) time, far too slow for 50,000 characters. The next method reuses the work of one start for the next.

## Extend from each start

Start at each position, and walk right while the next character is new. Stop at the first repeat, and keep the longest walk. A walk for ASCII text stops after at most 95 characters, so each walk is short.

<figure data-figure="walks"></figure>

The picture shows the walk from the first character, then the walk from the second. The second walk runs over the characters the first one already saw. The time is O(n × k), where k is at most 95 for ASCII text. The next method never walks the same character twice.

## Slide a window

Keep a window with a `left` edge and a `right` edge. Inside the window no character repeats. Also keep the last place of each character. Move `right` one step at a time. When the new character repeats one inside the window, move `left` just past the old copy.

<figure data-figure="window"></figure>

The picture steps through the first example. The bracket is the window, and the table holds each character's last place. An old copy behind `left` is already outside the window, so it changes nothing. This is the check that matters: `left` only moves forward. A common slip moves it back to an old copy that is already behind it.

On `abba`, the second `a` finds an old copy behind the window. Jumping back to that copy makes the window hold `bba`, which has a repeat in it. So the answer comes out too long.

Each edge only moves forward, so each character is passed once by each edge. The time is O(n). The table of last places holds one entry for each distinct character, so the space is O(k), at most 95 for ASCII text.
