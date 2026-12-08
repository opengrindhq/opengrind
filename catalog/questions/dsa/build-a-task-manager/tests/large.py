"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_ID = 100000
TOP = 10**9


def _session(rng, start, rounds):
    # A random session where every call is valid. A new task always gets the top priority and is run at once,
    # so the task run is known without simulating the system.
    live = []  # task ids in the system right now
    where = {}  # task id -> its index in live
    tasks = []
    for task_id in rng.sample(range(MAX_ID + 1), start):
        tasks.append([rng.int(0, MAX_ID), task_id, rng.int(0, 999)])
        where[task_id] = len(live)
        live.append(task_id)
    calls, inputs = ["TaskManager"], [[tasks]]
    for _ in range(rounds):
        roll = rng.int(0, 9)
        if roll < 4 or not live:
            task_id = rng.int(0, MAX_ID)
            while task_id in where:
                task_id = rng.int(0, MAX_ID)
            calls += ["add", "exec_top"]
            inputs += [[rng.int(0, MAX_ID), task_id, TOP], []]
        elif roll < 7:
            task_id = live[rng.int(0, len(live) - 1)]
            calls.append("edit")
            inputs.append([task_id, rng.int(0, TOP - 1)])
        else:
            task_id = live[rng.int(0, len(live) - 1)]
            calls.append("rmv")
            inputs.append([task_id])
            place = where.pop(task_id)
            last = live.pop()
            if last != task_id:
                live[place] = last
                where[last] = place
    return {"calls": calls, "inputs": inputs}


def small_session(rng):
    return _session(rng, 6, 40)


def mixed_session(rng):
    return _session(rng, 40000, 60000)


def drain_ties(rng):
    # Every task has the same priority, so each exec runs the highest id left.
    ids = rng.sample(range(MAX_ID + 1), 50000)
    tasks = [[rng.int(0, MAX_ID), task_id, 7] for task_id in ids]
    return {"calls": ["TaskManager"] + ["exec_top"] * 50000, "inputs": [[tasks]] + [[] for _ in range(50000)]}
