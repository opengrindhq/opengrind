## Pattern

Draw a few small cases, find what decides them, and turn that into a short rule by cases. Here the rule depends on whether the count is even or odd.

## Key insight

Mark where the slices meet the edge. A cut can make two borders only when two marks face each other, and half a turn is n / 2 marks. So every mark has one facing it when n is even, and none has when n is odd.

## Questions that lead there

1. Show `question`. What are the two kinds of cut, and how many slices do we want here?
2. Where must the borders between equal slices lie? How many are there for six slices?
3. How many of those borders can one cut make at most? When does it make that many?
4. Say you go round the marks and cut wherever no cut has reached. What happens at mark 3? Show `rim-even`, then step through it.
5. How many marks is half a turn with five marks? Where does a cut from mark 0 come out?
6. Show `rim-odd`, then step through it. Why must each cut stop at the centre?
7. Did any count need some cuts straight across and some from the centre? Could it?
8. So what is the only thing we need to know about n? Show `half-turn`, one circle at a time.
9. What does your rule return for one slice? Is that right?

## Traps

- **Halving every count.** Ask: "How many slices can three cuts make at most?" Let them run `seven-slices`.
- **Forgetting the single slice.** The odd rule gives 1. Ask what one cut from the centre does to a whole circle. Let them run `one-slice`.
- **Rounding the half up for odd counts.** It hopes one shorter cut can fix the odd slice. Ask them to draw five equal slices with two cuts across. Let them run `five-slices`.

## Prerequisites

- Telling even numbers from odd ones with a remainder.
- A full turn split into equal angles.
