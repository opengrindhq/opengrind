## Scan the list for each name

One record feeds several names, and one name collects visits from several records. So the totals build up a little at a time, and every new count must reach the right one.

First, which names does a record feed? Cut the domain after each dot and keep everything to the right. `mail.shop.com` gives `mail.shop.com`, `shop.com` and `com`. That is one name for each part, so two or three for each record.

Next, find each name's total. The simplest way is to keep a list of the names so far, with their totals. Read it from the left until the name turns up, then add the record's count. If it never turns up, the name is new, so it joins the end.

The picture below runs this on `5 mail.shop.com`, `2 shop.com` and `3 news.com`. Watch how much of the list is orange: those names were read only to reach the green one.

<figure data-figure="scan-names"></figure>

This is correct, because each name has exactly one place in the list. But it repeats work. The list is read again for every name of every record.

With `n` records there are at most `3n` names, so there are up to `3n` scans over up to `3n` names. Comparing two names can take `L` steps, where `L` is the length of the longest record. That is O(n² × L) time and O(n × L) space for the names. With 100 records it still runs quickly. With a million it would not.

## Tally each trailing name in a hash map

The scan reads other names only to find where one total is kept. A hash map, which stores a value under a key, skips that. Use the name as the key and its total as the value. One lookup then goes straight to the total.

The records are cut in the same way as before. The picture below runs the same records. Now each step touches a single entry, however many the map holds.

<figure data-figure="one-lookup"></figure>

### Why it's correct

Each record adds its count once to every name that ends its domain, and to nothing else. So when the records run out, each total holds exactly the visits that belong to that name. The order of the records doesn't matter, because adding gives the same sum in any order.

The trap is to store the count instead of adding it. On `2 alpha.com` and `3 beta.com`, that leaves `com` with 3. The answer is 5, because both records end in `com`. A new name starts at 0, so the same line of code, old total plus count, serves new names and old ones.

Cut only at the dots. Matching a name anywhere inside a domain is wrong: `kk` is part of `kk.mm`, but it doesn't end it. A visit to `kk.mm` counts for `mm`, never for `kk`.

### Cost

Each record gives at most three names of at most `L` letters. Cutting and looking them up takes O(L) steps on average, so all `n` records take O(n × L) time. The map holds at most `3n` names, so the space is O(n × L).
