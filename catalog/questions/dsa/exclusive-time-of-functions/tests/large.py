"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

FUNCTIONS = 100
LOGS = 500


def deep_chain(rng):
    # 250 calls, each started inside the one before it, then all of them end from the innermost outward.
    depth = LOGS // 2
    ids = [rng.int(0, FUNCTIONS - 1) for _ in range(depth)]
    logs = [f"{ids[i]}:start:{i}" for i in range(depth)]
    for j in range(depth):
        i = depth - 1 - j
        logs.append(f"{ids[i]}:end:{depth + j}")
    return {"n": FUNCTIONS, "logs": logs}


def random_timeline(rng):
    # A random nested run: each step either opens a call or closes the innermost one, and every call is closed.
    logs = []
    stack = []
    t = 0
    while len(logs) < LOGS:
        remaining = LOGS - len(logs)
        t += 1 + rng.int(0, 2)
        can_start = len(stack) + 2 <= remaining
        if stack and (not can_start or rng.int(0, 1) == 0):
            fid = stack.pop()
            logs.append(f"{fid}:end:{t}")
        elif can_start:
            fid = rng.int(0, FUNCTIONS - 1)
            stack.append(fid)
            logs.append(f"{fid}:start:{t}")
        else:
            break
    return {"n": FUNCTIONS, "logs": logs}
