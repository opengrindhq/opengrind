## The question {#question}

A book club app keeps a profile for each member. Nora's has a bio, the credits she has earned, and her tags; Omar's has the same three. The app reads and changes one part at a time, often in the middle: a word of the bio, one tag. Design the classes of the store behind it.

The store keeps a record under each key, such as nora. A record is a set of named fields, such as bio. Each field has a kind: text, a counter or a list.

{{figure: two-profiles}}

{{fig:two-profiles}} shows both profiles after every call in the story. Look at the credits row: a counter is one number, while a bio is characters and the tags are items.

One problem to keep in mind, from partway through: Nora has 3 credits and Omar 10. One call says: give Omar 5, then take 5 from Nora. The second part can't work, so what does Omar read afterwards? Step 7 answers it.

Your code is checked by a fixed set of tests. They call one class, KeyValueStore, one call at a time, and compare each answer.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| Is this one program's memory, or a database on disk? | One program, in memory. Saving to disk is out of scope, and a restart loses everything. The tests call one method at a time. |
| What is a key, a field and a kind? | A key is any non-empty string and holds one record. A record has named fields, each name once. A field's kind is text first; counter and list come later. An unknown word, or the right word in capitals, is refused. |
| What is a position, and can I write past the end? | For text, the index of a character, counted from 0. A write may start anywhere from 0 up to the size. It overwrites, and grows the field if it runs past the end. Starting further out is refused. |
| What does a bad call do? | Nothing throws. A refused call returns false, the empty string or -1, as its method says, and changes nothing. |
| How do counters and lists use positions? | A counter is one whole number from 0 to 1000000000000000, at position 0. A write at position 0 sets it, from 1 to 15 digits. A list's positions are its items, and a read joins them with commas. |
| And several changes at once? | apply takes a list of write and increment steps, maybe on several keys. They run in order, each sees the ones before, and either all of them show or none does. |
| How big does it get? | A few thousand keys, a handful of fields each, and a field of at most a few thousand positions. Copying a field is fine. |

A position is where a read or a write starts, counted from 0. A field's size is how many positions it has. A step is one entry of apply's list, and a call is one apply.

These are the calls the tests make, written the Python way; Java spells them addField, writeAt and readAt. Each is built in the step that needs it.

| Call | Takes, in this order | Returns; when refused |
|---|---|---|
| create | a key | true; false for an empty or taken key |
| add_field | a key, a field name, a kind | true; false, and nothing is added |
| write_at | a key, a field name, a position, the data | true; false, and nothing changes |
| read_at | a key, a field name, a position, a count | what was read; the empty string |
| size | a key, a field name | how many positions; -1 for a missing key or field |
| increment | a key, a field name, a delta (the amount to add) | the counter's new value; -1, and nothing changes |
| apply | a list of steps, each a list of strings | true; false, and nothing changes |

The statement asks for classes and interfaces for the store, keys, records and fields. A key is a plain string, with no class of its own. The record's class is called Document; the text says record. Field is an interface, a list of methods a class promises to have, in Java only; step 5 says what stands in for it in Python.

The reference is our working solution, which we ran to get every value. Side run: we ran a changed copy of the code, and say what changed. Code is shown in Python and Java. The tests make one call at a time in memory. So the reference has no lock (a lock lets one caller in at a time), nothing on disk and no crash safety.

Done well, a refused call never throws and changes nothing, and a change to one field never changes another. The same calls always give the same answers.

Not now: saving to disk and recovering after a crash; deleting keys or fields; two threads at once. Go deeper says where each goes. Other alphabets and emoji are out too: the tests use plain characters.

## Step 1: Keep a record of named fields under each key {#records}

Nora joins the club. Her profile must live under the key nora and hold a field called bio. A second nora, an empty key or a kind nobody knows must change nothing.

> Know first: A class, such as Store, has its own data, its attributes, and its own actions, its methods. A map is a lookup from a key to a value, such as from a name to the record with it. A class diagram draws each class as a box, with lines for which class holds which.

> Think first: A call names nora and bio. What must be looked up to reach the field, and what does a second create of nora answer?

