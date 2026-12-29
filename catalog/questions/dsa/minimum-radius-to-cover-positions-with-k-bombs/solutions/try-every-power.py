def min_radius(positions: list[int], k: int) -> int:
    pts = sorted(positions)
    n = len(pts)
    r = 0
    while True:
        count = 0
        i = 0
        while i < n:
            first = pts[i]  # the leftmost enemy still standing
            bomb = first + r  # as far right as a bomb can go and still hit it
            count += 1
            reach = bomb + r
            while i < n and pts[i] <= reach:
                i += 1
        if count <= k:
            return r
        r += 1
