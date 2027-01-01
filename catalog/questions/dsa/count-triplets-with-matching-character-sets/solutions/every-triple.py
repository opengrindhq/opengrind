def count_matching_triplets(s: str) -> int:
    n = len(s)
    total = 0
    for m in range(1, n):  # the right piece starts at m, so j = m - 1
        left = 0  # the letters of s[i..m-1], one bit each
        for i in range(m - 1, -1, -1):
            left |= 1 << (ord(s[i]) - ord('a'))
            right = 0  # the letters of s[m..k], one bit each
            for k in range(m, n):
                right |= 1 << (ord(s[k]) - ord('a'))
                if left == right:
                    total += 1
    return total