Two lookups. A Store keeps a map from each key to its record. A record, a Document, keeps a map from each field name to its field. create makes an empty record; it refuses the empty key and one already taken.

{{code: Store.create}}

add_field needs a record that exists, a name that isn't empty and isn't in that record yet, and a kind the store knows. One small helper, FieldKinds, turns the word text into an empty field; for now it knows no other word. Store's add_field code waits for step 6, where its last line changes meaning.

{{figure: nora-lookup}}

{{fig:nora-lookup}} follows size nora bio. Look at messages 3 and 4: one lookup in each map. A key or name that isn't there gives nothing back.

The tests call one class, KeyValueStore. It passes each call on, and turns "nothing found" into false, the empty string or -1. That's the **Facade pattern**: one small class in front that passes calls on, and stays put while the classes behind it change.

| Option | Verdict |
|---|---|
| One map from "key and field name" joined into one string | Breaks when a key holds the joining character: key "a/b" with field "c" and key "a" with field "b/c" both become "a/b/c" |
| One map keyed by the pair of key and field name | Works at a cost: no pair clashes, but an empty record has no pairs, so create must keep a set of keys apart |
| A map of keys to records, and each record a map of names to fields | Our pick |

So far: create nora answers true. Again, or with the empty key, it answers false. add_field nora bio text answers true. Again, with an empty name, or as mood Text with a capital, it answers false. A bio for omar before omar exists is refused. Then create omar and omar's bio both work: the same name in another record. size nora bio is 0.

This is the class diagram. It grows with each step.

{{figure: map@records}}

The cost: two map lookups for every call, which is nothing at a few thousand keys. Nothing yet says what a field holds, or what a position in it is. Next, Nora writes her bio, "I like tea", and then wants "tea" changed to "jam" without sending the rest again.

## Step 2: Write a text in the middle {#positions}

Nora's bio reads "I like tea". She wants "jam" in place of "tea": three characters at position 7, with the first seven left alone. Afterwards it reads "I like jam".

> Think first: The bio is "I like jam". Nora writes "jazz" at position 7. What does it read, and what is its size?

A text field, TextField, holds its characters. Each character is one position: how far from the start, counting from 0. write_at puts the data over what is there from that position. If the data runs past the end, the field grows. read_at returns up to count characters from a position.

That's **random access**: reading or writing at any position the caller names, not only from the start. The field does this, not the store. The rule is about the text, so it lives with the text.

The write is one line: the text up to the position, then the data, then whatever is left after the position plus the length of the data. Step 3 shows its code, with the check that comes first.

{{figure: nora-bio}}

{{fig:nora-bio}} writes Nora's bio three times; the cells before position 7 never change. Look at the last cell of the last row: the second z lands one past the old end, so the bio grows by one.

| Option | Verdict |
|---|---|
| Send the whole bio again for every change | Breaks: we were told a field is read and changed at a position; a caller who edits one word must not resend the rest |
| The store slices the string inside write_at | Works at a cost: it works for text alone, but every rule about positions then sits in the store, beside the lookups |
| The text field slices its own string | Our pick |

So far: both bios are empty. write_at nora bio 0 "I like tea" answers true, size 10. "jam" at 7 gives "I like jam". read_at nora bio 2 4 gives "like". "jazz" at 7 gives "I like jazz", size 11. Omar's bio still reads the empty string.

The diagram adds TextField.

{{figure: map@positions}}

The cost: a write builds a new string from three pieces, so it copies the whole text, not only the new characters. At a few thousand characters that is fine; Go deeper says when it isn't. Next, Nora adds "!" at position 20 of an 11-character bio. What sits at positions 11 to 19?

## Step 3: Refuse a write that would leave a gap {#no-gaps}

Nora's bio has 11 characters, and a call writes "!" at position 20. Nobody wrote positions 11 to 19. If something fills them, a read returns data nobody wrote.

> Think first: The bio has 11 characters. Which of a write at 11, a write at 20 and a read at 11 does anything?

A field never has gaps. That's an **invariant**: a fact about the data that holds before and after every call. So a write may start anywhere from 0 up to and including the size. The size itself means "add at the end"; anything past it, or below 0, answers false and changes nothing.

