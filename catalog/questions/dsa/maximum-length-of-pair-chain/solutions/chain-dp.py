def find_longest_chain(pairs: list[list[int]]) -> int:
    ordered = sorted(pairs, key=lambda p: p[1])
    # best[i]: the most pairs in a chain whose last pair is ordered[i].
    best = [0] * len(ordered)
    longest = 0
    for i, (left, right) in enumerate(ordered):
        before = 0  # the longest chain that ends before this pair starts
        for j in range(i):
            if ordered[j][1] < left:
                before = max(before, best[j])
        best[i] = before + 1
        longest = max(longest, best[i])
    return longest
