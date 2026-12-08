"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

USERS = 100
EVENTS = 100


def random_events(rng):
    # A valid, time-ordered log: every offline event names a user who is online at that moment.
    back_online_at = [0] * USERS
    events = []
    now = 1
    for _ in range(EVENTS):
        now += rng.int(0, 999)
        online = [u for u in range(USERS) if back_online_at[u] <= now]
        if rng.int(0, 3) == 0 and online:
            user = online[rng.int(0, len(online) - 1)]
            back_online_at[user] = now + 60
            events.append(["OFFLINE", str(now), str(user)])
        else:
            kind = rng.int(0, 2)
            if kind == 0:
                mention = "ALL"
            elif kind == 1:
                mention = "HERE"
            else:
                mention = " ".join("id" + str(rng.int(0, USERS - 1)) for _ in range(rng.int(1, 5)))
            events.append(["MESSAGE", str(now), mention])
    return {"number_of_users": USERS, "events": events}


def crowd_messages(rng):
    # One message a tick, each naming 100 ids with repeats: the largest mention lists allowed.
    events = []
    for t in range(1, EVENTS + 1):
        mention = " ".join("id" + str(rng.int(0, USERS - 1)) for _ in range(100))
        events.append(["MESSAGE", str(t), mention])
    return {"number_of_users": USERS, "events": events}


def bursts(rng):
    # Thirty-four users go offline, one each, spread across the whole time range, with messages in between.
    offline_users = rng.sample(range(USERS), 34)
    events = []
    for i in range(EVENTS):
        t = 1000 * i + 1
        if i < 34:
            events.append(["OFFLINE", str(t), str(offline_users[i])])
        elif i % 2 == 0:
            events.append(["MESSAGE", str(t), "HERE"])
        elif i % 3 == 0:
            events.append(["MESSAGE", str(t), "ALL"])
        else:
            events.append(["MESSAGE", str(t), "id" + str(rng.int(0, USERS - 1))])
    return {"number_of_users": USERS, "events": events}
