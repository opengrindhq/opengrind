def minimum_cost(nums: list[int]) -> int:
    best = None
    for length in range(1, 10):
        half_len = (length + 1) // 2
        for half in range(10 ** (half_len - 1), 10 ** half_len):
            s = str(half)
            y = int(s + (s[:-1] if length % 2 else s)[::-1])
            cost = sum(abs(x - y) for x in nums)
            if best is None or cost < best:
                best = cost
    return best
