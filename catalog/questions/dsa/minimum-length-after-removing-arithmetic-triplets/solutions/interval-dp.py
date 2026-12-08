def min_remaining_length(nums: list[int]) -> int:
    n = len(nums)
    # rem[l][r]: nums[l:r] can be removed completely (half-open; an empty stretch always can).
    # g[l][r]: the triple that removes nums[l] ends exactly at nums[r - 1].
    rem = [[False] * (n + 1) for _ in range(n + 1)]
    g = [[False] * (n + 1) for _ in range(n + 1)]
    for l in range(n + 1):
        rem[l][l] = True
    for length in range(3, n + 1):
        for l in range(n - length + 1):
            r = l + length
            a, b = nums[l], nums[r - 1]
            g[l][r] = any(2 * nums[m] == a + b and rem[l + 1][m] and rem[m + 1][r - 1]
                          for m in range(l + 1, r - 1))
        for l in range(n - length + 1):
            r = l + length
            rem[l][r] = any(g[l][p] and rem[p][r] for p in range(l + 3, r + 1))
    kept = [0] * (n + 1)
    for i in range(1, n + 1):
        kept[i] = kept[i - 1] + 1
        for j in range(i):
            if rem[j][i]:
                kept[i] = min(kept[i], kept[j])
    return kept[n]