{{code: TextField.write}}

A read is gentler. It clips at the end, and gives the empty string when it starts outside the field or asks for 0 or fewer.

{{code: TextField.read}}

size is the length of the text. KeyValueStore answers -1 for a missing key or field, so 0 always means empty. Each field is its own object, holding its own string, so a write to Nora's bio can't reach Omar's.

{{figure: bio-edges}}

{{fig:bio-edges}} shows the end of the bio. Look at the empty cells just past the end: a write may start at 11, and a read from 12 finds nothing.

| Option | Verdict |
|---|---|
| Pad the gap with spaces | Breaks: in a side run, "!" at 20 answered true, size 21, and a read showed nine spaces nobody wrote |
| Refuse a start past the size, allow the size itself | Our pick |

So far: Nora's bio is "I like jazz", size 11. "!" at 20 answers false, and the size stays 11. "!" at 11 answers true: "I like jazz!", size 12. "x" at -1 answers false, and the empty string at 3 answers true and changes nothing.

A read at 7 for 100 gives "jazz!". A read at 12, a count of 0, or a start at -1 gives the empty string. size nora tags and size zed bio are -1, and a write to either answers false.

In the diagram, TextField now refuses a gap.

{{figure: map@no-gaps}}

The cost: two edge rules to hold in mind. A write at the size works, and a read at the size gives nothing; the tests catch both. Next, Nora earns credits. A balance is a number, and "position 7 of a number" means nothing.

## Step 4: Give a counter a single position {#counter}

Nora's credits are a whole number, and the same write_at, read_at and size must work on it. A number has no characters to count, and it must never go below 0.

> Think first: A counter holds 3. What should increment -4, a write of "+3" at 0 and a read at 1 each answer?

A counter, CounterField, holds one whole number from 0 up to 1000000000000000, and has one position, 0. Its size is always 1. write_at at 0 with 1 to 15 plain digits sets it, so "007" is 7. Any other position, a sign, a space or a 16th digit is refused.

{{code: CounterField.write}}

WholeNumber.parse, a small helper, reads the digits, or gives back nothing. Its second argument says whether a minus is allowed; step 7 uses it with true. read_at at 0 gives the number in digits; anything else gives the empty string. FieldKinds learns the word counter.

increment adds a delta, the amount to add, which may be negative, and returns the new value. It returns -1 with nothing changed if the delta is out of range, or the new value would be below 0 or above the limit.

{{code: CounterField.increment}}

{{figure: nora-credits}}

{{fig:nora-credits}} runs Nora's calls on her credits. Look at the rows that change nothing: a write at 1, a sign, and a step below 0.

| Option | Verdict |
|---|---|
| Store the counter as text and do the sum on the characters | Works at a cost: every call parses the digits again, and the range and digit rules still need a check |
| A field that holds a number and answers for its one position | Our pick |

So far: two bios. add_field nora credits counter answers true; its size is 1, and a read at 0 gives "0". "007" at 0 gives "7". "5" at 1 answers false, and so do "-3", "+3", "3 " with a space, the empty string and 16 digits.

increment 5 gives 12, -9 gives 3, and -4 gives -1, with the read still "3". increment on nora bio gives -1; step 5 says which class answers. Omar gets a counter too, and increment 10 gives 10.

The diagram adds CounterField and WholeNumber.

{{figure: map@counter}}

The cost: increment now arrives for a bio too, and must answer -1. And write_at, read_at and size each meet two kinds: something has to ask which one it holds. Next, every method that touches a field asks "text or counter?", and a list is coming.

## Step 5: Give every field the same few methods {#same-shape}

A third kind, the list, is coming. With text and counters alone, write_at, read_at, size and increment would each ask "which kind is this?" first. The list would add a third branch to every one of them.

> Think first: write_at arrives for nora credits and then for nora bio. Which lines of KeyValueStore and Store differ between the two calls?

Every kind answers the same calls: size, read, write and increment. Text answers -1 to increment, as a missing field does; the list will too.

{{code: TextField.increment}}

The store finds a field, and KeyValueStore hands it the call. Neither asks which kind it is. That's **polymorphism**: one call that each kind answers in its own way.

