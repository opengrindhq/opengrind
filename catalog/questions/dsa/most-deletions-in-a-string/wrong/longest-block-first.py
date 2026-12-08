def max_delete_operations(s):
    count = 0
    while s:
        best = 0
        for i in range(1, len(s) // 2 + 1):
            if s[:i] == s[i:2 * i]:
                best = i
        count += 1
        s = s[best:] if best else ""
    return count
