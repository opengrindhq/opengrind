from dataclasses import dataclass
from itertools import product

LINES = {
    "rook": [(1, 0), (-1, 0), (0, 1), (0, -1)],
    "bishop": [(1, 1), (1, -1), (-1, 1), (-1, -1)],
    "queen": [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)],
}


@dataclass
class Choice:
    path: list  # the square the piece stands on at seconds 0 to 7
    steps: int  # how many seconds it travels before it stops


def count_combinations(pieces: list[str], positions: list[list[int]]) -> int:
    # Each piece has its own choices: stay put, or travel along one of its lines to a square on the board.
    options = []
    for piece, (r, c) in zip(pieces, positions):
        choices = [Choice([(r, c)] * 8, 0)]
        for dr, dc in LINES[piece]:
            # How many squares this line has before the edge of the board.
            reach = sum(1 for k in range(1, 8) if 1 <= r + dr * k <= 8 and 1 <= c + dc * k <= 8)
            choices += [
                Choice([(r + dr * min(t, steps), c + dc * min(t, steps)) for t in range(8)], steps)
                for steps in range(1, reach + 1)
            ]
        options.append(choices)

    # Fix a choice for every piece but the last, then go through the last piece's choices.
    count = 0
    for others in product(*options[:-1]):
        # For each combination, the first second at which two pieces share a square, or 0 if they never do.
        # Nothing moves after the last arrival, so the check stops there.
        clashes = [
            next((t for t in range(1, max(choice.steps for choice in chosen) + 1)
                  if len({choice.path[t] for choice in chosen}) < len(chosen)), 0)
            for chosen in ((*others, last) for last in options[-1])
        ]
        fine = clashes.count(0)
        count += fine
    return count
