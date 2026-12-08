"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

CALLS = 1_999  # with the constructor, 2,000 calls in all


def _token(n):
    # A unique lowercase id for each number, built from base-26 digits, five letters at most.
    letters = []
    for _ in range(5):
        letters.append(chr(ord("a") + n % 26))
        n //= 26
    return "".join(reversed(letters))


def _session(rng, time_to_live, max_gap):
    calls, inputs = ["AuthenticationManager"], [[time_to_live]]
    issued = []
    now = 0
    for _ in range(CALLS):
        now += rng.int(1, max_gap)  # times strictly increase
        roll = rng.int(1, 10)
        if roll <= 4 or not issued:
            token = _token(len(issued))
            issued.append(token)
            calls.append("generate")
            inputs.append([token, now])
        elif roll <= 7:
            calls.append("renew")
            inputs.append([issued[rng.int(0, len(issued) - 1)], now])
        else:
            calls.append("count_unexpired_tokens")
            inputs.append([now])
    return {"calls": calls, "inputs": inputs}


def busy_session(rng):
    # The largest time to live: nothing expires until the session has run for a long while.
    return _session(rng, 100_000_000, 40_000)


def short_life_session(rng):
    # A short life: tokens run out all the time, so renewals and counts see many expired tokens.
    return _session(rng, 30_000, 40_000)
