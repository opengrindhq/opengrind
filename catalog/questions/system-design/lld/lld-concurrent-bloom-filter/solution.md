## The question {#question}

A sign-up page asks whether a user name is taken. Asking the database each time is slow, so a Bloom filter sits in front of it. If the filter says the name was never added, the page skips the database. Many people sign up at once, on many threads: a thread is one line of work running beside others in the same program.

The filter promises that a name that was added is always found. It may be wrong the other way, with a false alarm: a maybe for a name nobody has.

{{figure: sign-up}}

{{fig:sign-up}} shows where the filter sits. Look at its two answers: only a maybe costs a trip to the database.

The real page will hold about a hundred thousand names. To follow it by hand, think of the filter as a row of 16 small switches, numbered 0 to 15. We call each one a position. Each holds one bit, a value that is either clear (0, off) or set (1, on).

At the start every bit is clear. Ann and Bo already have accounts (user names ann and bo). Dan asks for dan. Then Cy and Lee sign up at the same moment, on two threads, T1 and T2.

Here's one problem to keep in mind. Positions are stored eight to a word, a small group of bits read and written together. Cy's name and Lee's both need bits in word 1, which holds 32; step 3 shows why. Both threads read it before either writes.

{{figure: two-threads}}

{{fig:two-threads}} shows the moment. Look at the two writes: each thread has read 32. If each writes back what it read with its own bits, is cy still found? Step 5 answers it.

Your code is checked by a fixed set of tests. Each is a short program that calls the methods of one class, BloomFilter, one call at a time, and compares each answer with the expected one. The reference is our own working solution, in Java and Python.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What does a check answer, and can it be wrong? | No means surely never added, so the page may call it free. Yes means maybe, and the page asks the database. A name added always gets a yes. |
| How big is the filter, and what if the sizes make no sense? | 1 to 1000000 positions and 1 to 32 hashes, the positions each name sets (step 2), fixed when it is made. A size outside is moved to the nearest end. |
| Which positions does a name use? | A fixed rule: two running sums over the character codes give a start and a step. Names are plain English letters and digits, and case matters. The empty string is not a name. |
| Do we keep the names, or survive a restart? | Only the bits, in memory. The size is fixed. |
| How do threads show up in a call? | A thread is a name on the call. An add may be split into begin_add and finish_add, so a test can put another thread's call between them. Checks see only finished adds. |
| Can the way positions are chosen change? | There are two rules, polynomial, the default, and sum, chosen by name in lower case only. A switch works only while no bit is set and no add is pending. |

These are the calls the tests make, written the Python way; Java spells them in camelCase, such as beginAdd. Each is explained at its step.

| Call | Takes | Returns; when refused |
|---|---|---|
| new BloomFilter | bits, hashes | the filter, with sizes moved into range; never refused |
| add | item | true if a position went from clear to set; false if none did, or for the empty string |
| might_contain | item | true if every position is set; false if any is clear, or for the empty string |
| bits_set | nothing | how many positions are set, each once |
| begin_add | thread, item | true, having set nothing; false if the thread has an add pending or the item is empty |
| finish_add | thread | how many positions it newly set, which may be 0; -1 if nothing is pending |
| retries | nothing | how often a finishing add found a word changed since its begin, still needing a bit there |
| false_alarm_ppm | nothing | the expected false alarms in parts per million |
| suggest_hashes | bits, items | a hash count from 1 to 32; 0 if either is below 1 |
| set_hashing | name | true if it switched; false for any other name than polynomial or sum, a bit set, or an add pending |

A refused call changes nothing and never raises an error. Everything is whole numbers, rounded down at each step. There is no clock, no chance and no language's own string hash, so Java and Python agree to the digit.

We leave out the database behind the filter. Removing a name, joining two filters, growing a full one and a restart are in Go deeper. The tested code has no real threads, and none of the tools threads use to take turns; step 10 shows them as code to read.

## Step 1: Keep a row of bits, not the names {#bit-row}

Dan asks for the name dan. The page wants to skip the database when the answer is surely free, and the filter must never call a taken name free.

> Think first: The page must never call a taken name free. What can the filter keep that answers that, without keeping the names?

| Option | Verdict |
|---|---|
| A set of the names themselves | Works at a cost: never wrong, but user0 to user99999, a hundred thousand names, are 888890 characters before any overhead, where the real page's million bits are 125000 bytes |
| A row of bits, one position a name | Our pick |

