## Spread the smallest label

Two cities can share a province without a direct link. In the question's picture, row 0 of the matrix shows city 5 but not city 3. City 3 is one link further on. So no single row tells you a whole province.

One way round this is to let the links pass news along. Give every city a label, its own number at first. Then go over every linked pair, and whenever one city's label is smaller, the other takes it. One pass over all the pairs is a sweep. Repeat the sweeps until one changes nothing.

By then, linked cities agree, so a whole province shares one label. A label only moves along links, so two provinces never share one. The answer is the number of different labels.

The picture below runs this on the fourth example. Watch city 3: it is right only after the second sweep.

<figure data-figure="spread"></figure>

Each sweep reads all `n²` entries of the matrix. In a long chain, the smallest label may move only one link per sweep, so there can be `n` sweeps. That is O(n³) time, and O(n) space for the labels. We read the same rows again and again, only to wait for news.

## Walk from each unmarked city

Don't wait for a label to arrive. Go and get the whole province at once.

No link leaves a province. So a walk that starts in one city and follows every link reaches all of that province and nothing else. If we mark the cities it reaches, each province needs exactly one walk.

Go through the cities in order. A city with a mark is in a province we have counted, so skip it. A city with no mark is in a new one: add one to the count, then mark everything it can reach.

The picture below runs this, one city at a time. Watch cities 3 to 6: their provinces are already marked, so the count stays put.

<figure data-figure="scan"></figure>

To mark a province, keep a stack of cities still to read: those that are marked, but whose rows we have not looked at. Take one off and read its row. Mark every linked city that has no mark, and put it on the stack. The code calls these cities `found`. When the stack is empty, the province is whole. This walk is called depth-first search.

The picture below follows the stack through all three provinces. Watch city 3 join because of row 5, not row 0.

<figure data-figure="walk"></figure>

### Why each province is counted once

In each province, the scan comes to one city before all the others. Nothing has marked it, because walks from other provinces can't get in. So it adds one. Its walk then marks the rest of the province, so none of those cities adds again.

The near-miss is to mark only the cities linked directly to the start. On `loop-of-five`, five cities in a ring, city 0 marks 1 and 4 but not 2. City 2 is then counted as a second province: it returns 2, but the answer is 1.

Two shortcuts fail as well. Counting different rows gives 3 on `chain-of-three`, though all three cities are one province. Taking `n` minus the number of links gives 0 on `full-triangle`, because the third link joins nothing new.

### Cost

Each city goes on the stack once, so each row of the matrix is read once. That is `n` rows of `n` entries: O(n²) time. The marks and the stack hold at most `n` cities each, so the space is O(n).
