from itertools import product

LINES = {
    "rook": [(1, 0), (-1, 0), (0, 1), (0, -1)],
    "bishop": [(1, 1), (1, -1), (-1, 1), (-1, -1)],
    "queen": [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)],
}


def count_combinations(pieces: list[str], positions: list[list[int]]) -> int:
    # Wrong on purpose: only the squares where the pieces finish are compared, not the squares
    # they pass through on the way.
    options = []
    for piece, (r, c) in zip(pieces, positions):
        landings = [(r, c)]
        for dr, dc in LINES[piece]:
            for steps in range(1, 8):
                nr, nc = r + dr * steps, c + dc * steps
                if not (1 <= nr <= 8 and 1 <= nc <= 8):
                    break
                landings.append((nr, nc))
        options.append(landings)
    return sum(1 for combo in product(*options) if len(set(combo)) == len(combo))
