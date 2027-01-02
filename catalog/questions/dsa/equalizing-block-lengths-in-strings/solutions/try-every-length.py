def min_additions(s: str) -> int:
    lengths = []
    i = 0
    while i < len(s):
        j = i
        while j < len(s) and s[j] == s[i]:
            j += 1
        lengths.append(j - i)
        i = j
    best = -1
    for target in range(1, len(s) + 1):
        total = 0
        fits = True
        for length in lengths:
            if length > target:
                # A block can't shrink, so this length is out of reach.
                fits = False
                break
            total += target - length
        if fits and (best == -1 or total < best):
            best = total
    return best
