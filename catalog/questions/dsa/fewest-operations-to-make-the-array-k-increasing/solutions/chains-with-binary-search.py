from bisect import bisect_right


def k_increasing(arr: list[int], k: int) -> int:
    kept = 0
    for start in range(k):
        # The positions start, start + k, ... form one chain that must not go down.
        tails = []  # tails[j] is the smallest last value of a kept run of length j + 1
        for x in arr[start::k]:
            j = bisect_right(tails, x)
            if j == len(tails):
                tails.append(x)
            else:
                tails[j] = x
        kept += len(tails)
    return len(arr) - kept
