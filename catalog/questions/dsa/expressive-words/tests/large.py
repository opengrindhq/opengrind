"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_one_letter(rng):
    # One long run of a single letter, with query words of every length from 1 to 100.
    return {"s": "a" * 100, "words": ["a" * k for k in range(1, 101)]}


def large_runs(rng):
    # The target is 100 letters in alternating runs of 1 to 5 letters. Each query repeats the same runs.
    # Runs of three or more may shrink, and a run of two may drop to one, which no stretch can fix.
    runs = []
    total = 0
    while total < 100:
        size = min(rng.int(1, 5), 100 - total)
        runs.append(("ab"[len(runs) % 2], size))
        total += size
    s = "".join(ch * n for ch, n in runs)
    words = []
    for _ in range(100):
        parts = []
        for ch, n in runs:
            if n >= 3:
                size = rng.int(1, n)
            elif n == 2 and rng.int(0, 14) == 0:
                size = 1
            else:
                size = n
            parts.append(ch * size)
        words.append("".join(parts))
    return {"s": s, "words": words}


def large_alternating(rng):
    # The target alternates a and b. A query stretches only if it has the same 100 letters in the same
    # alternation, so only the words of full length that start with a can count.
    words = []
    for _ in range(100):
        length = rng.int(95, 100)
        first = "ab"[rng.int(0, 1)]
        words.append("".join(("ab" if first == "a" else "ba")[i % 2] for i in range(length)))
    return {"s": "ab" * 50, "words": words}
