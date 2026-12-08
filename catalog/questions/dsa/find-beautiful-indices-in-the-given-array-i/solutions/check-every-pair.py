def beautiful_indices(s, a, b, k):
    n = len(s)
    answer = []
    for i in range(n - len(a) + 1):
        if not s.startswith(a, i):
            continue
        for j in range(n - len(b) + 1):
            if s.startswith(b, j) and abs(i - j) <= k:
                answer.append(i)
                break
    return answer
