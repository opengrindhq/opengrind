from bisect import bisect_left, bisect_right, insort


def odd_even_jumps(arr: list[int]) -> int:
    n = len(arr)
    # Walk from right to left. `values` holds the distinct values to the right of the current index,
    # sorted. `first` maps each one to the smallest index that holds it.
    values: list[int] = []
    first: dict[int, int] = {}
    next_odd = [-1] * n
    next_even = [-1] * n
    for i in range(n - 1, -1, -1):
        v = arr[i]
        pos = bisect_left(values, v)  # smallest value >= v
        if pos < len(values):
            next_odd[i] = first[values[pos]]
        pos = bisect_right(values, v) - 1  # largest value <= v
        if pos >= 0:
            next_even[i] = first[values[pos]]
        if v not in first:
            insort(values, v)
        first[v] = i  # i is smaller than every index stored so far
    # can_odd[i]: a walk about to make an odd jump from i reaches the end. can_even works the same way.
    can_odd = [False] * n
    can_even = [False] * n
    can_odd[n - 1] = can_even[n - 1] = True
    for i in range(n - 2, -1, -1):
        if next_odd[i] >= 0:
            can_odd[i] = can_even[next_odd[i]]
        if next_even[i] >= 0:
            can_even[i] = can_odd[next_even[i]]
    return sum(can_odd)
