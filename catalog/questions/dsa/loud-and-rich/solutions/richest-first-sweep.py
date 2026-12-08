def loud_and_rich(richer, quiet):
    n = len(quiet)
    below = [[] for _ in range(n)]
    waiting = [0] * n
    for a, b in richer:
        below[a].append(b)
        waiting[b] += 1
    answer = list(range(n))
    # A person is ready once every richer person above them has been processed.
    ready = [i for i in range(n) if waiting[i] == 0]
    head = 0
    while head < len(ready):
        a = ready[head]
        head += 1
        for b in below[a]:
            if quiet[answer[a]] < quiet[answer[b]]:
                answer[b] = answer[a]
            waiting[b] -= 1
            if waiting[b] == 0:
                ready.append(b)
    return answer
