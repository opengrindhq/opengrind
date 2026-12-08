MOD = 10**9 + 7


def count_partitions(arr: list[int], diff: int) -> int:
    total = sum(arr)
    count = 0
    for mask in range(1 << len(arr)):
        # Each bit of mask says whether that position is in S1.
        s1 = sum(arr[i] for i in range(len(arr)) if mask >> i & 1)
        if s1 - (total - s1) == diff:
            count += 1
    return count % MOD
