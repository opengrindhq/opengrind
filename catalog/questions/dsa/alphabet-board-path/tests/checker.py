# Many key sequences are right, so an answer is judged by whether it builds the target in the fewest keys.
MOVES = {"U": (-1, 0), "D": (1, 0), "L": (0, -1), "R": (0, 1)}


def exists(r, c) -> bool:
    # Rows 0 to 4 hold five letters each; row 5 holds only z, in column 0.
    return 0 <= c <= 4 and 0 <= r <= 5 and r * 5 + c <= 25


def check(args, expected, actual) -> bool:
    if not isinstance(actual, str) or len(actual) != len(expected):
        return False
    r = c = 0
    built = []
    for key in actual:
        if key == "!":
            built.append(chr(ord("a") + r * 5 + c))
        elif key in MOVES:
            dr, dc = MOVES[key]
            r, c = r + dr, c + dc
            if not exists(r, c):
                return False
        else:
            return False
    return "".join(built) == args["target"]
