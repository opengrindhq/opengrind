def find_permutation(s: str) -> list[int]:
    n = len(s) + 1
    perm = list(range(1, n + 1))
    i = 0
    while i < n - 1:
        if s[i] == "D":
            j = i
            while j < n - 1 and s[j] == "D":
                j += 1
            # Wrong on purpose: the slice stops one position short, so the last number of the run is not turned round.
            perm[i:j] = list(reversed(perm[i:j]))
            i = j
        else:
            i += 1
    return perm
