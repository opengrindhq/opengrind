from collections import deque

UNDECIDED, MOUSE_WINS, CAT_WINS = 0, 1, 2


def cat_mouse_game(graph: list[list[int]]) -> int:
    n = len(graph)

    def state_index(mouse: int, cat: int, turn: int) -> int:
        return (mouse * n + cat) * 2 + turn

    result = [UNDECIDED] * (2 * n * n)
    moves_left = [0] * (2 * n * n)
    for mouse in range(n):
        for cat in range(1, n):
            moves_left[state_index(mouse, cat, 0)] = len(graph[mouse])
            # Wrong on purpose: the hole is counted as one of the Cat's moves.
            moves_left[state_index(mouse, cat, 1)] = len(graph[cat])

    queue = deque()
    for cat in range(1, n):
        for turn in range(2):
            result[state_index(0, cat, turn)] = MOUSE_WINS
            queue.append((0, cat, turn))
    for mouse in range(1, n):
        for turn in range(2):
            result[state_index(mouse, mouse, turn)] = CAT_WINS
            queue.append((mouse, mouse, turn))

    while queue:
        mouse, cat, turn = queue.popleft()
        outcome = result[state_index(mouse, cat, turn)]
        if turn == 1:
            for previous in graph[mouse]:
                i = state_index(previous, cat, 0)
                if result[i]:
                    continue
                if outcome == MOUSE_WINS:
                    result[i] = MOUSE_WINS
                    queue.append((previous, cat, 0))
                else:
                    moves_left[i] -= 1
                    if moves_left[i] == 0:
                        result[i] = CAT_WINS
                        queue.append((previous, cat, 0))
        else:
            for previous in graph[cat]:
                if previous == 0:
                    continue
                i = state_index(mouse, previous, 1)
                if result[i]:
                    continue
                if outcome == CAT_WINS:
                    result[i] = CAT_WINS
                    queue.append((mouse, previous, 1))
                else:
                    moves_left[i] -= 1
                    if moves_left[i] == 0:
                        result[i] = MOUSE_WINS
                        queue.append((mouse, previous, 1))
    return result[state_index(1, 2, 0)]
