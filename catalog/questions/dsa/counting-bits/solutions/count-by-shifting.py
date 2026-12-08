def count_bits(n: int) -> list[int]:
    ans = []
    for i in range(n + 1):
        count = 0
        x = i
        while x:
            count += x & 1
            x >>= 1
        ans.append(count)
    return ans
