"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Trees are built as nested dicts and written in level order, with null for a missing child."""

LO, HI = -99, 99


def _encode(root):
    out, queue, i = [], [root], 0
    while i < len(queue):
        node = queue[i]
        i += 1
        if node is None:
            out.append(None)
        else:
            out.append(node["v"])
            queue.append(node["l"])
            queue.append(node["r"])
    while out and out[-1] is None:
        out.pop()
    return out


def _perfect(rng, levels):
    if levels == 0:
        return None
    return {"v": rng.int(LO, HI), "l": _perfect(rng, levels - 1), "r": _perfect(rng, levels - 1)}


def perfect_ten(rng):
    root = _perfect(rng, 10)
    root["v"] = HI
    root["l"]["l"]["v"] = LO
    return {"root": _encode(root)}


def random_ten(rng):
    root = {"v": rng.int(LO, HI), "l": None, "r": None}
    count = 1
    frontier = [root]
    for _ in range(9):
        nxt = []
        for node in frontier:
            for side in ("l", "r"):
                if count < 1000 and rng.int(0, 9) < 7:
                    child = {"v": rng.int(LO, HI), "l": None, "r": None}
                    node[side] = child
                    nxt.append(child)
                    count += 1
        frontier = nxt
    return {"root": _encode(root)}


def spine_ten(rng):
    spine = [{"v": rng.int(LO, HI), "l": None, "r": None} for _ in range(10)]
    for i in range(9):
        spine[i]["l"] = spine[i + 1]
        spine[i]["r"] = _perfect(rng, 9 - i)
    spine[0]["v"] = HI
    return {"root": _encode(spine[0])}
