"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
CALLS = 20_000


def random_session(rng):
    # One editor and 20,000 editing calls, mixing typing, deletes and cursor moves at random.
    calls = ["TextEditor"]
    inputs = [[]]
    for _ in range(CALLS):
        op = rng.int(0, 3)
        if op == 0:
            length = rng.int(1, 40)
            calls.append("add_text")
            inputs.append(["".join(LETTERS[rng.int(0, 25)] for _ in range(length))])
        elif op == 1:
            calls.append("delete_text")
            inputs.append([rng.int(1, 40)])
        elif op == 2:
            calls.append("cursor_left")
            inputs.append([rng.int(1, 40)])
        else:
            calls.append("cursor_right")
            inputs.append([rng.int(1, 40)])
    return {"calls": calls, "inputs": inputs}


def forty_edits(rng):
    # Forty-letter pastes, then full-length moves and deletes, so each call does as much work as it can.
    calls = ["TextEditor"]
    inputs = [[]]
    for i in range(CALLS):
        step = i % 4
        if step == 0:
            calls.append("add_text")
            inputs.append(["".join(LETTERS[rng.int(0, 25)] for _ in range(40))])
        elif step == 1:
            calls.append("cursor_left")
            inputs.append([40])
        elif step == 2:
            calls.append("delete_text")
            inputs.append([40])
        else:
            calls.append("cursor_right")
            inputs.append([40])
    return {"calls": calls, "inputs": inputs}