So don't keep the names. Keep a row of bits, all clear at the start. Turn each name into one position with a hash: a fixed rule that turns a name into a number, the same every time. The page's add sets the bit at the name's position.

A check reads that bit. A clear bit is the filter's no: surely never added, so the page skips the database. A set bit is its yes, a maybe, and the page asks. A bit never goes back to clear, so a name that was added always gets a maybe.

For now the rule is one running sum over the name's character codes: a is 97, n 110, b 98, o 111. Start at 0. For each code, multiply by 31 and add the code. For ann: 0 x 31 + 97 = 97; 97 x 31 + 110 = 3117; 3117 x 31 + 110 = 96737.

The position is the remainder after dividing by 16, the size: what is left once every whole 16 is taken out. 16 x 6046 = 96736, so ann's remainder is 1. For bo: 98, then 98 x 31 + 111 = 3149, remainder 13. Each step also keeps the remainder after 1000000007, which only stops the number growing too large.

| Name | Sum | Remainder after 16 |
|---|---|---|
| ann | 96737 | 1 |
| bo | 3149 | 13 |
| cy | 3190 | 6 |
| dan | 99217 | 1 |

{{figure: sign-up-row}}

{{fig:sign-up-row}} follows a filter of 16 positions and one position a name. Look at the last strip: cy and dan get different answers, from one bit each.

add ann returns true, and so does add bo: 2 bits are set. add ann again returns false, since nothing new was set. cy is at 6, which is clear, so cy is surely free.

dan is at 1, which Ann set: maybe, and the database says free. That is a false alarm, which interviews call a **false positive**: a maybe for a name that was never added.

The page's add is a method of one class, Filter, which keeps the two sizes; the bits live in a BitStore. Filter's add says how many bits it newly set, and the page's add is true when that count is above 0. Step 4 adds the thin class the tests call.

Sizes outside the range are moved to the nearest end, so a filter made with 0 positions and 0 hashes has 1 of each.

{{figure: map@bit-row}}

The cost: every maybe costs a database lookup, and with one position a name, one shared position makes a false alarm.

## Step 2: Give each name two positions from one rule {#positions}

Dan got a maybe because his one position, 1, was Ann's. With one position a name, a single collision makes a false alarm.

> Think first: Dan's single position collided with Ann's. What should change so a false alarm needs more than one collision?

Give each name as many positions as the filter's hash count, and say maybe only if every one is set. The hash count is how many positions each name gets; here 2.

| Option | Verdict |
|---|---|
| A separate hash function for each position | Works at a cost: a pass over the name for each position, and more rules to keep the same in two languages |
| The language's own hash of the string | Breaks: Python's changes from run to run, and Java's differs, so no test could name the positions |
| Two running sums give a start and a step | Our pick |

One pass over the name gives two running sums. The first is step 1's, and it is the start. The second starts at 0; for each code, multiply by 131, add the code, and keep the remainder after 998244353. The step is that sum plus 1.

Position i is start + i x step, then the remainder after dividing by 16, for i = 0, 1, and on up to the hash count minus 1. For ann: start 96737, second sum 1679137, step 1679138. Their remainders after 16 are 1 and 2, so ann's positions are 1 and 3. That's **double hashing**: two sums over the name, a start and a step, standing in for many hash functions.

{{code: Polynomial}}

The rule lives in one class, Polynomial, which both the page's add and the check ask, so they can't drift apart. Filter keeps it in a field named strategy; step 8 says why.

{{code: Filter.mightContain}}

From here on the running filter has 16 positions and two a name.

{{figure: two-positions}}

{{fig:two-positions}} runs the names in order, a row a call. Look at bo's row: position 3 is shared with ann, yet the add is true.

ann is at 1 and 3, and its add sets 2 bits. bo is at 13 and 3, and its add returns true with 3 bits set, since 13 went from clear to set. dan is at 1 and 7, and 7 is clear: dan is now surely free.

Two positions of one name may be the same: on a filter of its own, ben is at 11 twice, and its add sets one bit. So add says true if any position went from clear to set, and bits_set counts each set position once.

{{figure: map@positions}}

The cost: each name sets up to two bits, so the row fills faster. Step 7 weighs that.

## Step 3: Pack eight positions into a word {#words}

