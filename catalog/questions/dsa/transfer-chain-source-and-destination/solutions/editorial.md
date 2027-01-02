## Compare the senders with the receivers

The transfers come in any order, so a place in the list says nothing about a place in the chain. We need a sign that marks the start and the end wherever their transfers are listed.

Look at one account in the middle of the chain. One transfer brings it money, and the next one takes the money on. So it is a receiver once and a sender once. The start is only a sender, because no transfer comes before it. The end is only a receiver, because no transfer comes after it.

The simplest way to use this is to search. Take each sender and read all the receivers. If it isn't among them, it is the start. Then do the same for each receiver against the senders. With `n` transfers that is up to `n × n` comparisons each way. At 100,000 transfers it is about 10 billion, which is far too slow.

Every one of those searches reads the same accounts again. So read the transfers once and keep two sets:

1. Put each transfer's sender in `senders` and its receiver in `receivers`.
2. Look up each sender in `receivers`. The one that is missing is the start.
3. Look up each receiver in `senders`. The one that is missing is the end.

A hash set finds a value directly, without reading through the others. Each long search becomes one lookup.

The picture below runs this on three transfers listed out of order. It places the accounts in chain order, which the code never knows. Watch the white places that are left once every transfer has been read.

<figure data-figure="two-sets"></figure>

### Why it is correct

No account repeats in the chain, so each middle account is in both sets and is ruled out twice. The start is missing from `receivers`, and no other sender is. The end is missing from `senders`, and no other receiver is. So each pass finds exactly one account.

The sets must be full before the first lookup. In the picture, 5 is not in `receivers` after the first transfer. The transfer that brings it money just hasn't been read yet.

A single transfer such as `[[10, 20]]` needs no special case. Its sender is missing from `receivers`, and its receiver is missing from `senders`.

### Trusting the order of the list

It is tempting to return the first account listed and the last one listed. That works on all three examples, because they happen to be in chain order. It fails on `input-order-trap`, which the picture below shows.

<figure data-figure="listed-order"></figure>

### Cost

Reading `n` transfers adds at most `n` accounts to each set. Then there is one lookup for each account in a set. With a hash set each of these takes constant time on average, so the whole run is O(n) time. The two sets hold up to `n` accounts each, which is O(n) space.

The C++ version uses `std::set`, which keeps its values sorted. Each of its lookups takes about log n steps, so that version is O(n log n). `std::unordered_set` is C++'s hash set.
