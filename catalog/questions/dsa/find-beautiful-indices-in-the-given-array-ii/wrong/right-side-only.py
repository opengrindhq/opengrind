def beautiful_indices(s, a, b, k):
    starts_a = [i for i in range(len(s) - len(a) + 1) if s[i:i + len(a)] == a]
    starts_b = [j for j in range(len(s) - len(b) + 1) if s[j:j + len(b)] == b]
    result = []
    for i in starts_a:
        # Only looks at b starting at or after i, and forgets b starting to the left.
        nxt = next((j for j in starts_b if j >= i), None)
        if nxt is not None and nxt - i <= k:
            result.append(i)
    return result
