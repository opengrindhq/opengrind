def min_reorder(n: int, connections: list[list[int]]) -> int:
    # Mistake: a road is only fine if it ends at city 0.
    return sum(1 for a, b in connections if b != 0)