{{code: Store.field}}

{{code: KeyValueStore.writeAt}}

{{code: KeyValueStore.increment}}

In Java the shared shape is the interface Field. Its last method, copy, is for step 7. Python needs no such class.

```java
interface Field {
    long size();
    String read(long position, long count);
    boolean write(long position, String data);
    long increment(long delta);
    Field copy();
}
```

```python
"""No class. Duck typing: any object with the right methods will do, so any object with size, read, write, increment and copy is a field."""
```

A record holds fields of any kind under their names, so Document is now whole.

{{code: Document}}

{{figure: write-routes}}

{{fig:write-routes}} sends one write_at both ways. Look at the end of each strip: a check of the kind adds a branch for the list in four methods, and one shape adds none.

| Option | Verdict |
|---|---|
| One Field class with a kind word inside, and a switch in each method | Works at a cost: every new kind edits every method, and the rules of different kinds end up side by side in one class |
| One class per kind with the same methods | Our pick |

So far: Nora's bio is "I like jazz!" and she has 3 credits; Omar's bio is empty and he has 10. write_at nora credits lands in CounterField.write, and write_at nora bio in TextField.write. No line of KeyValueStore names a kind. increment nora bio 1 gives -1, from TextField.increment.

The diagram adds Field.

{{figure: map@same-shape}}

The cost: text carries an increment it can never use, and the list will too. That beats a check of the kind before every call, which would put the kinds back into the store. Next, Nora wants tags, a list. What does adding a kind touch now?

## Step 6: Add a list as one new class {#list}

Nora tags herself jazz, then tea. A list's positions are its items, not its characters, and writing at the end must add one.

> Think first: Nora's tags are jazz and tea. What do write_at of chess at 1 and of x at 3 each do?

ListField keeps items in order, and a position is an item's index. write_at sets the item there, or adds one when the position equals the size. It refuses a gap, as text does.

{{code: ListField.write}}

read_at joins up to count items with commas. size is the number of items, and increment answers -1.

{{code: ListField.read}}

Only two places change: the new class, and one more word in FieldKinds. FieldKinds is the one place that turns a kind's word into an empty field. That's the **Factory pattern**: one place that makes objects from a name, so callers never name the class.

{{code: FieldKinds.make}}

Store.addField asks FieldKinds for the field, and nothing in it names a kind.

{{code: Store.addField}}

{{figure: nora-tags}}

{{fig:nora-tags}} writes Nora's tags, then Omar's. Look at the third strip: Omar has two items, and the read looks like three.

| Option | Verdict |
|---|---|
| add_field picks the class with an if for each word | Works at a cost: the words would sit in the store, and the store would change with every new kind |
| One small class that turns the word into a field | Our pick |

So far: bios and credits as in step 5. add_field nora tags list answers true; pets List, false. jazz at 0, tea at 1, then chess at 1 all answer true, and chess replaces tea. x at 3 answers false. A read of 10 from 0 gives "jazz,chess", size 2.

Omar's tags get "rock,pop" at 0, then folk at 1. The read gives "rock,pop,folk", and the size is 2.

The diagram adds ListField. The kinds stage is done.

{{figure: map@list}}

The cost: a read joins with commas, so an item holding a comma can't be told apart. The question asks for commas; a caller who needs the items back reads one at a time. Next, Nora wants to send Omar 5 credits in one call, though she has only 3.

## Step 7: Run a call's steps on copies {#all-or-nothing}

Nora has 3 credits and Omar 10. One call says: give Omar 5, then take 5 from Nora. The second step fails. If the first already changed Omar's counter, he reads 15 and the club made 5 credits from nothing.

> Think first: Nora has 3 credits and Omar 10. After "give Omar 5, take 5 from Nora", what must each read, and why?

Never touch the real field until the whole call has worked. Each step asks the call for its copy of the field, and changes only the copy.

That's **copy-on-write**, as we use it: copy a field the first time any step touches it, and change only the copy. The copy is made even when that step then fails. A step that fails stops the call, the copies are dropped, and the real fields were never changed.

