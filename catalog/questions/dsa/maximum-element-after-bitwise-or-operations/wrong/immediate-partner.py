def max_after_or(a: list[int]) -> int:
    # Wrong on purpose: each element takes in only the element two places back, never the chain.
    best = max(a)
    for i in range(2, len(a)):
        reach = a[i] | a[i - 2]
        best = max(best, reach)
    return best
