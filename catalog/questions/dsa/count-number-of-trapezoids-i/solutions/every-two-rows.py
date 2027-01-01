def count_trapezoids(points: list[list[int]]) -> int:
    MOD = 1_000_000_007
    rows: dict[int, int] = {}  # y-coordinate -> how many points share it
    for _, y in points:
        rows[y] = rows.get(y, 0) + 1
    ys = []
    sides = []  # sides[i] is how many sides row ys[i] gives
    for row in rows:
        count = rows[row]
        ys.append(row)
        sides.append(count * (count - 1) // 2)
    total = 0
    for i in range(len(ys) - 1):
        for j in range(i + 1, len(ys)):
            made = sides[i] * sides[j]
            total = (total + made) % MOD
    return total