A Transaction runs one call. It holds the store and its copies, and Store.apply makes a new one for each call. A write step is five strings: write, key, field, position, data. An increment step is four: increment, key, field, delta.

{{code: Transaction.step}}

step reads the number, asks target for the call's copy, and hands the copy the write or the increment. target finds the call's copy of a field; step 8 shows how. In Python the two are `_step` and `_target`.

A step's number is 1 to 15 digits with an optional minus. WholeNumber.parse takes a second argument for that: true for a step's numbers, false for a counter's data. So a step moves a counter by at most 999999999999999, while a direct increment of 1000000000000000 from 0 reaches the limit.

{{code: WholeNumber.parse}}

Each kind gains one method, copy, that makes an independent duplicate of itself. A text copy holds the same string, which never changes in place, and a counter copy the same number. A list copy needs a new list of the items, or both would share one.

{{code: ListField.copy}}

The rules for a write or an increment stay in the fields; the transaction repeats none of them.

{{figure: five-credits}}

{{fig:five-credits}} runs the call two ways. Look at Omar after the call: on the real counters he keeps the 5, and on copies he is back at 10.

| Option | Verdict |
|---|---|
| Run each step on the real field | Breaks: in a side run, apply answered false, but Omar read 15 and Nora 3 |
| Run on the real fields, and undo the done steps when one fails | Works at a cost: every kind of step needs its own undo, and a text write must first save the characters it wrote over |
| Copy the whole store, run the steps, swap it in | Works at a cost: it copies every field of every member for a call that touches two |
| Copy each field the first time a step touches it | Our pick |

So far: Nora 3 credits, Omar 10. Give Omar 5, take 5 from Nora: Omar's copy reads 15, and Nora's copy would go to -2, so it refuses. apply answers false; Nora 3, Omar 10. Then take 2 from Nora and give Omar 2: true, and the copies hold 1 and 12. Step 9 adds the swap that puts them in the store, and the later steps start from what it gives.

The diagram adds Transaction, and every field gains copy.

{{figure: map@all-or-nothing}}

The cost: a whole field is copied even when a step changes one character of it, and a step that then fails was copied for nothing. At a few thousand characters a field, that's fine. Next, Nora's call adds 4 to her credits and then takes 5. The second step must start from the first one's copy.

## Step 8: Keep one copy per field for the whole call {#one-copy}

Nora has 1 credit. Her call adds 4, then takes 5. Taken from the stored 1, the second step fails; taken from the first step's 5, it works. Her tags are the same: folk at 3 fits only after tea at 2.

> Think first: Nora has 1 credit. One call adds 4 and then takes 5. Which value does the second step start from, and where is it kept?

Step 7's code asks target for the copy; here is where it keeps them. copies is a map from a key to a map from field name to copy, so Nora's credits copy sits at copies["nora"]["credits"]. A step looks there first. It copies from the store only when the field isn't there yet, and a key or field the store lacks gives nothing, so the step fails.

{{code: Transaction.target}}

So every step of a call that touches nora credits works on the same copy, and sees what the earlier steps did. That's **read-your-writes**: a step reads what the steps before it in the same call wrote. Steps may touch several fields of several keys, each with its own copy.

{{figure: nora-twice}}

{{fig:nora-twice}} runs the credits call two ways, then the tags call. Look at where the second step starts: from the stored 1, or from the copy's 5.

| Option | Verdict |
|---|---|
| A fresh copy from the store for every step | Breaks: in a side run, "up 4, down 5" answered false and Nora stayed 1; "tea at 2, folk at 3" answered false |
| Check every step against the real fields, then run | Breaks: in a side run, the check refused down 5 and folk at 3, which the reference runs and accepts |
| One copy per key and field name, kept for the call | Our pick |

So far: Nora has 1 credit and tags jazz,chess. Up 4, down 5: the copy goes 1, 5, 0, and apply answers true. tea at 2, then folk at 3, on one copy of the tags: true, and the copy holds jazz,chess,tea,folk.

In the diagram, Transaction keeps one copy per field.

{{figure: map@one-copy}}

The cost: the copies live until the call ends, one for each field it touches. A call touches a handful of fields; one that touched all of the store's tens of thousands would copy every one, and that is not fine. Next: every step has worked on copies, but nothing has put them in the store, so nobody reads the new values.

