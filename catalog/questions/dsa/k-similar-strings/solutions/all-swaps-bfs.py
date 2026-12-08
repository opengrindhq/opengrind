from collections import deque


def k_similarity(s1: str, s2: str) -> int:
    if s1 == s2:
        return 0
    n = len(s1)
    seen = {s1}
    queue = deque([(s1, 0)])
    while queue:
        cur, d = queue.popleft()
        letters = list(cur)
        for i in range(n):
            for j in range(i + 1, n):
                if letters[i] == letters[j]:
                    continue
                letters[i], letters[j] = letters[j], letters[i]
                nxt = "".join(letters)
                letters[i], letters[j] = letters[j], letters[i]
                if nxt == s2:
                    return d + 1
                if nxt not in seen:
                    seen.add(nxt)
                    queue.append((nxt, d + 1))
    return -1