Memory isn't a row of loose bits. It is read and written a word at a time, here eight positions, so setting one bit changes a whole word.

> Think first: Position 9 is wanted. Which word holds it, and what is the mask?

Position p is bit p mod 8 of word p div 8: mod is the remainder after dividing, and div the whole part. So position 9 is bit 1 of word 1. Bit k of a word is worth 2 to the power k, and a word's value is the sum of its set bits.

> Know first: or keeps a bit set in either word. 10 is 2 + 8, bits 1 and 3, and 64 is bit 6, so 10 or 64 holds bits 1, 3 and 6: 74. and keeps only bits set in both: 74 and 64 is 64. Setting bits is word or mask; checking is (word and mask) equals mask.

A **bitmask** is a word with only the wanted bits set: position 9's is 2. To check a position, BitStore reads its word and tests its bit. To set bits, it reads the word, ors the mask in and writes the word back.

{{code: BitStore.get}}

{{code: BitStore.has}}

{{code: BitStore.countSet}}

Counting adds up the set bits of every word. Only BitStore touches a word.

{{figure: words}}

{{fig:words}} shows the running filter's two words after Ann and Bo. Look at word 1: cy and lee share no position, yet both need it.

Word 0 is 10. Word 1 is 32, bit 5, which is position 13. Cy needs word 0 with mask 64, for position 6, and word 1 with mask 2, for position 9. Lee needs word 1 with mask 48, for positions 12 and 13.

The tests use eight bits to a word, so a test can read a word as a number from 0 to 255. A real filter would pack 64 positions into a Java long; the rule is the same.

{{figure: map@words}}

The cost: none in room. But names that share no position can still share a word, and Cy's and Lee's adds must both write word 1.

## Step 4: Split an add into a plan and its finish {#plan}

To see Cy's and Lee's adds overlap, a test must put T2's read between T1's read and T1's write. The tests call one method at a time, so add can't be paused halfway.

> Think first: The tests make one call at a time. How can a test put T2's read between T1's read and T1's write?

A thread is a name on the call. begin_add works out the item's masks by word and reads each of those words now. It keeps both as a plan, a Pending, under the thread's name. finish_add applies the plan.

{{code: Pending}}

Pending holds two maps, lookups from a word's number: masks to the bits the item needs there, seen to what the word held at the begin.

{{code: Filter.plan}}

{{code: Filter.begin}}

begin_add sets nothing, so a pending add is invisible to checks and counts. A thread has one add pending at a time; many threads may each have one. So a test is a script of who does what, in order: an **interleaving**, one order in which two threads' steps happen.

| Option | Verdict |
|---|---|
| Set each bit in begin_add, as soon as its position is known | Breaks: a check would see half of cy before its add finished |
| Let a thread begin a second add before finishing the first | Breaks: we were told a thread has one add pending |
| Plan at the begin, and set nothing until the finish | Our pick |

The tests call a thin class, BloomFilter, which passes each call to Filter and holds no rule. Its add turns Filter's count into true or false, and its finish_add returns the count.

{{code: BloomFilter.add}}

{{code: BloomFilter.beginAdd}}

might_contain, bits_set and retries pass straight through.

{{figure: plans}}

{{fig:plans}} runs the calls on the running filter, from Ann and Bo's words of step 3, 10 and 32. Look at the last column: it stays at 3.

begin_add t1 cy returns true, with word 0 mask 64 and word 1 mask 2; it read 10 and 32. might_contain cy is still false. begin_add t1 lee returns false. begin_add t2 lee returns true, with mask 48, read as 32.

The empty name is refused, and finish_add for a thread called ghost returns -1.

{{figure: map@plan}}

The cost: the filter keeps a map of plans by thread name. And both plans read word 1 as 32.

## Step 5: Or the bits into the word as it is now {#or-now}

T1 finishes cy, then T2 finishes lee. Suppose each writes back the word it read with its own bits: T2 writes 32 or 48, which is 48, since 48 already holds bit 5. Position 9 is clear.

> Think first: Both adds read word 1 as 32. What must T2's finish write so that Cy's bit survives?

We ran that on the reference with one line changed; no test holds it.

{{figure: two-writes}}

{{fig:two-writes}} follows word 1 through the two finishes. Look at the last row: Bo's bit and Lee's survive, and Cy's is gone.

