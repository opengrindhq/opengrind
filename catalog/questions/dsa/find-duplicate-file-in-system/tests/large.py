"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def many_lines(rng):
    # 20,000 one-file directories whose contents come from 40 values: many duplicate groups.
    paths = []
    for i in range(20_000):
        paths.append("root/d%d f.txt(c%d)" % (i, rng.int(0, 39)))
    return {"paths": paths}


def all_unique(rng):
    # Every content is different, so the answer is empty. The order is shuffled so no shortcut helps.
    order = list(range(20_000))
    rng.shuffle(order)
    return {"paths": ["root/d%d f.txt(%x)" % (i, i) for i in order]}


def deep_listing(rng):
    # 500 directories, each with 30 files, and 200 possible contents.
    paths = []
    for d in range(500):
        files = " ".join("f%d.txt(v%d)" % (j, rng.int(0, 199)) for j in range(30))
        paths.append("tree/t%d %s" % (d, files))
    return {"paths": paths}
