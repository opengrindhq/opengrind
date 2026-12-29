import sys


def count_paths(w: int, h: int, a: int, b: int) -> list[int]:
    mod = 1_000_000_007
    # A path of w cells nests w calls deep.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), w + 100))

    def walk(x: int, y: int, seen: bool) -> list[int]:
        # Of the paths from (x, y) to the end: how many there are, and how many visit (a, b).
        seen = seen or (x == a and y == b)
        if x == w - 1:
            ended = 1 if y == 0 else 0  # only row 0 is the end
            return [ended, ended if seen else 0]
        total = 0
        through = 0
        for step in (-1, 0, 1):
            next_y = y + step
            if 0 <= next_y < h:
                found = walk(x + 1, next_y, seen)
                total += found[0]
                through += found[1]
        return [total % mod, through % mod]

    answer = walk(0, 0, False)
    return answer
