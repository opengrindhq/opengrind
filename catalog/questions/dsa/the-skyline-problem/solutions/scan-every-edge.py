def get_skyline(buildings: list[list[int]]) -> list[list[int]]:
    keys = []
    edges = sorted({edge for left, right, _ in buildings for edge in (left, right)})
    for x in edges:
        # A building stands from its left edge up to, but not at, its right edge.
        standing = [h for left, right, h in buildings if left <= x < right]
        height = max(standing, default=0)
        if not keys or keys[-1][1] != height:
            keys.append([x, height])
    return keys
