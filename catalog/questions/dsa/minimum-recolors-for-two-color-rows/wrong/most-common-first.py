from collections import Counter


def min_recolors(grid: list[list[str]]) -> int:
    # Wrong on purpose: the most common color in each row always goes on the even positions.
    total = 0
    for row in grid:
        top = [c for c, _ in Counter(row).most_common(2)]
        a = top[0]
        b = top[1] if len(top) > 1 else None
        total += sum(1 for i, ch in enumerate(row) if ch != (a if i % 2 == 0 else b))
    return total
