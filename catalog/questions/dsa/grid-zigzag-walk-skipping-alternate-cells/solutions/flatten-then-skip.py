def zigzag_traversal(grid: list[list[int]]) -> list[int]:
    walk = []
    for r in range(len(grid)):
        walk.extend(grid[r] if r % 2 == 0 else grid[r][::-1])
    kept = []
    for i in range(0, len(walk), 2):
        kept.append(walk[i])
    return kept
