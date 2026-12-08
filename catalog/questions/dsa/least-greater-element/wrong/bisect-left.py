import bisect


def least_greater_element(arr: list[int]) -> list[int]:
    # Wrong on purpose: bisect_left lands on an equal value, so equal values count as greater.
    seen = []
    result = [-1] * len(arr)
    for i in range(len(arr) - 1, -1, -1):
        k = bisect.bisect_left(seen, arr[i])
        if k < len(seen):
            result[i] = seen[k]
        bisect.insort(seen, arr[i])
    return result
