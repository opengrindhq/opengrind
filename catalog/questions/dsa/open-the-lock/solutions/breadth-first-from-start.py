from collections import deque


def open_lock(deadends: list[str], target: str) -> int:
    blocked = set(deadends)
    if "0000" in blocked:
        return -1
    turns = {"0000": 0}
    queue = deque(["0000"])
    while queue:
        code = queue.popleft()
        if code == target:
            return turns[code]
        for wheel in range(4):
            digit = int(code[wheel])
            for step in (1, 9):  # one turn up, or one turn down (9 steps up, wrapping past 0)
                nxt = code[:wheel] + str((digit + step) % 10) + code[wheel + 1:]
                if nxt not in turns and nxt not in blocked:
                    turns[nxt] = turns[code] + 1
                    queue.append(nxt)
    return -1
