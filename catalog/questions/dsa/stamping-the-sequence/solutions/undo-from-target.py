from collections import deque


def moves_to_stamp(stamp: str, target: str) -> list[int]:
    m, n = len(stamp), len(target)
    last = n - m
    board = list(target)
    # matches[s]: how many spots of the window at s already fit the stamp or are question marks.
    matches = [sum(board[s + j] == stamp[j] for j in range(m)) for s in range(last + 1)]
    ready = deque(s for s in range(last + 1) if matches[s] == m)
    undone = []
    while ready:
        s = ready.popleft()
        if all(c == "?" for c in board[s:s + m]):
            continue
        undone.append(s)
        for p in range(s, s + m):
            letter = board[p]
            if letter == "?":
                continue
            board[p] = "?"
            # Every window covering p now counts this spot as a match, if it was not one before.
            for t in range(max(0, p - m + 1), min(p, last) + 1):
                if letter != stamp[p - t]:
                    matches[t] += 1
                    if matches[t] == m:
                        ready.append(t)
    if any(c != "?" for c in board):
        return []
    return undone[::-1]
