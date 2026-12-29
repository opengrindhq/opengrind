def min_operations(s: str) -> int:
    # Wrong on purpose: copies the twin's match length even when it runs past the end of the box.
    n = len(s)
    # z[i]: how many letters, reading on from position i, agree with the front of s.
    z = [0] * n
    if n > 0:
        z[0] = n
    left = right = 0  # the box: the match found so far that reaches furthest right
    for i in range(1, n):
        known = 0
        if i < right:
            twin = i - left  # the same place in the front of s
            known = z[twin]
        z[i] = known
        while i + z[i] < n and s[z[i]] == s[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    best = [0] * (n + 1)  # best[k]: the fewest moves that build the first k letters
    for length in range(1, n + 1):
        appended = best[length - 1] + 1
        best[length] = appended
        half = length // 2
        extra = length % 2  # 1 when the length is odd
        if extra == 0 and z[half] >= half:
            doubled = best[half] + 1
            best[length] = min(appended, doubled)
    return best[n]
