## Pattern

Start from a shape whose area you know, and track what each stretch does to the area.

## Key insight

An ellipse is a circle of radius 1 pulled `a` times as wide and `b` times as tall. Each pull multiplies every small piece of the area by the same amount, so it multiplies the whole area by that amount.

## Questions that lead there

1. Show `question`. What do `a` and `b` measure, and from where?
2. Why can't you just multiply a width by a height here?
3. Suppose you cut the ellipse into upright strips. What is the area of one thin strip, roughly? Show `cut-finer`, then step through it.
4. What happens to the sum as the strips get thinner? When is it safe to stop, and what would a very large ellipse cost?
5. Look at one strip's width and height. Where does `a` appear, and where does `b`? What is left in the sum without them?
6. What shape do you get when both lengths are 1? What is its area?
7. Pull that circle three times as wide. What happens to one small square inside it? Show `stretch`, then step through it.
8. Now pull it twice as tall. What happens to the same square, and to the whole area?
9. Does the rule change when a length is below 1, or when `b` is the longer one?

## Traps

- **Squaring one length.** Ask what happens to the area if only b changes. Let them run `unequal-axes-trap`.
- **Using the full width and height.** Ask what a is measured from. Let them run `example-2`: a circle of radius 1 should give about 3.14.
- **Averaging the two lengths into one radius.** Ask what area a very thin ellipse should have. Let them run `tall-thin`.
- **Typing 3.14 for π.** Ask how large the allowed error is. Let them run `circle-max`.

## Prerequisites

- The area of a circle.
- Decimal numbers in code, and the language's built-in value of π.
