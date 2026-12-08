## Search the squares in rounds of rolls

Think of each square as a place you can stand on. A roll moves you from a square to one of the six squares ahead of it. A snake or ladder is not a move of its own: it applies when you land on the square that holds it, and it takes you straight to its destination. Only one snake or ladder applies per roll.

Search in rounds. Round 0 is square 1. Round 1 holds every square you can land on from square 1, after its snake or ladder has been applied. Round 2 holds every new square reachable from round 1, and so on. The first round that contains square n² gives the answer, because each round is one more roll.

Walk through example 1, a 3 by 3 board where square 2 is a ladder up to 8 and square 7 is a snake down to 1:

- Round 0 is square 1.
- Round 1 comes from moves of 1 to 6. Squares 2 to 7 are reached, and square 2 is a ladder to 8. Square 7 is a snake back to 1, which is already known. The new squares are 8, 3, 4, 5 and 6.
- Round 2 comes from those squares. From square 8, a roll of 1 reaches square 9, the last square. The answer is 2.

Keep a list of rounds in order and mark each square once. Every square is handled once, and each one tries at most six rolls. With n² squares, time is O(n²) and the extra space is O(n²). On a 20 by 20 board, that is at most 400 squares.
