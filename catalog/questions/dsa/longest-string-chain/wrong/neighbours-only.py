def longest_str_chain(words):
    # Wrong on purpose: only neighbours in length order are ever compared.
    ordered = sorted(words, key=len)
    best = run = 1
    for prev, cur in zip(ordered, ordered[1:]):
        if len(cur) == len(prev) + 1 and any(cur[:i] + cur[i + 1:] == prev for i in range(len(cur))):
            run += 1
        else:
            run = 1
        best = max(best, run)
    return best
