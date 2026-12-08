def shortest_common_supersequence(str1: str, str2: str) -> str:
    n, m = len(str1), len(str2)
    # shared[i][j] is the longest run str1[i:] and str2[j:] can share in order.
    shared = [[0] * (m + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for j in range(m - 1, -1, -1):
            if str1[i] == str2[j]:
                shared[i][j] = shared[i + 1][j + 1] + 1
            else:
                shared[i][j] = max(shared[i + 1][j], shared[i][j + 1])
    out = []
    i = j = 0
    while i < n and j < m:
        if str1[i] == str2[j]:
            out.append(str1[i])
            i += 1
            j += 1
        elif shared[i + 1][j] >= shared[i][j + 1]:
            out.append(str1[i])
            i += 1
        else:
            out.append(str2[j])
            j += 1
    out.append(str1[i:])
    out.append(str2[j:])
    return "".join(out)
