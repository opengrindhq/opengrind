def min_remaining_length(nums: list[int]) -> int:
    n = len(nums)
    # A stretch [l][r] is the values at places l to r - 1. It is empty when l == r.
    # clears[l][r]: the whole stretch can be deleted. An empty stretch always can.
    # triple[l][r]: the stretch clears with its first and last value in the same triple.
    clears = [[False] * (n + 1) for _ in range(n + 1)]
    triple = [[False] * (n + 1) for _ in range(n + 1)]
    for l in range(n + 1):
        clears[l][l] = True
    for length in range(3, n + 1):
        for l in range(n - length + 1):
            r = l + length
            first, last = nums[l], nums[r - 1]
            for m in range(l + 1, r - 1):
                if 2 * nums[m] == first + last:
                    emptied = clears[l + 1][m] and clears[m + 1][r - 1]  # both gaps go before the triple
                    if emptied:
                        triple[l][r] = True
                        break
        for l in range(n - length + 1):
            r = l + length
            for p in range(l + 3, r + 1):
                if triple[l][p] and clears[p][r]:  # the first value's triple, then the rest
                    clears[l][r] = True
                    break
    # kept[i]: the fewest values left from the first i.
    kept = [0]
    for i in range(1, n + 1):
        kept.append(kept[i - 1] + 1)  # the value at place i - 1 stays
        for j in range(i):
            if clears[j][i]:
                kept[i] = min(kept[i], kept[j])
    return kept[n]
