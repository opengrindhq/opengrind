## Pattern

Rewrite each item into one standard form, then count the distinct forms with a hash set.

## Key insight

Two addresses can look different and reach the same mailbox. But which mailbox an address reaches depends on that address alone. So rewrite each one, once, to the way its mailbox is spelled. Equal results then mean the same mailbox, and a set counts them.

## Questions that lead there

1. Show `question`. All four strings are different. Do they reach four mailboxes?
2. Which characters of an address change where its mail goes, and which are ignored?
3. What is left of j.oe+ads once both rules are applied?
4. Do you need to see the other addresses to work that out?
5. So how could you tell that two addresses reach the same mailbox without comparing them rule by rule?
6. Show `rewrite`, then step through it. When does the set grow, and when does it stay the same?
7. Two addresses both leave joe. Why are they different mailboxes?
8. Could you drop every dot before splitting the address? Show `domain-dots`, then step through it. What did the domain lose?
9. What if a local name has two plus signs? Show `last-plus`, then step through it. Which plus sign should you cut at?

## Traps

- **Dropping the domain's dots.** Ask: "Are a.zone and az.one the same place?" Let them run `domain-dot-trap`.
- **Cutting at the last plus sign.** Ask which plus sign starts the ignored part. Let them run `plus-twice-trap`.
- **Dropping the domain.** Ask whether zed at two domains is one mailbox. Let them run `example-2`.
- **Counting without a set.** Ask what happens when the same address comes twice. Let them run `all-same`.

## Prerequisites

- Splitting a string at a character, and building a new one.
- Sets: adding an item, and reading the size.
