def whole_internet_walk(rng):
    count = 99_999
    calls = ["CidrIterator"] + ["next"] * count
    inputs = [["0.0.0.0/0"]] + [[] for _ in range(count)]
    return {"calls": calls, "inputs": inputs}


def random_block_walk(rng):
    octets = [rng.int(0, 255) for _ in range(4)]
    prefix = rng.int(0, 15)
    block = f"{octets[0]}.{octets[1]}.{octets[2]}.{octets[3]}/{prefix}"
    count = 60_000
    calls = ["CidrIterator"] + ["next"] * count
    inputs = [[block]] + [[] for _ in range(count)]
    return {"calls": calls, "inputs": inputs}


def whole_block_walk(rng):
    block = f"{rng.int(0, 255)}.{rng.int(0, 255)}.{rng.int(0, 255)}.0/24"
    calls = ["CidrIterator"]
    inputs = [[block]]
    for _ in range(256):
        calls += ["has_next", "next"]
        inputs += [[], []]
    calls.append("has_next")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}
