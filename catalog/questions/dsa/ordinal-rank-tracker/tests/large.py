"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

NAME_SPACE = 26 ** 5


def _name(j):
    # j * 1000003 mod 26^5 is a bijection, so every place gets its own five-letter name.
    x = (j * 1_000_003) % NAME_SPACE
    return "".join(chr(97 + (x // 26 ** p) % 26) for p in range(5))


def _session(rng, adds, gets, score_hi):
    # Interleave adds and gets so that no get ever outruns the adds made before it.
    calls, inputs = ["SORTracker"], [[]]
    made_adds = made_gets = 0
    while made_adds < adds or made_gets < gets:
        can_get = made_gets < gets and made_gets < made_adds
        if can_get and (made_adds >= adds or rng.int(0, 1) == 0):
            calls.append("get")
            inputs.append([])
            made_gets += 1
        elif made_adds < adds:
            calls.append("add")
            inputs.append([_name(made_adds), rng.int(1, score_hi)])
            made_adds += 1
        else:
            break
    return {"calls": calls, "inputs": inputs}


def long_session(rng):
    # Twenty-five thousand places with scores up to the limit, and fifteen thousand queries.
    return _session(rng, 25_000, 15_000, 100_000)


def tie_heavy(rng):
    # Twenty thousand places and twenty thousand queries, with only three possible scores, so most places tie.
    return _session(rng, 20_000, 20_000, 3)
