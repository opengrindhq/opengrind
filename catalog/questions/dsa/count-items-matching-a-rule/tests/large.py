"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

VOCAB = ["ant", "bee", "cat", "dog", "eel"]


def random_items(rng):
    items = []
    for _ in range(10000):
        items.append([VOCAB[rng.int(0, 4)], VOCAB[rng.int(0, 4)], VOCAB[rng.int(0, 4)]])
    key = ["type", "color", "name"][rng.int(0, 2)]
    return {"items": items, "rule_key": key, "rule_value": "cat"}


def same_box(rng):
    return {"items": [["box", "gold", "ring"] for _ in range(10000)], "rule_key": "type", "rule_value": "box"}


def no_match(rng):
    return {"items": [["ant", "red", "cat"] for _ in range(10000)], "rule_key": "color", "rule_value": "blue"}
