from bisect import bisect_right


def k_increasing(arr: list[int], k: int) -> int:
    n = len(arr)
    kept = 0
    for start in range(k):
        # The positions start, start + k, ... form one chain that must not go down.
        ends = []  # ends[m]: the smallest last value of m + 1 kept values
        for i in range(start, n, k):
            x = arr[i]
            place = bisect_right(ends, x)  # the first end bigger than x
            if place == len(ends):
                ends.append(x)
            else:
                ends[place] = x
        kept += len(ends)
    return n - kept
