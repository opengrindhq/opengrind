N_EVENTS = 100_000


def random_log(rng):
    events = []
    for _ in range(N_EVENTS):
        a = rng.int(0, 999)
        b = (a + rng.int(1, 999)) % 1000
        action = "CONNECT" if rng.int(0, 2) > 0 else "DISCONNECT"
        events.append([action, "u" + str(a), "u" + str(b)])
    return {"events": events, "n": rng.int(1, 60)}


def chain_log(rng):
    events = [["CONNECT", "n" + str(i), "n" + str(i + 1)] for i in range(N_EVENTS - 1)]
    return {"events": events, "n": 2}


def dense_log(rng):
    events = []
    for _ in range(N_EVENTS):
        a = rng.int(0, 299)
        b = (a + rng.int(1, 299)) % 300
        action = "DISCONNECT" if rng.int(0, 4) == 0 else "CONNECT"
        events.append([action, "d" + str(a), "d" + str(b)])
    return {"events": events, "n": rng.int(20, 120)}
