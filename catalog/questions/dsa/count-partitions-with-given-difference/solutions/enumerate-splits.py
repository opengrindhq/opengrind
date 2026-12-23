MOD = 10**9 + 7


def count_partitions(arr: list[int], diff: int) -> int:
    n = len(arr)
    count = 0
    for mask in range(1 << n):
        # Bit i of mask says whether position i is in S1.
        first = [arr[i] for i in range(n) if mask >> i & 1]
        second = [arr[i] for i in range(n) if not mask >> i & 1]
        first_sum = sum(first)
        second_sum = sum(second)
        gap = first_sum - second_sum
        if gap == diff:
            count += 1
    return count % MOD
