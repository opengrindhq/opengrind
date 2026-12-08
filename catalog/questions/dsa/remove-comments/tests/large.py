"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

FREE = ["a", " ", "b;", "x = 1", "  ", "c", "// note"]


def tangled_source(rng):
    # Random pieces. Each opening marker is followed, later, by a closing marker, and the last line
    # closes anything still open, so every block comment is closed.
    lines = []
    pending = False
    for _ in range(99):
        line = ""
        for _ in range(rng.int(0, 12)):
            if pending:
                token = "*/" if rng.int(0, 3) == 0 else FREE[rng.int(0, len(FREE) - 1)]
            else:
                token = "/*" if rng.int(0, 9) == 0 else FREE[rng.int(0, len(FREE) - 1)]
            if len(line) + len(token) > 80:
                break
            if token == "/*":
                pending = True
            if token == "*/":
                pending = False
            line += token
        lines.append(line)
    lines.append("*/")
    return {"source": lines}


def spanning_block(rng):
    # One long block comment that opens on the first line and closes on the last.
    alphabet = "ab/* ;"
    lines = ["start /*"]
    for _ in range(98):
        lines.append("".join(alphabet[rng.int(0, 5)] for _ in range(rng.int(0, 80))))
    lines.append("end */ tail")
    return {"source": lines}
