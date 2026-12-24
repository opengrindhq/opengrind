from bisect import bisect_left, bisect_right, insort


def odd_even_jumps(arr: list[int]) -> int:
    n = len(arr)
    # Walk from right to left. `values` holds the distinct values to the right of the current index,
    # sorted. `first` maps each one to the smallest index that holds it.
    values: list[int] = []
    first: dict[int, int] = {}
    next_odd = [-1] * n  # -1 means no jump
    next_even = [-1] * n
    for i in range(n - 1, -1, -1):
        v = arr[i]
        up = bisect_left(values, v)  # smallest value >= v
        odd_to = first[values[up]] if up < len(values) else -1
        down = bisect_right(values, v) - 1  # largest value <= v
        even_to = first[values[down]] if down >= 0 else -1
        next_odd[i] = odd_to
        next_even[i] = even_to
        if v not in first:
            insort(values, v)
        first[v] = i  # i is smaller than every index stored so far
    # can_odd[i]: a walk about to make an odd jump from i reaches the end. can_even works the same way.
    can_odd = [False] * n
    can_even = [False] * n
    can_odd[n - 1] = can_even[n - 1] = True
    for start in range(n - 2, -1, -1):
        after_odd, after_even = next_odd[start], next_even[start]
        can_odd[start] = after_odd >= 0 and can_even[after_odd]
        can_even[start] = after_even >= 0 and can_odd[after_even]
    good = sum(can_odd)  # the first jump is always an odd one
    return good
