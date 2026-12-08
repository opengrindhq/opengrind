def beautiful_indices(s, a, b, k):
    n = len(s)
    answer = []
    last = -10 ** 9
    for i in range(n):
        if s.startswith(b, i):
            last = i
        if s.startswith(a, i) and i - last <= k:
            answer.append(i)
    return answer
