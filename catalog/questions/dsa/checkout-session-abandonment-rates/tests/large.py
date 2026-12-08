# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def random_flow(rng):
    n = 100_000
    session_ids = [rng.int(0, 20_000) for _ in range(n)]
    steps = [rng.int(0, 9) for _ in range(n)]
    return {"session_ids": session_ids, "steps": steps, "flow_length": 10}


def full_funnel(rng):
    # Session j reaches steps 0 up to j % 5, so each step loses sessions as it goes on.
    session_ids = []
    steps = []
    for j in range(20_000):
        for step in range(j % 5 + 1):
            session_ids.append(j * 50_000)
            steps.append(step)
    return {"session_ids": session_ids, "steps": steps, "flow_length": 5}


def full_row(rng):
    # Every step has one session, and each session id is at the top of the range.
    n = 100_000
    session_ids = [1_000_000_000 - i % 2 for i in range(n)]
    steps = [i % 10 for i in range(n)]
    return {"session_ids": session_ids, "steps": steps, "flow_length": 10}
