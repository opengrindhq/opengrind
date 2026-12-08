## Pattern

Try the single change that helps most, and check whether any change helps at all.

## Key insight

Position decides the size of a number. Turning a six into a nine raises the number, and the higher the position, the bigger the gain. Turning a nine into a six always lowers it. So only the sixes matter, and the best six to change is the one with the biggest place value, which is the leftmost one.

## Questions that lead there

1. If you change a single digit, which direction makes the number bigger?
2. Does a six in the thousands place gain more than a six in the ones place? Why?
3. Given that, which six should you pick if there are several?
4. What if there are no sixes at all? What should you return?
5. Could changing a second digit ever help, given the rule?

## Traps

- **Changing the rightmost six.** Ask: "Which six adds the most to the value?" Let them run `rightmost-trap`.
- **Changing every six.** Ask: "The rule says at most one digit. What happens to the others?" Let them run `flip-all-trap`.
- **Forgetting the no-change case.** Ask: "What if the number already has no sixes?" Let them run `all-nines`.

## Prerequisites

- Place value in decimal numbers.
- Converting between numbers and digit strings, if you use strings.
