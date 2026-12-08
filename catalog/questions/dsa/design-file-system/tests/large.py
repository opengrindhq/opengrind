"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the calls and their inputs.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _name(rng, width):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(rng.int(1, width)))


def _root_name(n):
    # A distinct three-letter name for each n below 17576.
    letters = []
    for _ in range(3):
        letters.append(LETTERS[n % 26])
        n //= 26
    return "".join(letters)


def _session(rng, count):
    # Random creates and reads on random paths. Many creates fail because the path above is missing; that is the point.
    calls, inputs = ["FileSystem"], [[]]
    seen = []
    roots = 0
    while len(calls) <= count:
        if seen and rng.int(0, 1):
            path = seen[rng.int(0, len(seen) - 1)]
        elif rng.int(0, 2):
            path = "/" + _root_name(roots)
            roots += 1
        else:
            path = "".join("/" + _name(rng, 2) for _ in range(rng.int(2, 4)))
        seen.append(path)
        if rng.int(0, 2) == 0:
            calls.append("get")
            inputs.append([path])
        else:
            calls.append("create_path")
            inputs.append([path, rng.int(1, 10**9)])
    return {"calls": calls, "inputs": inputs}


def random_session(rng):
    return _session(rng, 400)


def random_session_large(rng):
    # Nine calls in ten create a new top-level path; the rest read a top-level path, sometimes one never made.
    calls, inputs = ["FileSystem"], [[]]
    made = 0
    while len(calls) <= 10000:
        if rng.int(0, 9):
            calls.append("create_path")
            inputs.append(["/" + _root_name(made), rng.int(1, 10**9)])
            made += 1
        else:
            if made and rng.int(0, 1):
                path = "/" + _root_name(rng.int(0, made - 1))
            else:
                path = "/" + _name(rng, 3)
            calls.append("get")
            inputs.append([path])
    return {"calls": calls, "inputs": inputs}


def long_path(rng):
    # The longest allowed path, 100 characters, directly under the root.
    path = "/" + "".join(LETTERS[rng.int(0, 25)] for _ in range(99))
    return {"calls": ["FileSystem", "create_path", "get"], "inputs": [[], [path, 77], [path]]}


def deep_chain(rng):
    # Fifty levels of "/a", each made under the one before, then a few reads at different depths.
    calls, inputs = ["FileSystem"], [[]]
    path = ""
    for depth in range(1, 51):
        path += "/a"
        calls.append("create_path")
        inputs.append([path, depth])
    calls += ["get", "get", "get"]
    inputs += [[path], ["/a/a"], ["/a/a/a/a/a"]]
    return {"calls": calls, "inputs": inputs}