The words end as 74 and 48, bits_set says 5, and might_contain cy says false: cy looks free. In the other order the words end as 74 and 34, and lee is lost. That's a **lost update**: two threads read the same value, and the second write replaces the first.

| Option | Verdict |
|---|---|
| Write back the word as it was read, with the new bits | Breaks: T2 writes 48 over 34, and cy's position 9 is lost |
| Refuse a finish whose word changed, and start the whole add again | Works at a cost: nothing is lost, but every clash costs a whole new add |
| Or the mask into the word as it is now | Our pick |

A finish ors its mask into the word as it is now, never into the value it read. Setting a bit only ever turns clear into set, so or-ing into the current word can't undo another thread's bit.

The read from begin_add has one use left: it decides whether a word counts a retry. In a real filter a retry is a write refused because the word had changed, then tried again (step 10); here the count just goes up.

| The word now | The finish | Retry | For example |
|---|---|---|---|
| already holds every bit of the mask | changes nothing, returns 0 | none | the second of two adds of cy |
| lacks a bit, and equals what begin_add read | ors the mask in | none | T1's word 1: read 32, now 32 |
| lacks a bit, and differs from what begin_add read | ors the mask in | one | T2's word 1: read 32, now 34, needs 48 |

{{code: BitStore.setBits}}

{{code: BitStore.retries}}

Filter's finish takes the thread's plan out and applies it, word by word from the lowest. A plain add plans and applies at once, so it never counts a retry.

{{code: Filter.applyPlan}}

{{code: Filter.finish}}

{{code: Filter.add}}

{{code: BloomFilter.finishAdd}}

{{figure: two-ors}}

{{fig:two-ors}} runs the same two finishes on the reference. Look at the retries column: T2's finish found word 1 changed.

finish_add t1 returns 2. finish_add t2 returns 1, since 13 was set, and counts one retry. All four names are found, and finish_add t2 again returns -1.

The other order also ends with word 1 at 50 and one retry. Two threads both adding cy get 2, then 0, and no retry.

{{figure: map@or-now}}

The cost: nothing is lost while a finish is one call, as in the tests; step 10 splits it.

No added name goes missing. But ivy, at 12 and 9, and yan, at 6 and 9, were never added, and both now get a maybe.

## Step 6: Say how often a check will be wrong {#false-alarms}

The sign-up team asks how often a maybe sends the page to the database for nothing. With Cy and Lee added, ivy and yan already get one.

> Think first: Six of sixteen positions are set and each name uses two. How likely is a maybe for a name never added?

A name never added gets a maybe only if all its positions are set. Say 6 of 16 positions are set. Pick a position at random: the chance it is set is 6 in 16. A name needs all its positions set, so multiply that chance by itself once for each hash.

| Option | Verdict |
|---|---|
| Count the false alarms as checks happen | Breaks: the filter can't tell a false alarm from a true maybe; only the database knows |
| The share as a floating point number, one with a fraction | Works at a cost: two languages can disagree in the last digit, and a test compares exactly |
| Whole numbers, rounded down at each step | Our pick |

6 in 16 is 0.375, and 0.375 times 0.375 is about 0.14, which is the 140625 parts per million below. A part per million is a count out of a million. Start at 1000000, then multiply by the set count and divide by the size, once for each hash, dropping the remainder each time.

{{code: Sizing.falseAlarmPpm}}

In Java the running value is a long, a 64-bit whole number. An int, an ordinary 32-bit number, can't hold 1000000 times 1000000. The sums need no state, so they live in a class of their own, Sizing. Filter passes it the set count and the sizes, so pending adds don't count.

{{code: Filter.falseAlarmPpm}}

{{figure: fill}}

{{fig:fill}} shows the running filter after four names, and the sum. Look at the last strip: one step for each hash.

1000000 times 6, divided by 16, is 375000. That times 6, divided by 16, is 140625, about one name in seven. Other fills work the same way:

| Filter, two hashes | Set | Parts per million |
|---|---|---|
| 16 positions, empty | 0 | 0 |
| 16 positions, Ann and Bo alone | 3 | 35156 |
| 7 positions, a and b added | 3 | 183673 |

{{figure: map@false-alarms}}

The cost: it is an estimate that trusts the rule to spread positions at random; step 8 shows a rule that doesn't. And one in seven is a lot.

## Step 7: Pick the hash count from the size {#hash-count}

