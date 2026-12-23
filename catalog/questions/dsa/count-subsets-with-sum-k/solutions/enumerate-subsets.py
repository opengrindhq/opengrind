MOD = 10**9 + 7


def count_subsets(arr: list[int], k: int) -> int:
    count = 0
    for mask in range(1 << len(arr)):
        # Each bit of mask says whether that position is in the subset.
        chosen = [i for i in range(len(arr)) if mask >> i & 1]
        s = sum(arr[i] for i in chosen)
        if s == k:
            count += 1
    return count % MOD
