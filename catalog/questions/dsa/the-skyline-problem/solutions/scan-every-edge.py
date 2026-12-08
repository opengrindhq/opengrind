def get_skyline(buildings: list[list[int]]) -> list[list[int]]:
    keys = []
    for x in sorted({edge for left, right, _ in buildings for edge in (left, right)}):
        height = max((h for left, right, h in buildings if left <= x < right), default=0)
        if not keys or keys[-1][1] != height:
            keys.append([x, height])
    return keys
