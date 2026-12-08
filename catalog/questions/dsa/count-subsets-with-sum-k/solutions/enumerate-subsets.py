MOD = 10**9 + 7


def count_subsets(arr: list[int], k: int) -> int:
    total = 0
    for mask in range(1 << len(arr)):
        # Each bit of mask says whether that position is in the subset.
        s = sum(arr[i] for i in range(len(arr)) if mask >> i & 1)
        if s == k:
            total += 1
    return total % MOD