With more positions a name, a false alarm needs more collisions, but each name also sets more bits. With the same four names on 16 positions, the estimate goes down, then up.

> Think first: Sixteen positions will hold four names. Is one hash, three or six best, and why not as many as possible?

{{figure: hash-curve}}

{{fig:hash-curve}} runs ann, bo, cy and lee on 16 positions with one to six hashes. Look at the shortest bar: three.

The four names set 4, 6, 8, 10, 12 and 13 bits. Past three hashes, the row fills faster than the extra positions help.

The best count is about 0.693 times the positions per name. 0.693 is a known result (the natural log of 2); we take it as given. suggest_hashes works it out in whole numbers: bits times 693, plus items times 500, divided by items times 1000. The items times 500 is half the divisor, so the answer rounds to the nearest, not down; it is held from 1 to 32.

{{code: Sizing.suggestHashes}}

It reads only its arguments, so it can size a filter before it is made, and the front calls Sizing directly.

{{code: BloomFilter.suggestHashes}}

| Option | Verdict |
|---|---|
| Always use as many hashes as allowed | Breaks: with 6 the four names set 13 of 16 bits, and the estimate is 287698, worse than 1 hash |
| Suggest from the filter's own size and count | Breaks: a filter not yet made has no count |
| A sum over the two arguments, rounded to the nearest | Our pick |

| Bits, items | The sum | Suggests |
|---|---|---|
| 16, 4 | 13088 over 4000 | 3 |
| a million, a hundred thousand: the real page | 743000000 over 100000000 | 7 |
| a million, 1 | 693000500 over 1000, held at the most | 32 |
| 16, 100 | 61088 over 100000, held at the least | 1 |
| either below 1 | refused | 0 |

The real page's filter, a million positions and 7 hashes:

| Run | Result |
|---|---|
| user0 to user99999 added | 508897 bits set, about half |
| the estimate | 8838 per million, about 884 per hundred thousand |
| guest0 to guest99999, never added | 827 maybes |
| visitor0 to visitor99999, never added | 1141 maybes |

One run is near the estimate, not equal to it.

{{figure: map@hash-count}}

The cost: the count is fixed when the filter is made. More names than planned fill it past its best, and nothing in this filter can fix that; Go deeper adds a second filter.

## Step 8: Make the rule for positions a part you can swap {#strategy}

Another team wants to pick positions its own way: a start from the total of the character codes, and a step from each code times its place. Nothing that stores or checks bits should change.

> Think first: Another team brings its own rule for positions. Which classes change, and which don't?

Filter already asks one class for positions. Make that a promise: an interface, a list of methods a class promises to have, here one.

```java
interface HashStrategy {
    /** The positions of an item, in order, each from 0 up to bits - 1. */
    List<Integer> positions(String item, int bits, int hashes);
}
```

```python
"""Python needs no interface. Polynomial and SumHash each have
positions(item, bits, hashes), and that is enough."""
```

Polynomial keeps its code. SumHash is the second rule, a new class beside it. Its start is the total of the codes, and its step is 1 plus each code times its place, counting from 1.

{{code: SumHash}}

| Option | Verdict |
|---|---|
| A branch on the rule's name inside the positions code | Works at a cost: every new rule edits code that both add and the check go through |
| A rule interface, and a class for each rule | Our pick |

set_hashing picks one by name, in lower case only, into Filter's strategy field. On a fresh filter, murmur, a name that is not one of our rules, and SUM return false; sum and polynomial return true. Python keeps the names in a map, STRATEGIES, in hashing.py; Java chooses in Filter.setHashing. So a third rule is one class and one entry.

Two rules behind one interface, picked at run time: that's the **strategy pattern**, rules with the same methods in classes of their own.

{{figure: rules}}

{{fig:rules}} runs both rules on three names, on 16 positions with one hash. Look at the sum column: one position for all three.

Sum puts amy, may and yam all at 7, since the same letters give the same total, so after adding amy the other two get a maybe. Polynomial puts amy at 13 and the other two at 5.

{{figure: twist-strategies}}

{{fig:twist-strategies}} shows what the second rule touched. Look at the last row: BitStore, Pending and Sizing didn't change.

{{figure: map@strategy}}

The cost: the new rule can be worse. amy, may and yam show it with one hash; with more, the step tells them apart. The real cost shows on a million positions with 7 hashes: sum sets 9544 bits for user0 to user99999, all at 19344 or below. The estimate assumes bits are spread evenly, so it says 0, yet 75 of guest0 to guest99999 get a maybe.

