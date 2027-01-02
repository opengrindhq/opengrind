def min_starting_index(s: str, pattern: str) -> int:
    n, m = len(s), len(pattern)
    line = pattern + "#" + s
    size = len(line)
    z = [0] * size
    left = right = 0  # the box: the match found so far that reaches furthest right
    for i in range(1, size):
        known = 0
        if i < right:
            twin = i - left  # the same place in the front of line
            room = right - i  # letters left in the box
            known = min(room, z[twin])
        z[i] = known
        while i + z[i] < size and line[z[i]] == line[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    for start in range(n - m + 1):
        front = z[m + 1 + start]  # letters that agree before the first difference
        k = front + 1  # forgive that one letter and read on
        while k < m and s[start + k] == pattern[k]:
            k += 1
        if k >= m:
            return start
    return -1
