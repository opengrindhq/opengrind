from collections import Counter


def remove_stones(stones: list[list[int]]) -> int:
    # Wrong on purpose: every stone with a partner is counted, though one stone of each pair must stay.
    rows = Counter(x for x, _ in stones)
    cols = Counter(y for _, y in stones)
    return sum(1 for x, y in stones if rows[x] > 1 or cols[y] > 1)
