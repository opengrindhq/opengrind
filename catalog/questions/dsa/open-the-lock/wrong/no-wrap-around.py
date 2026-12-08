from collections import deque


def open_lock(deadends: list[str], target: str) -> int:
    # Wrong on purpose: a dial only moves between 0 and 9 without wrapping round.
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
            for nxt_digit in (digit - 1, digit + 1):
                if not 0 <= nxt_digit <= 9:
                    continue
                nxt = code[:wheel] + str(nxt_digit) + code[wheel + 1:]
                if nxt not in turns and nxt not in blocked:
                    turns[nxt] = turns[code] + 1
                    queue.append(nxt)
    return -1