## Step 9: Swap the copies in only at the end {#commit}

A call writes art at position 4 of Nora's tags, adds a credit to Omar and "Hi" to Omar's bio. All three steps work, on copies, and a read of Omar's credits still says 12. The copies must reach the store together, and only after the last step.

> Think first: A call's three steps have all worked on copies. When do the copies reach the store, and what does a read of Omar's credits give before and after?

run goes through the steps in order and stops at the first that fails, answering false. An empty list fails too. Only when the last step has worked does it put every copy into the store, in place of the field it was copied from.

{{code: Transaction.run}}

That's the **commit**: the one moment a call's changes become real. Until it, the stored values stay as they were: Omar's credits stay 12 until the swap. A failure needs no undo, since nothing was put in: the copies are simply dropped.

{{code: Transaction.commit}}

Python names it `_commit`. Store.replace puts one field under its key and name. Store.apply makes the transaction, and KeyValueStore.apply passes the call on.

{{code: Store.replace}}

{{code: Store.apply}}

{{figure: three-steps}}

{{fig:three-steps}} follows the call to its end, then the same call with zed. Look at Omar's credits: 13 in the copy, 12 in the store until the commit, and 12 again when zed fails.

| Option | Verdict |
|---|---|
| Copy each copy's value back into the stored field | Works at a cost: every kind would need a second method to take a value; swapping the whole object needs none |
| Put each copy in the field's place by key and name | Our pick |

So far: Nora's tags are jazz,chess,tea,folk; Omar has 12 credits and an empty bio. First a call of art, Omar plus 1 and a bio for zed, who was never created: false. The tags still hold four items, and Omar 12. The same call with Omar's bio "Hi" as the third step: true. The tags end with art, Omar has 13, and his bio reads "Hi".

Bad shapes fail the whole call. The empty list, position "+1", a delete step and four strings for a write each answer false. So do position " 1" with a space and an increment on a bio.

In the diagram, Store gains replace, and Transaction swaps in at the end.

{{figure: map@commit}}

The cost: the commit puts fields in one at a time. One call at a time that can't be seen; with two threads, another reader could see half of them, as Go deeper shows. And it's all in memory: a restart loses every record, committed or not. The three stages are done.

## The final design {#final}

{{figure: map}}

This is the class diagram, whole. Read it from the top: KeyValueStore passes calls on, and the Store keeps records by key. Each kind of field owns what a position means, and FieldKinds makes them. A Transaction runs one apply on copies and swaps them in at the end.

{{figure: two-credits}}

{{fig:two-credits}} follows Nora sending Omar 2 credits, from Nora 3 and Omar 10, as in step 7. Look at messages 4 and 5: each field is copied the first time a step touches it, and nothing reaches the store until message 6.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: keys, fields, kinds, positions, and what a bad call does |
| 12 | Steps 1 to 3: records, a text field, the edges |
| 13 | Steps 4 to 6: a counter, one shape for every field, a list |
| 10 | Steps 7 to 9: copies, one copy a field, the commit |
| 5 | A change from Go deeper: a new kind, two threads, or undo |

Write TextField.write, CounterField.increment and Transaction in full. If time runs short, trace "give Omar 5, take 5 from Nora".

What each level should show:

{{levels}}

## Recap {#recap}

Each thing the book club asked for broke the design once.

