"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _names(rng, count):
    names, seen = [], set()
    while len(names) < count:
        name = "".join(LETTERS[rng.int(0, 25)] for _ in range(rng.int(1, 20)))
        if name not in seen:
            seen.add(name)
            names.append(name)
    return names


def _calls(ops):
    return {"calls": ["EventEmitter"] + [op[0] for op in ops], "inputs": [[]] + [list(op[1:]) for op in ops]}


def big_events_then_small(rng):
    # 90 events with 1,000 listeners each, then many calls on 100 small events.
    names = _names(rng, 190)
    big, small = names[:90], names[90:]
    ops = []
    for name in big:
        for _ in range(1000):
            kind = "once" if rng.int(0, 9) == 0 else "subscribe"
            ops.append((kind, name, rng.int(0, 10**9)))
    for i in range(10):
        ops.append(("emit", big[i * 9]))
    small_ids = {name: [] for name in small}
    while len(ops) < 100000:
        name = small[rng.int(0, 99)]
        roll = rng.int(0, 9)
        if roll < 3 and len(small_ids[name]) < 20:
            listener_id = rng.int(0, 10**9)
            small_ids[name].append(listener_id)
            ops.append(("subscribe", name, listener_id))
        elif roll < 5 and small_ids[name]:
            ops.append(("off", name, small_ids[name].pop(rng.int(0, len(small_ids[name]) - 1))))
        elif roll < 6:
            ops.append(("listener_count", name))
        else:
            ops.append(("emit", name))
    return _calls(ops)


def churn_one_event(rng):
    # One event near 1,000 listeners with heavily repeated ids, churned by off, subscribe and once.
    event = "stream"
    normal = {}      # id -> how many normal listeners have it; ids 0..99
    pending = []     # once ids added since the last emit; ids 1000..1999
    ops = []

    def size():
        return sum(normal.values()) + len(pending)

    while size() < 1000:
        listener_id = rng.int(0, 99)
        normal[listener_id] = normal.get(listener_id, 0) + 1
        ops.append(("subscribe", event, listener_id))
    total = size()
    while len(ops) < 100000:
        if len(ops) % 1000 == 999:
            ops.append(("emit", event))
            total -= len(pending)
            pending = []
            continue
        roll = rng.int(0, 9)
        if roll < 3 and total < 1000:
            listener_id = rng.int(0, 99)
            normal[listener_id] = normal.get(listener_id, 0) + 1
            total += 1
            ops.append(("subscribe", event, listener_id))
        elif roll < 4 and total < 1000:
            listener_id = rng.int(1000, 1999)
            pending.append(listener_id)
            total += 1
            ops.append(("once", event, listener_id))
        elif roll < 7:
            present = [x for x, c in normal.items() if c > 0]
            listener_id = present[rng.int(0, len(present) - 1)]
            normal[listener_id] -= 1
            total -= 1
            ops.append(("off", event, listener_id))
        elif roll < 8 and pending:
            listener_id = pending.pop(rng.int(0, len(pending) - 1))
            total -= 1
            ops.append(("off", event, listener_id))
        elif roll < 9:
            ops.append(("off", event, rng.int(2000, 2100)))
        else:
            ops.append(("listener_count", event))
    return _calls(ops)


def many_events_mixed(rng):
    # 1,000 distinct events and a random mix of every call.
    names = _names(rng, 1000)
    sizes = {name: 0 for name in names}
    ops = []
    while len(ops) < 100000:
        name = names[rng.int(0, 999)]
        roll = rng.int(0, 99)
        if roll < 35 and sizes[name] < 1000:
            sizes[name] += 1
            ops.append(("subscribe", name, rng.int(0, 500)))
        elif roll < 50 and sizes[name] < 1000:
            sizes[name] += 1
            ops.append(("once", name, rng.int(0, 500)))
        elif roll < 80:
            ops.append(("off", name, rng.int(0, 500)))
        elif roll < 95:
            ops.append(("listener_count", name))
        else:
            ops.append(("emit", name))
    return _calls(ops)
