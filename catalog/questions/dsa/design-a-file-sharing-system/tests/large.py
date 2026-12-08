# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# A sequence is built so every leave and request names a user who is currently joined.


def _ops(rng, m, ops, max_owned, max_live):
    calls = ["FileSharing"]
    inputs = [[m]]
    live = []
    for _ in range(ops):
        roll = rng.int(1, 10)
        if not live or (roll <= 3 and len(live) < max_live):
            owned = []
            k = rng.int(0, max_owned)
            while len(owned) < k:
                c = rng.int(1, m)
                if c not in owned:
                    owned.append(c)
            # The smallest ID not in use, which is the ID join must return.
            user = 1
            while user in live:
                user += 1
            live.append(user)
            calls.append("join")
            inputs.append([owned])
        elif roll <= 4:
            user = live.pop(rng.int(0, len(live) - 1))
            calls.append("leave")
            inputs.append([user])
        else:
            user = live[rng.int(0, len(live) - 1)]
            calls.append("request")
            inputs.append([user, rng.int(1, m)])
    return {"calls": calls, "inputs": inputs}


def big_random(rng):
    return _ops(rng, 50, 10000, 8, 40)


def big_sparse(rng):
    return _ops(rng, 100000, 10000, 20, 60)


def big_churn(rng):
    return _ops(rng, 30, 10000, 3, 5)


def small_random(rng):
    return _ops(rng, 10, 40, 3, 4)
