"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the calls and their inputs.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _name(rng, width):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(rng.int(1, width)))


def _content(rng, size):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(size))


def _child(parent, name):
    return "/" + name if parent == "/" else parent + "/" + name


def _session(rng, count):
    # A mix of folders, writes, reads and listings, all on paths that exist or are new.
    calls, inputs = ["FileSystem"], [[]]
    dirs, files, taken = ["/"], [], {"/"}
    while len(calls) <= count:
        roll = rng.int(0, 9)
        parent = dirs[rng.int(0, len(dirs) - 1)]
        if roll < 2:
            path = _child(parent, _name(rng, 2))
            if path not in taken and len(path) <= 100:
                taken.add(path)
                dirs.append(path)
                calls.append("mkdir")
                inputs.append([path])
        elif roll < 5:
            if files and rng.int(0, 1):
                path = files[rng.int(0, len(files) - 1)]
            else:
                path = _child(parent, _name(rng, 2))
                if path in taken or len(path) > 100:
                    continue
                taken.add(path)
                files.append(path)
            calls.append("add_content_to_file")
            inputs.append([path, _content(rng, rng.int(1, 50))])
        elif roll < 7:
            if files:
                calls.append("read_content_from_file")
                inputs.append([files[rng.int(0, len(files) - 1)]])
        else:
            calls.append("ls")
            inputs.append([parent])
    return {"calls": calls, "inputs": inputs}


def longest_names(rng):
    # The longest allowed path (100 characters) and the longest allowed content (50 characters).
    path = "/" + "q" * 99
    return {
        "calls": ["FileSystem", "add_content_to_file", "read_content_from_file", "ls"],
        "inputs": [[], [path, _content(rng, 50)], [path], ["/"]],
    }


def deep_file(rng):
    # Forty-nine folders deep, with a file in the last one. The longest path is 100 characters.
    calls, inputs = ["FileSystem"], [[]]
    path = ""
    for _ in range(49):
        path += "/a"
        calls.append("mkdir")
        inputs.append([path])
    file_path = path + "/z"
    calls += ["add_content_to_file", "read_content_from_file", "ls"]
    inputs += [[file_path, _content(rng, 20)], [file_path], [path]]
    return {"calls": calls, "inputs": inputs}


def random_session(rng):
    return _session(rng, 300)


def random_small(rng):
    return _session(rng, 40)


def wide_root(rng):
    # 120 folders made directly under the root, in random order, then the root is listed.
    names = []
    while len(names) < 120:
        name = _name(rng, 3)
        if name not in names:
            names.append(name)
    calls = ["FileSystem"] + ["mkdir"] * 120 + ["ls"]
    inputs = [[]] + [["/" + name] for name in names] + [["/"]]
    return {"calls": calls, "inputs": inputs}
