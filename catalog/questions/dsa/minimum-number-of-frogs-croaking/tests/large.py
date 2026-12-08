"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "croak"
CALLS = 20_000  # 20,000 calls of five letters each: exactly the 10^5 limit


def _mix(rng, calls):
    # Interleave complete calls at random, one letter at a time, so the calls overlap in every way.
    pos = [0] * calls
    live = list(range(calls))
    out = []
    while live:
        i = rng.int(0, len(live) - 1)
        c = live[i]
        out.append(LETTERS[pos[c]])
        pos[c] += 1
        if pos[c] == len(LETTERS):
            live[i] = live[-1]
            live.pop()
    return "".join(out)


def stacked(rng):
    # All 20,000 frogs start together and move in step, so 20,000 are mid-call at once.
    return {"croak_of_frogs": "".join(ch * CALLS for ch in LETTERS)}


def random_mix(rng):
    return {"croak_of_frogs": _mix(rng, CALLS)}


def broken_mix(rng):
    # A valid mix with its last letter cut off, so the last frog never finishes.
    return {"croak_of_frogs": _mix(rng, CALLS)[:-1]}