Nothing yet stops a switch on a filter that already holds names.

## Step 9: Switch rules only while nothing is stored {#switch-guard}

Ann, Bo, Cy and Lee are added with polynomial. Switch to sum anyway, and a check for ann reads positions 13 and 5, and 5 is clear.

> Think first: Four names are stored with polynomial. What happens to a check for ann if the rule becomes sum?

We ran that on the reference with the rule forced to sum; no test holds it.

{{figure: switch}}

{{fig:switch}} shows where each check looks under sum. Look at the last column: ann, bo and cy are reported free, and only lee is found.

| Option | Verdict |
|---|---|
| Switch at any time | Breaks: ann, bo and cy go missing |
| Add every stored name again under the new rule | Breaks: the names were never kept, only their bits |
| Keep both rules, and check a name under each | Works at a cost: every name gets two chances of a false alarm, for ever |
| Switch only with no bit set and no add pending | Our pick |

A switch is safe only with no bit set and no add pending: a pending plan holds the old rule's positions. So set_hashing says true only then, also for the rule in use, and otherwise false, changing nothing.

{{code: Filter.setHashing}}

With the four names, set_hashing sum and polynomial both return false. On a fresh filter, after begin_add t1 cy, set_hashing sum returns false, though bits_set is 0.

Run with the guard taken out, the switch goes through while cy is pending. The finish sets 6 and 9, the check looks at 12 and 2, and might_contain cy says false. An empty name sets nothing, so it never blocks a switch.

{{figure: map@switch-guard}}

The cost: a filter that holds names keeps its rule. A new rule means a new, empty filter.

On real threads, a finish's read and its write can be split too.

## Step 10: Set each word with compare-and-set {#real-threads}

On real threads, nothing takes turns. T1's and T2's finishes run at once: both read word 1 as 32, T1 writes 34 and T2 writes 48.

> Think first: T1's and T2's finishes read word 1 at the same instant. What makes the second write keep the first one's bit?

No test can make two calls overlap, so an implementation round may skip this step. The reference starts no thread and has no lock, a guard one thread holds while others wait, and no atomic operation, one no other thread can split.

{{figure: race-in-finish}}

{{fig:race-in-finish}} runs set_bits' read and its write as two pieces. Look at T2's write: 48 has no bit for position 9. It is the lost update again, inside one finish. And a reviewer says one lock around the whole filter is too slow.

| Option | Verdict |
|---|---|
| One lock around the whole filter | Works at a cost: every check waits for every add, though it never needs to |
| Plain reads and writes, since a check only reads | Breaks: two finishes still write 34 and 48; and in Java a plain read may never see another thread's write |
| Compare-and-set on each word, and no lock on checks | Our pick |

The read, the or and the write of a word must be one step. **Compare-and-set** does it without a lock: write a new value only if the word still holds the value read, and say whether it did. If it didn't, read that word again and try again; a failed try repeats one word, not the whole add.

In Java the words are an AtomicIntegerArray, an array that offers compare-and-set on each slot, and the first try uses the plan's seen. Python has no compare-and-set on a list slot, so its write takes a lock.

```java
int setBits(int word, int mask, int seen) {   // words: AtomicIntegerArray, retried: AtomicInteger
    int expected = seen;
    while (!words.compareAndSet(word, expected, expected | mask)) {
        expected = words.get(word);
        if ((expected & mask) == mask) {
            return 0;
        }
        retried.incrementAndGet();
    }
    return Integer.bitCount(mask & ~expected);
}
```

```python
def set_bits(self, word, mask, seen):
    with self.lock:  # self.lock = threading.Lock(), made in __init__
        current = self.words[word]
        if (current & mask) == mask:
            return 0
        if current != seen:
            self.retried += 1
        self.words[word] = current | mask
        return bin(mask & ~current).count("1")
```

Java can also do this loop for you with getAndUpdate; the loop is the same. Python's global interpreter lock, a rule inside Python that lets one thread run at a time, doesn't save it. words[i] |= mask is a read, an or and a store, and a switch between threads can fall between them.

{{figure: retry}}

{{fig:retry}} runs the same two finishes with compare-and-set. Look at T2's second try: it starts from 34, not 32.

