from itertools import product

LINES = {
    "rook": [(1, 0), (-1, 0), (0, 1), (0, -1)],
    "bishop": [(1, 1), (1, -1), (-1, 1), (-1, -1)],
    "queen": [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)],
}


def count_combinations(pieces: list[str], positions: list[list[int]]) -> int:
    # Each piece has its own choices: stay put, or travel along one of its lines to a square on the board.
    # A choice is kept as its path (the square it stands on at seconds 0 to 7) and its number of steps.
    options = []
    for piece, (r, c) in zip(pieces, positions):
        choices = [([(r, c)] * 8, 0)]
        for dr, dc in LINES[piece]:
            for steps in range(1, 8):
                nr, nc = r + dr * steps, c + dc * steps
                if not (1 <= nr <= 8 and 1 <= nc <= 8):
                    break
                path = [(r + dr * min(t, steps), c + dc * min(t, steps)) for t in range(8)]
                choices.append((path, steps))
        options.append(choices)
    count = 0
    for combo in product(*options):
        horizon = max(steps for _, steps in combo)
        # Every second up to the last arrival, the pieces must stand on different squares.
        if all(len({path[t] for path, _ in combo}) == len(combo) for t in range(1, horizon + 1)):
            count += 1
    return count
