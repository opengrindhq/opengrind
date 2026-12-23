def shortest_common_supersequence(str1: str, str2: str) -> str:
    n, m = len(str1), len(str2)
    # shared[i][j] is the most letters str1[i:] and str2[j:] can share in order.
    shared = [[0] * (m + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for j in range(m - 1, -1, -1):
            a, b = str1[i], str2[j]
            if a == b:
                corner = shared[i + 1][j + 1]
                most = corner + 1
            else:
                below, right = shared[i + 1][j], shared[i][j + 1]
                most = max(below, right)
            shared[i][j] = most
    out = []
    i = j = 0
    while i < n and j < m:
        a, b = str1[i], str2[j]
        if a == b:
            out.append(a)
            i += 1
            j += 1
        else:
            below, right = shared[i + 1][j], shared[i][j + 1]
            if below >= right:
                out.append(a)
                i += 1
            else:
                out.append(b)
                j += 1
    # At most one of the two words has letters left.
    rest = str1[i:] + str2[j:]
    out.extend(rest)
    return "".join(out)
