## Pattern

Store the keys by their letters, one node per letter, and keep at each node the total of the keys that pass through it or end at it.

## Key insight

Every key that starts with a prefix ends at the node the prefix leads to, or below it. If that node already holds their total, a sum is one short walk. An insert keeps the totals right by adding the change in the key's value to every node on its path.

## Questions that lead there

1. Show `question`. What must the object remember between calls, and what does each sum ask?
2. What is the plainest way to answer a sum? Show `scan`, then step through it.
3. How many keys does one sum read that way? What if a million keys are stored?
4. The same prefix is summed twice. What could you have kept from the first time?
5. When a key is inserted, which prefixes have a total that changes? How many are there for a key of four letters?
6. The prefixes of "bee" are "b", "be" and "bee". How is each one built from the one before? Show `letters`, and step through the first two inserts.
7. "bat" comes next. Which node does it share with "be"? Step through its three letters.
8. "be" was 5 and is now 2. What should each node on its path get? Step through the last two letters.
9. So how does a sum find its answer? Show `totals`, then step through it.
10. What should a sum return when the next letter has no node? Look at the last step.

## Traps

- **Only exact matches.** Ask: "Does the key ab count toward the sum for a?" Let them run `shared-prefix-many`.
- **Adding the whole value on an overwrite.** Ask what the old value still does to the total. Let them run `overwrite-trap`.
- **Matching in the middle.** Ask whether "at" is a prefix of "cat". Let them run `not-a-prefix`.
- **Stopping early on a long prefix.** The key is "hello" and the prefix has one letter more. Ask what the walk returns when a letter has no node. Let them run `longer-prefix-trap`.

## Prerequisites

- Hash maps: finding a value by its key.
- Following a path down a tree, one step at a time.
