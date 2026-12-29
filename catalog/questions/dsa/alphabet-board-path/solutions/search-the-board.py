from collections import deque

BOARD = ["abcde", "fghij", "klmno", "pqrst", "uvwxy", "z"]
MOVES = [("U", -1, 0), ("D", 1, 0), ("L", 0, -1), ("R", 0, 1)]


def alphabet_board_path(target: str) -> str:
    out = []
    r = c = 0
    for ch in target:
        # found: each letter reached so far, with the keys that reach it from the last letter typed.
        found = {BOARD[r][c]: ""}
        queue = deque([(r, c)])
        while queue:
            r, c = queue.popleft()
            letter = BOARD[r][c]
            if letter == ch:
                break
            for key, dr, dc in MOVES:
                nr, nc = r + dr, c + dc
                if 0 <= nr < len(BOARD) and 0 <= nc < len(BOARD[nr]):
                    beside = BOARD[nr][nc]
                    if beside not in found:
                        found[beside] = found[letter] + key
                        queue.append((nr, nc))
        out.append(found[ch] + "!")
    return "".join(out)
