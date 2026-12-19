def count_bits(n: int) -> list[int]:
    ans = [0] * (n + 1)
    for i in range(1, n + 1):
        half = i >> 1   # i with its last bit dropped: smaller, so its count is already in ans
        low = i & 1     # the last bit that was dropped
        count = ans[half] + low
        ans[i] = count
    return ans
