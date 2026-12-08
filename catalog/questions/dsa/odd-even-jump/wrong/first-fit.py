def odd_even_jumps(arr: list[int]) -> int:
    # Wrong on purpose: each jump takes the nearest later index that passes the test,
    # instead of the one with the smallest (odd) or largest (even) value.
    n = len(arr)

    def nearest(i: int, odd: bool) -> int:
        for j in range(i + 1, n):
            passes = arr[j] >= arr[i] if odd else arr[j] <= arr[i]
            if passes:
                return j
        return -1

    next_odd = [nearest(i, True) for i in range(n)]
    next_even = [nearest(i, False) for i in range(n)]
    can_odd = [False] * n
    can_even = [False] * n
    can_odd[n - 1] = can_even[n - 1] = True
    for i in range(n - 2, -1, -1):
        if next_odd[i] >= 0:
            can_odd[i] = can_even[next_odd[i]]
        if next_even[i] >= 0:
            can_even[i] = can_odd[next_even[i]]
    return sum(can_odd)
