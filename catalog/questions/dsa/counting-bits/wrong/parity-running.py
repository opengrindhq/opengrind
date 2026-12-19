def count_bits(n: int) -> list[int]:
    # Wrong on purpose: each count is the previous one, plus one only when the number is odd.
    ans = [0] * (n + 1)
    for i in range(1, n + 1):
        low = i & 1
        ans[i] = ans[i - 1] + low
    return ans
