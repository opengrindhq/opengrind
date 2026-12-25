from collections import deque


def k_similarity(s1: str, s2: str) -> int:
    if s1 == s2:
        return 0
    n = len(s1)
    swaps = {s1: 0}  # every string reached, with the fewest swaps that make it
    queue = deque([s1])
    while queue:
        cur = queue.popleft()
        letters = list(cur)
        for i in range(n):
            for j in range(i + 1, n):
                if letters[i] == letters[j]:
                    continue
                letters[i], letters[j] = letters[j], letters[i]
                nxt = "".join(letters)
                letters[i], letters[j] = letters[j], letters[i]
                if nxt == s2:
                    return swaps[cur] + 1
                if nxt not in swaps:
                    swaps[nxt] = swaps[cur] + 1
                    queue.append(nxt)
    return -1
