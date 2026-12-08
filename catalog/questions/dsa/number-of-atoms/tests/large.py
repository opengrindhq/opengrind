"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_formula(rng):
    names = ["H", "He", "Li", "C", "N", "O", "Na", "Mg", "Cl", "Ca", "Fe", "Zn"]

    def atom():
        name = names[rng.int(0, len(names) - 1)]
        if rng.int(0, 1):
            return name + str(rng.int(2, 9))
        return name

    # Groups stay shallow and their counts small, so every total fits in a 32-bit integer.
    parts = []
    size = 0
    while True:
        if rng.int(0, 3) == 0:
            part = "(" + "".join(atom() for _ in range(rng.int(1, 4))) + ")" + str(rng.int(2, 3))
        else:
            part = atom()
        if size + len(part) > 1000:
            break
        parts.append(part)
        size += len(part)
    return {"formula": "".join(parts)}


def repeated_name(rng):
    # The same name 500 times: one total, at the largest size the statement allows.
    return {"formula": "Ne" * 500}


def deep_brackets(rng):
    # 498 open brackets around one name, then 498 closes and a count: the nesting is as deep as the limit allows.
    return {"formula": "(" * 498 + "Na" + ")" * 498 + "2"}
