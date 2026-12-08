def beautiful_indices(s, a, b, k):
    starts_a = [i for i in range(len(s) - len(a) + 1) if s[i:i + len(a)] == a]
    starts_b = [j for j in range(len(s) - len(b) + 1) if s[j:j + len(b)] == b]
    return [i for i in starts_a if any(abs(i - j) <= k for j in starts_b)]
