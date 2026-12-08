"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def _name(k):
    # A function name made of letters only, so it is a valid name in the language.
    return "f" + chr(97 + k // 26) + chr(97 + k % 26)


def deep_chain(rng):
    # 100 lines: each function calls the one before it, so the last call nests 98 calls deep.
    lines = ["def %s(x) = x + %d" % (_name(0), rng.int(1, 9))]
    for k in range(1, 99):
        lines.append("def %s(x) = %s(x) + %d" % (_name(k), _name(k - 1), rng.int(1, 9)))
    lines.append("%s(0)" % _name(98))
    return {"lines": lines}


def random_program(rng):
    # 100 lines of random functions taking (a, b). Half of them call an earlier function.
    lines = []
    names = []
    for k in range(99):
        name = _name(k)
        const = rng.int(0, 9)
        if names and rng.int(0, 1) == 1:
            callee = names[rng.int(0, len(names) - 1)]
            body = "%s(b, a) - a + %d" % (callee, const)
        else:
            body = "a - b * 2 + %d" % const
        lines.append("def %s(a, b) = %s" % (name, body))
        names.append(name)
    lines.append("%s(%d, -%d)" % (names[-1], rng.int(0, 9), rng.int(0, 9)))
    return {"lines": lines}
