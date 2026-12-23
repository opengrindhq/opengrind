def remove_stones(stones: list[list[int]]) -> int:
    seen = set()
    removed = 0
    for start in range(len(stones)):
        if start in seen:
            continue
        seen.add(start)
        group = [start]  # in the order found; it grows while we go through it
        for current in group:
            x, y = stones[current]
            for other, (row, col) in enumerate(stones):
                if other not in seen and (row == x or col == y):
                    seen.add(other)
                    group.append(other)
        # Taken off last found first, every stone but the start still has its finder.
        removed += len(group) - 1
    return removed