T1's 32 to 34 succeeds. T2's 32 to 48 fails, since the word is 34. T2 reads 34, and 34 to 50 succeeds: one retry, and cy and lee are both found.

That retry is the one the tests count; the counts agree because the first try uses the begin-time read. The tests count a changed word once. A real loop counts every failed try on a word that still needs a bit, so the reference's count is a lower bound.

Checks take nothing. A bit never goes back to clear, so an add that finished before a check began is all there. A check during an add may see half of it and say no, which is allowed: that add hadn't finished. Real threads keep each plan in a local variable, not a shared map.

{{figure: map@real-threads}}

The cost: a busy word can make a thread go round several times. bits_set and the estimate read word by word, so they may count part of a running add. And the switch's check and change need a lock that adds also take, or the rule is fixed when the filter is made.

## The final design {#final}

{{figure: map}}

Read it from the top: BloomFilter passes every call on. Filter keeps the sizes, the rule and the plans, and alone knows both the rule and the store. Only BitStore touches words. The rules touch no bit, and Sizing keeps no state.

{{figure: dan-signs-up}}

{{fig:dan-signs-up}} is Dan's sign-up on the running filter with all four names. Follow his check down to BitStore and back, then his add.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a no and a yes promise, the sizes, the refusals |
| 10 | Steps 1 to 3: the row, two positions from one rule, words and masks |
| 12 | Steps 4 and 5: the plan, the finish, and Cy's lost bit |
| 8 | Steps 6 and 7: the estimate, and the hash count |
| 6 | Steps 8 and 9: a second rule, and when a switch is safe |
| 4 | Step 10, or a change from Go deeper |

Write Polynomial, setBits, applyPlan and falseAlarmPpm in full, and name the rest. If time runs short, speak the sizing, but trace Cy's and Lee's finishes on word 1.

What each level should show:

{{levels}}

## Recap {#recap}

Each sign-up broke the design once.

1. Dan: a row of bits says surely free or maybe.
2. Dan's false alarm: two positions a name, from one rule.
3. Memory: eight positions to a word, set with a mask.
4. Cy and Lee at once: an add is a plan, then its finish.
5. Cy's lost bit: a finish ors into the word as it is now.
6. ivy and yan: an estimate of false alarms, in whole numbers.
7. One in seven: the hash count follows the size.
8. Another team's rule: an interface, and a second class.
9. A switch with names stored: only while nothing is set or pending.
10. Real threads: compare-and-set on each word, and no lock on checks.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### Removing a name {#removal}

"Names must now be removable. How would you do it?"

{{figure: twist-removal}}

Look at the boxes marked changed: the store and the filter. A bit can't be cleared, since Ann's position 1 may be Dan's too. So each position becomes a small count, up on an add and down on a removal, and a check asks if every count is above 0. Counts cost room and can overflow; removing a name never added breaks others.

### Joining two filters {#merge}

"Two servers each built a filter. How do you combine them?"

{{figure: twist-merge}}

Look at the joined strip: step 5's words. Both filters must have the same size, hash count and rule. Then each word is the or of the two: 10 and 32 with 64 and 50 give 74 and 50. A merge only sets bits, so no added name is lost.

### A filter that fills up {#growing}

"The filter is filling up and false alarms are rising. What can you do?"

{{figure: twist-growing}}

Look at the check: it asks both. The bits can't move to a bigger row, since the names weren't kept. Start a second, larger filter beside the first, add to the newest, and check every one: a name is free only if all say no. Their false alarms add up, so each new one is sized for fewer.

### After a restart {#restart}

"The server restarts. What does the page do?"

{{figure: restart}}

Look at the middle strip. A restart loses every bit, and the filter is built again from every name in the database. Until that ends a no means nothing, so the page asks the database for every name. Saving the words to a file makes the start quick, but names added since the save must be added again.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Java has a file for each of the eight classes; Python keeps them in six files, with BloomFilter in `solution.py`.

{{timeplan}}

Build add and the check on words first, then the plan and the finish, then Sizing, and the second rule last.

### In an implementation round {#stage-by-stage}

The four stages are steps 1 and 2, 3 to 5, 6 and 7, and 8 and 9; step 10 may be skipped. These tests catch people: a position used twice, an empty name, sizes out of range and SUM. So do a retry for a word that already has its bits, rounding at each step, and a pending add that blocks a switch.
