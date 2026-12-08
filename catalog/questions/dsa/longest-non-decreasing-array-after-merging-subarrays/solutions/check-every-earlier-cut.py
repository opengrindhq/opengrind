def longest_nondecreasing_length(nums):
    n = len(nums)
    prefix = [0] * (n + 1)
    for i, v in enumerate(nums):
        prefix[i + 1] = prefix[i] + v
    pieces = [0] * (n + 1)
    last = [0] * (n + 1)
    for i in range(1, n + 1):
        best = (-1, -1)
        for j in range(i):
            if prefix[i] - prefix[j] >= last[j]:
                best = max(best, (pieces[j], prefix[j]))
        pieces[i] = best[0] + 1
        last[i] = prefix[i] - best[1]
    return pieces[n]
