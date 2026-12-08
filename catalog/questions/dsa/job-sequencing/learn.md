## Pattern

Pick the most valuable jobs first, and give each one the latest slot it can still use.

## Key insight

Each job needs one slot no later than its deadline. Taking jobs by profit, highest first, is safe if each job takes the latest free slot before its deadline. That leaves the early slots open for jobs with short deadlines. A slot that is taken can point to the slot before it, so finding a free slot becomes quick.

## Questions that lead there

1. Only one job runs per slot. Which slots does a job with deadline 1 need?
2. If you give a job the earliest free slot, what might that cost a later job?
3. Why does it help to take the most profitable jobs first?
4. Once a slot is taken, how could a search skip past it?
5. How many jobs can fit at all if every deadline is the same?

## Traps

- **Giving the earliest slot.** Ask: "The first job takes slot 1. Where does a job with deadline 1 go now?" Let them run `earliest-slot-trap`.
- **Counting jobs against deadlines.** Ask: "Does the count of jobs so far tell you which slots are free?" Let them run `count-check-trap`.
- **Ignoring ties in profit.** Let them run `profit-ties`, where every profit is the same and the count still has to be right.

## Prerequisites

- Sorting a list by a key.
- Simple union-find, or any way to skip over taken slots.
