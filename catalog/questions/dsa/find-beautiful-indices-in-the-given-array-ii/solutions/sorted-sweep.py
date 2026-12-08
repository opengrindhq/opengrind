def beautiful_indices(s, a, b, k):
    starts_a = find_all(s, a)
    starts_b = find_all(s, b)
    result = []
    lo = 0
    for i in starts_a:
        # Starts of b that are too far to the left of i can't help this one or any later i.
        while lo < len(starts_b) and starts_b[lo] < i - k:
            lo += 1
        if lo < len(starts_b) and starts_b[lo] <= i + k:
            result.append(i)
    return result


def find_all(text, pat):
    m = len(pat)
    pi = [0] * m
    k = 0
    for q in range(1, m):
        while k and pat[q] != pat[k]:
            k = pi[k - 1]
        if pat[q] == pat[k]:
            k += 1
        pi[q] = k
    found = []
    k = 0
    for pos, ch in enumerate(text):
        while k and ch != pat[k]:
            k = pi[k - 1]
        if ch == pat[k]:
            k += 1
        if k == m:
            found.append(pos - m + 1)
            k = pi[k - 1]
    return found
