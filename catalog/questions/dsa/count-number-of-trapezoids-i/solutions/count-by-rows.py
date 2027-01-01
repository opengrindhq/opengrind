def count_trapezoids(points: list[list[int]]) -> int:
    MOD = 1_000_000_007
    rows: dict[int, int] = {}  # y-coordinate -> how many points share it
    for _, y in points:
        rows[y] = rows.get(y, 0) + 1
    total = 0
    seen = 0  # sides on the rows already passed
    for row in rows:
        count = rows[row]
        sides = count * (count - 1) // 2
        made = sides * seen
        total = (total + made) % MOD
        seen += sides
    return total
