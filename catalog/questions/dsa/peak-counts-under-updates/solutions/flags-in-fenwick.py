def count_of_peaks(nums: list[int], queries: list[list[int]]) -> list[int]:
    n = len(nums)
    values = list(nums)
    flags = [0] * n
    tree = [0] * (n + 1)

    def add(pos: int, delta: int) -> None:
        i = pos + 1
        while i <= n:
            tree[i] += delta
            i += i & -i

    def prefix(pos: int) -> int:
        # Sum of the peak flags at indices 0 through pos.
        total = 0
        i = pos + 1
        while i > 0:
            total += tree[i]
            i -= i & -i
        return total

    def is_peak(i: int) -> bool:
        return values[i - 1] < values[i] > values[i + 1]

    for i in range(1, n - 1):
        if is_peak(i):
            flags[i] = 1
            add(i, 1)

    answer = []
    for kind, a, b in queries:
        if kind == 1:
            count = 0
            # With no index strictly inside the range, there is nothing to count.
            if b - a >= 2:
                up_to_end = prefix(b - 1)
                up_to_start = prefix(a)
                count = up_to_end - up_to_start
            answer.append(count)
        else:
            values[a] = b
            # Only the changed index and its two neighbours can change status.
            for i in (a - 1, a, a + 1):
                if 0 < i < n - 1:
                    now = 1 if is_peak(i) else 0
                    change = now - flags[i]
                    if change != 0:
                        flags[i] = now
                        add(i, change)
    return answer
