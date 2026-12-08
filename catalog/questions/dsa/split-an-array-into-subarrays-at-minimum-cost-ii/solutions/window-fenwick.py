def minimum_cost(nums: list[int], k: int, dist: int) -> int:
    # Piece 1 always starts at 0. The other k - 1 starts must lie in one run of dist + 1 indices,
    # so for each run we need the sum of its k - 1 cheapest values.
    values = nums[1:]
    m = len(values)
    rank = [0] * m
    for r, j in enumerate(sorted(range(m), key=lambda j: (values[j], j)), 1):
        rank[j] = r
    count = [0] * (m + 1)
    total = [0] * (m + 1)

    def change(j, sign):
        i = rank[j]
        while i <= m:
            count[i] += sign
            total[i] += sign * values[j]
            i += i & -i

    def cheapest(need):
        # Walk down the Fenwick tree to the longest prefix that holds `need` values.
        pos = got = acc = 0
        step = 1 << m.bit_length()
        while step:
            nxt = pos + step
            if nxt <= m and got + count[nxt] <= need:
                pos = nxt
                got += count[nxt]
                acc += total[nxt]
            step >>= 1
        return acc

    need = k - 1
    best = None
    for a in range(m - dist):
        if a == 0:
            for j in range(dist + 1):
                change(j, 1)
        else:
            change(a - 1, -1)
            change(a + dist, 1)
        cost = cheapest(need)
        if best is None or cost < best:
            best = cost
    return nums[0] + best
