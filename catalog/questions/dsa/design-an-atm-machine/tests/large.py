"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def busy_machine(rng):
    # About 2,500 deposits and 2,500 withdrawals, alternating. Deposits stay under the 10^9 total.
    calls, inputs = ["ATM"], [[]]
    for i in range(4999):
        if i % 2 == 0:
            calls.append("deposit")
            inputs.append([[rng.int(0, 79000) for _ in range(5)]])
        else:
            calls.append("withdraw")
            inputs.append([rng.int(1, 300000) if i % 3 else rng.int(1, 10**9)])
    return {"calls": calls, "inputs": inputs}


def deposits_at_the_limit(rng):
    # The whole allowance of 10^9 notes goes in at once, then many withdrawals of any size up to 10^9.
    calls, inputs = ["ATM", "deposit"], [[], [[200000000] * 5]]
    for _ in range(2000):
        calls.append("withdraw")
        inputs.append([rng.int(1, 10**9)])
    return {"calls": calls, "inputs": inputs}
