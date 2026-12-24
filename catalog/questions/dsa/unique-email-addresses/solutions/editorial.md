## Rewrite each address, then count distinct results

Two addresses can look different and still reach the same mailbox. So counting the different strings in the list gives too many.

One way is to compare every address with every other, and ask of each pair whether the rules make them equal. That is fiddly, and it handles each address again for every pair it is in.

The rules offer something simpler. Which mailbox an address reaches depends on that address alone, not on the others. So write each address the way its mailbox is spelled, once:

1. Split it at the `@` into the local name and the domain.
2. Cut the local name at the first plus sign.
3. Drop the dots from what is left.
4. Put the `@` and the unchanged domain back.

Now two addresses reach the same mailbox exactly when their rewritten forms are the same string. Put each form in a set, a collection that keeps one copy of each item. Its size is the answer.

The picture below runs this on the fourth example. Watch the set: it grows only when a rewritten address is new.

<figure data-figure="rewrite"></figure>

The second address repeats a mailbox the set already has. The third has the same local name at another domain, so it is a different mailbox. The last looks close, but `jo` has one letter fewer than `joe`, so it is different too.

### Why it is correct

The rewrite removes only what the rules ignore, so it never changes where the mail goes. It removes all of it, so no two spellings of one mailbox stay different. The set therefore holds one entry for each mailbox.

### Two ways to rewrite wrongly

It is tempting to drop every dot in the address, before splitting it. But the dot rule is for the local name only. The picture below tries it on two addresses whose domains differ only in where the dot sits.

<figure data-figure="domain-dots"></figure>

Two mailboxes became one. Split first, and leave the domain alone.

The other mistake is about which plus sign to cut at. A local name may hold several. The next picture cuts at the last one.

<figure data-figure="last-plus"></figure>

Everything after the first plus sign is ignored, and that includes any later plus sign. So `m+a+b` is just `m`.

The order of the two rules doesn't matter. A dot after the plus sign goes either way.

### Cost

Say there are `n` addresses of up to `L` characters. Each address is read a fixed number of times, and adding its form to the set reads it once more. That is O(n × L) time on average. The set may hold every rewritten address, so it takes O(n × L) space.

A set that finds an item by a number worked out from it, as these do, is called a hash set.
