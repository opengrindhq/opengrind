from itertools import product


def tallest_billboard(rods: list[int]) -> int:
    best = 0
    # Each rod goes on the first post, on the second post, or on neither.
    for choice in product((0, 1, 2), repeat=len(rods)):
        first = sum(rod for rod, c in zip(rods, choice) if c == 1)
        second = sum(rod for rod, c in zip(rods, choice) if c == 2)
        if first == second:
            best = max(best, first)
    return best
