## Check each range in turn

A card number can have 19 digits, but only the first few name the issuer. The catch is that the ranges disagree on how many. Lynx needs one digit and Fenwick needs four.

One way is to list every opening that names an issuer: `4`, `51`, `52`, and so on. Then check whether the number starts with any of them. That works, but Fenwick alone adds 100 entries, from `6000` to `6099`. The whole list has 114.

A range needs only its two ends. Read as many first digits as the range uses, turn them into an integer, and compare it with those ends.

So take the ranges from the shortest reading to the longest. Return the first issuer that matches. This is prefix matching: testing how a string starts.

The picture below runs this on `30517482`. Watch the rows disappear. Each new digit settles every range that needs that many.

<figure data-figure="walk"></figure>

Three digits are enough here. The other five are never read.

### When the number is too short

A string can end before a range has the digits it needs. The rule says such a number doesn't match, so check the length before reading.

It is tempting to shorten the Fenwick test to "starts with 60". With four digits or more, that means the same thing. The picture below runs that shortcut on `600`. Look at the Fenwick row at the last step.

<figure data-figure="too-short"></figure>

The correct code finds only three digits, skips Fenwick and returns `Unknown`.

### Both ends count

A range such as 300 to 305 includes 305. The picture below runs a version that tests `three < 305`, on a longer number that starts with 305.

<figure data-figure="end-left-out"></figure>

One missing `=` turns Quill into `Unknown`. Test both ends of every range, and the numbers just outside them.

### Why it's correct

Every range is tested by its own rule, on exactly the digits it needs. A range is skipped only when the number is too short to match it. So if we reach the end, no range matches and `Unknown` is right.

No number matches two issuers. The first match is therefore the only one, and the order of the tests can't change the answer.

### Cost

There are five issuers, and we read at most four digits. A longer number adds no work. That is O(1) time, and four small integers take O(1) space.
