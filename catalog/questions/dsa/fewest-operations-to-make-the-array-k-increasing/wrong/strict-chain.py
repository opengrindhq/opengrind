from bisect import bisect_left


def k_increasing(arr: list[int], k: int) -> int:
    # Wrong on purpose: a value equal to the one before it in its chain is treated as a break.
    kept = 0
    for start in range(k):
        tails = []
        for x in arr[start::k]:
            j = bisect_left(tails, x)
            if j == len(tails):
                tails.append(x)
            else:
                tails[j] = x
        kept += len(tails)
    return len(arr) - kept
