"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. The listing is built as text, one entry per line, with tabs for depth. Expected
outputs are computed by the build, never written here."""


def random_tree(rng):
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    pieces = []
    total = 0
    depth = 0
    is_file = False
    first = True
    while total < 9000:
        if not first:
            # A file has no entries inside it, so after a file the depth can only stay or drop.
            depth = rng.int(0, depth) if is_file else rng.int(0, depth + 1)
        first = False
        name = "".join(alphabet[rng.int(0, 25)] for _ in range(rng.int(1, 8)))
        is_file = rng.int(0, 2) == 0
        if is_file:
            name = name + ".txt"
        pieces.append("\t" * depth + name)
        total += depth + len(name) + 1
    return {"listing": "\n".join(pieces)}


def deep_chain(rng):
    # Directories nested 120 levels deep, then one file at the bottom.
    lines = ["\t" * i + "d" for i in range(120)]
    lines.append("\t" * 120 + "end.txt")
    return {"listing": "\n".join(lines)}


def wide_flat(rng):
    # 1,200 files side by side at the top level, in a shuffled order.
    names = ["f%d.c" % i for i in range(1200)]
    rng.shuffle(names)
    return {"listing": "\n".join(names)}
