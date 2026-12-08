def odd_even_jumps(arr: list[int]) -> int:
    # Wrong on purpose: when several later indices hold the best value, the jump takes the largest index
    # instead of the smallest.
    n = len(arr)

    def pick(i: int, odd: bool) -> int:
        best = -1
        for j in range(i + 1, n):
            ok = arr[j] >= arr[i] if odd else arr[j] <= arr[i]
            if not ok:
                continue
            if best < 0:
                best = j
            elif odd and arr[j] <= arr[best]:
                best = j
            elif not odd and arr[j] >= arr[best]:
                best = j
        return best

    next_odd = [pick(i, True) for i in range(n)]
    next_even = [pick(i, False) for i in range(n)]
    can_odd = [False] * n
    can_even = [False] * n
    can_odd[n - 1] = can_even[n - 1] = True
    for i in range(n - 2, -1, -1):
        if next_odd[i] >= 0:
            can_odd[i] = can_even[next_odd[i]]
        if next_even[i] >= 0:
            can_even[i] = can_odd[next_even[i]]
    return sum(can_odd)
