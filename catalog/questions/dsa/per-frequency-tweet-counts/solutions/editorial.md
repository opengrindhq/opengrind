## Scan every post for every chunk

One query can ask for many counts at once, one for each chunk. Any post recorded so far could belong to any of them.

The simplest way is to keep every post as it comes, a name with a time. For each chunk, read all of them. Count the ones with the right name and a time inside the chunk.

The picture below runs the query of the fourth example. Each row is a chunk and each column a post. Watch the boxes fill: every chunk reads the whole list again.

<figure data-figure="scan"></figure>

It is correct, but seven posts and four chunks already take 28 reads, and only four of them count. A period can hold 1,667 minute chunks. With `c` chunks and `p` posts, a query takes O(c × p) time. After 5,000 posts, one long query makes about 8.3 million reads. The posts take O(p) space.

## Sorted times per name, counted with binary search

The scan can't skip anything, because the posts lie in the order they came. If a name's times are in order, the posts of one chunk sit side by side. Then we only need the two places where that stretch begins and ends.

So keep a hash map from each name to its own list of times. Posts can arrive in any time order, so a new time can't just go at the end. Put it before the first time that is not earlier. The picture below records the seven posts. Watch the last one: the list already holds 110, and both must stay.

<figure data-figure="keep-order"></figure>

Now each chunk needs two positions in the list:

- `first` is the first time in the chunk or later.
- `after` is the first time past the end of the chunk.

Everything from `first` up to `after` is in the chunk, so the count is `after - first`. In the picture below, watch the two arrows. They meet when the chunk is empty.

<figure data-figure="stretches"></figure>

Neither place needs a walk along the list. Look at the middle time: if it is too early, the place is to its right, and otherwise it is there or to its left. Each look drops half of what is left. This is binary search. It also finds the place for a new post.

### Why it is correct

Every time before `first` is earlier than the chunk. Every time from `after` on is later than it. So the times between them are exactly the ones inside. Equal times are separate entries, so each post counts once.

The common slip is at the last chunk. Give it its full length and it runs past the end time. The red part of the last step shows this: 260 would be counted too. The test `last-chunk-stops-at-end` catches it, with a post at 45 and a period from 0 to 30. The answer is 0, and the slip returns 1.

### Cost

Each chunk makes two searches, so a query takes O(c × log p) time. For 5,000 times, one search is at most 13 looks. Recording a post finds its place in O(log p). But the later times must then move over, so a post costs O(p) at worst. That move is one quick block copy, and with at most 10,000 calls it stays small. The space is O(p).
