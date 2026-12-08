## Pattern

Simulate a process that rotates a queue, then notice that only counts matter once the rotation stops changing anything.

## Key insight

Students who want the same kind of sandwich are interchangeable as far as that sandwich goes. So you only need to know how many want each kind. Once nobody left wants the sandwich on top, nothing else can change, so the process stops there.

## Questions that lead there

1. Follow the first student and the top sandwich. What happens next?
2. If the front student does not want the sandwich, do they stop the whole process?
3. When does the process end, and who is still in line then?
4. Does the position of each student in the line matter, or only what each one wants?
5. How many students of each kind are there, and how does that change as sandwiches are taken?

## Traps

- **Stopping at the first mismatch.** Ask what happens to the student who steps aside. Let them run `rotate-past-mismatch`.
- **Comparing totals.** Ask whether the order of the sandwiches on the stack changes who gets stuck. Let them run `stuck-after-kind-runs-out`.

## Prerequisites

- Queues and stacks as simple lists.
- Counting items of each kind in one pass.
