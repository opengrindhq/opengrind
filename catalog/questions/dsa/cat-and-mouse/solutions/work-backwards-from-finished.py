UNDECIDED, MOUSE_WINS, CAT_WINS = 0, 1, 2


def cat_mouse_game(graph: list[list[int]]) -> int:
    n = len(graph)
    # A position is turn, mouse, cat. Turn 0: the mouse moves next; turn 1: the cat moves next.
    # The chase is over once the mouse is in the hole or both share a node, whoever moves next.
    result = [
        [[MOUSE_WINS if mouse == 0 else CAT_WINS if mouse == cat else UNDECIDED for cat in range(n)] for mouse in range(n)]
        for turn in range(2)
    ]
    pending = [(mouse, cat, turn) for mouse in range(n) for cat in range(1, n) for turn in range(2) if result[turn][mouse][cat]]

    # The cat may never enter the hole, so that neighbor is not one of its moves.
    cat_moves = [[node for node in neighbors if node != 0] for neighbors in graph]
    moves_left = [[[len(neighbors)] * n for neighbors in graph], [[len(moves) for moves in cat_moves] for mouse in range(n)]]

    # `pending` grows while this loop walks it, so it is a queue: first settled, first looked at.
    for mouse, cat, turn in pending:
        outcome = result[turn][mouse][cat]
        if turn == 1:
            # The mouse moved into `mouse` from `previous`, so that earlier position had the mouse to move.
            for previous in graph[mouse]:
                if result[0][previous][cat] == UNDECIDED:
                    moves_left[0][previous][cat] -= 1
                    if outcome == MOUSE_WINS or moves_left[0][previous][cat] == 0:
                        result[0][previous][cat] = outcome
                        pending.append((previous, cat, 0))
        else:
            # The cat moved into `cat` from `previous`, so that earlier position had the cat to move.
            for previous in cat_moves[cat]:
                if result[1][mouse][previous] == UNDECIDED:
                    moves_left[1][mouse][previous] -= 1
                    if outcome == CAT_WINS or moves_left[1][mouse][previous] == 0:
                        result[1][mouse][previous] = outcome
                        pending.append((mouse, previous, 1))
    return result[0][1][2]
