def count_occurrences(text: str, pattern: str) -> int:
    s = pattern + "#" + text
    n = len(s)
    m = len(pattern)
    z = [0] * n
    left = right = 0  # the box: the match found so far that reaches furthest right
    for i in range(1, n):
        known = 0
        if i < right:
            twin = i - left  # the same place in the front of s
            room = right - i  # letters left in the box
            known = min(room, z[twin])
        z[i] = known
        while i + z[i] < n and s[z[i]] == s[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    count = 0
    for i in range(m + 1, n):
        if z[i] >= m:
            count += 1
    return count
