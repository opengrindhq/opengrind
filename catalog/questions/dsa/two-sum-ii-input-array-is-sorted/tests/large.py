"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def tail_pair(rng):
    # 29,998 copies of -1000, then two values p and q that sit above -1000. Only p and q add up to the target:
    # a -1000 with p or q would need the other one to be -1000 itself, which is ruled out.
    while True:
        target = rng.int(-1000, 1000)
        p = rng.int(-999, 1000)
        q = target - p
        if -999 <= q <= 1000 and p != q:
            break
    return {"numbers": [-1000] * 29998 + sorted([p, q]), "target": target}
