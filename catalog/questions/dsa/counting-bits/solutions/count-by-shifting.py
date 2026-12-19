def count_bits(n: int) -> list[int]:
    ans = []
    for i in range(n + 1):
        count = 0
        x = i
        while x:
            count += x & 1  # add the lowest bit
            x >>= 1         # then drop it
        ans.append(count)
    return ans
