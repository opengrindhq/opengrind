"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

NAMES = ["ann", "bo", "cy", "dee", "eli", "fay"]


def big_table(rng):
    lines = ["id,name,score"]
    for i in range(7800):
        lines.append(str(i) + "," + NAMES[rng.int(0, 5)] + "," + str(rng.int(0, 999)))
    return {"text": "\n".join(lines)}


def big_table_trailing(rng):
    lines = ["id,name,score"]
    for i in range(7500):
        lines.append(str(i * 2) + "," + NAMES[rng.int(0, 5)] + "," + str(rng.int(0, 999)))
    return {"text": "\n".join(lines) + "\n"}


def wide_table(rng):
    header = ",".join("col" + str(11 - c) for c in range(12))
    lines = [header]
    for _ in range(1650):
        lines.append(",".join(str(rng.int(0, 9999)) for _ in range(12)))
    return {"text": "\n".join(lines)}