1. Nora's profile: two maps, key to record and name to field.
2. "jam" in place of "tea": the text field writes over its own characters.
3. "!" at 20: refuse a start past the size, which would leave a gap.
4. Credits: a counter with one position and a range.
5. Two kinds in every method: the same calls on every kind.
6. Tags: one new class and one word in FieldKinds.
7. Credits Nora doesn't have: steps on copies.
8. Up 4, down 5: one copy per field for the call.
9. Copies nobody reads: swap them in at the end.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A set of unique items {#new-kind}

"A new kind arrives: a set of unique items. How do you add it?"

{{figure: set-kind}}

{{fig:set-kind}} is a side run: a SetField with the same five methods, and "set" added to FieldKinds. Its write refuses an item held elsewhere. On Omar's new set, omar at 0 worked, omar at 1 was refused, and lea at 1 worked. A call writing max at 2, then max at 3, answered false. Store, Document, Transaction and KeyValueStore were not touched.

That holds only while the kind needs no new call. A set's own question, contains, changes Field in Java, every kind (or a default), KeyValueStore, and the step shapes Transaction knows.

### Deleting keys and fields {#delete}

"Keys and fields can be deleted, and a call may delete too. What changes?"

Store and Document gain a remove, KeyValueStore a delete call, and the transaction a delete step. In the copies, a deleted field needs a marker that says "gone". A later step in the call then finds nothing, and the commit removes the field.

{{figure: delete-step}}

{{fig:delete-step}} shows the marker. A field deleted and added again in one call replaces the marker with a new empty field. A failed call still drops everything. Every kind of field stays as it is.

### Undo the last call {#undo}

"A caller wants to undo the last call. What do you keep?"

The commit swaps whole fields, and no step ever changed the ones it takes out. So keeping them is enough: Store.replace hands back the field it overwrites, and the transaction keeps those.

{{figure: last-call}}

{{fig:last-call}} is a side run from jazz,chess,tea,folk,art and Omar 13. A call writing blues at 0 and adding 7 answered true: blues,chess,tea,folk,art and 20, with two old fields kept. Putting them back gave jazz,chess,tea,folk,art and 13. Keeping one call's old fields undoes that call; a stack of them goes further back.

### Two threads at once {#two-callers}

"Two threads write to the same store. Where does the lock go?"

The tests make one call at a time, so the reference has no lock. Without one, a call's copy can hide a change made while the call runs.

{{figure: two-callers}}

{{fig:two-callers}} ran the reference's own pieces in order, on Omar's 13. A step gave Omar 2 on the call's copy, which read 15. A direct increment of -13 answered 0. Then the end of the call swapped the copy in, and Omar read 15: the direct change was lost.

The fix is one lock around every KeyValueStore call, held by apply from its first step to the commit.

```java
public synchronized boolean apply(List<List<String>> ops) {
    return store.apply(ops);
}
```

```python
def apply(self, ops):
    with self.lock:
        return self.store.apply(ops)
```

Every other call takes the same lock, so no reader sees half a commit. In Python the lock is a `threading.Lock` made in the constructor.

{{figure: two-callers-held}}

{{fig:two-callers-held}} runs the same pieces with the increment held back until the end: Omar reads 2. Locks per record allow more at once. A call that touches two records must then take them in a fixed order, by key, or two calls wait on each other for ever.

### What a write in the middle costs {#write-cost}

A text write rebuilds the string. One character into a 3,000-character bio makes a new string of 3,000. A list write sets or adds one item. A buffer, a block of characters with room to spare that is changed in place, would let a write touch only its own characters.

{{figure: write-cost}}

{{fig:write-cost}} shows the difference. With a buffer, a call's copy must still copy the whole buffer, and read must make a string from part of it.

### Records that outlive a restart {#on-disk}

"The records must survive a restart. What changes?"

Today a restart loses every record. A saved version writes a log, a file that only grows at its end. Transaction's commit appends one line for the call, flushed to the disk before it swaps the copies in; a line is only safe once flushed.

{{figure: restart}}

{{fig:restart}} shows a restart. It starts from an empty store and replays each line in order. A last line cut off by the crash never happened. The commit becomes the moment the line is flushed; the fields, steps and copies stay as they are.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write working code. Write a file for each job: KeyValueStore, Store, Document, FieldKinds, the three kinds, WholeNumber, Transaction, and in Java the Field interface.

{{timeplan}}

Build text fields and their edges first. Then counters and lists behind one shape. Then the call on copies. The reviewer asks where the position rule lives and what a new kind touches.

### In an implementation round {#stage-by-stage}

Text fields are steps 1 to 3, kinds 4 to 6, transactions 7 to 9. The tests that catch people are at the edges: a write or a read at the size, size -1 against 0, a counter given a sign or sent below 0, and a list gap. In the last stage they are a failed call that changed something, a step that needs an earlier one, and a bad step shape.
