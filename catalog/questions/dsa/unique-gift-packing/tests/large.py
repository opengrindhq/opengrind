def random_labels(rng):
    return {"items": [rng.int(0, 1000) for _ in range(100000)]}


def distinct_labels(rng):
    items = list(range(1, 100001))
    rng.shuffle(items)
    return {"items": items}


def staircase_labels(rng):
    # Label k has k + 1 items, so the counts run 1, 2, 3 and so on until the items run out.
    items = []
    label = 0
    count = 1
    while len(items) + count <= 100000:
        items.extend([label] * count)
        label += 1
        count += 1
    items.extend([label] * (100000 - len(items)))
    rng.shuffle(items)
    return {"items": items}
