# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Every row has distinct values, and exactly one value has its XOR partner missing.

def max_row(rng):
    n = 99999
    k = rng.int(1, 1048575)
    used = set()
    out = []
    while len(out) < n - 1:
        a = rng.int(0, 536870911)
        b = a ^ k
        if a in used or b in used:
            continue
        used.add(a)
        used.add(b)
        out.append(a)
        out.append(b)
    while True:
        x = rng.int(0, 536870911)
        if x not in used and (x ^ k) not in used:
            break
    out.append(x)
    rng.shuffle(out)
    return {"nums": out, "k": k}


def small_row(rng):
    n = 2 * rng.int(1, 4) + 1
    k = rng.int(1, 63)
    used = set()
    out = []
    while len(out) < n - 1:
        a = rng.int(0, 127)
        b = a ^ k
        if a in used or b in used:
            continue
        used.add(a)
        used.add(b)
        out.append(a)
        out.append(b)
    while True:
        x = rng.int(0, 127)
        if x not in used and (x ^ k) not in used:
            break
    out.append(x)
    rng.shuffle(out)
    return {"nums": out, "k": k}


def medium_row(rng):
    n = 2 * rng.int(20, 200) + 1
    k = rng.int(1, 4095)
    used = set()
    out = []
    while len(out) < n - 1:
        a = rng.int(0, 8191)
        b = a ^ k
        if a in used or b in used:
            continue
        used.add(a)
        used.add(b)
        out.append(a)
        out.append(b)
    while True:
        x = rng.int(0, 8191)
        if x not in used and (x ^ k) not in used:
            break
    out.append(x)
    rng.shuffle(out)
    return {"nums": out, "k": k}
