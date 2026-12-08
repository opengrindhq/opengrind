def z_function(text: str) -> list[int]:
    n = len(text)
    z = [0] * n
    left = right = 0
    for i in range(1, n):
        if i < right:
            z[i] = min(right - i, z[i - left])
        while i + z[i] < n and text[z[i]] == text[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    return z


def min_starting_index(s: str, pattern: str) -> int:
    n, m = len(s), len(pattern)
    # from_left[i]: how many letters from the front of pattern match s starting at i (at most m).
    from_left = z_function(pattern + "#" + s)[m + 1:]
    # from_right[r]: how many letters from the back of pattern match s ending at n - 1 - r (at most m).
    from_right = z_function(pattern[::-1] + "#" + s[::-1])[m + 1:]
    for i in range(n - m + 1):
        matched = from_left[i]
        if matched >= m:
            return i
        end = i + m - 1
        if from_right[n - 1 - end] >= m - matched - 1:
            return i
    return -1
