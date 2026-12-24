def find_occurrences(text, pattern):
    n, m = len(text), len(pattern)
    found = []
    for i in range(n - m + 1):
        j = 0
        while j < m and text[i + j] == pattern[j]:
            j += 1
        if j == m:
            found.append(i)
    return found
