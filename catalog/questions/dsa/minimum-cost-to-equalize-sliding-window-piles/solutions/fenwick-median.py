def min_cost_windows(heights: list[int], k: int) -> list[int]:
    size = 100_000
    count = [0] * (size + 1)
    total = [0] * (size + 1)

    def update(value: int, delta: int) -> None:
        i = value
        while i <= size:
            count[i] += delta
            total[i] += delta * value
            i += i & -i

    def prefix(value: int) -> tuple[int, int]:
        c = s = 0
        i = value
        while i > 0:
            c += count[i]
            s += total[i]
            i -= i & -i
        return c, s

    def kth_smallest(rank: int) -> int:
        pos = 0
        step = 1 << 16
        while step:
            nxt = pos + step
            if nxt <= size and count[nxt] < rank:
                pos = nxt
                rank -= count[nxt]
            step >>= 1
        return pos + 1

    result = []
    window_sum = 0
    target_rank = (k + 1) // 2
    for i, h in enumerate(heights):
        update(h, 1)
        window_sum += h
        if i >= k:
            old = heights[i - k]
            update(old, -1)
            window_sum -= old
        if i >= k - 1:
            m = kth_smallest(target_rank)
            c, s = prefix(m)
            result.append(m * c - s + (window_sum - s) - m * (k - c))
    return result
