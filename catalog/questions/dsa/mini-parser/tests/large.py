"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_VALUE = 1_000_000
MAX_DEPTH = 300
TARGET_LENGTH = 49_000  # the limit is 50,000 characters; closing brackets add at most MAX_DEPTH more


def flat_list(rng):
    items = [str(rng.int(-MAX_VALUE, MAX_VALUE)) for _ in range(5000)]
    return {"s": "[" + ",".join(items) + "]"}


def nested_deep(rng):
    # Opens, closes and numbers are picked at random until the text is long enough; then every list is closed.
    text = ["["]
    length = 1
    has_item = [False]  # one entry per open list: whether it already holds an item
    while length < TARGET_LENGTH:
        depth = len(has_item)
        r = rng.int(0, 9)
        if r < 3 and depth < MAX_DEPTH:
            if has_item[-1]:
                text.append(",")
                length += 1
            text.append("[")
            length += 1
            has_item[-1] = True
            has_item.append(False)
        elif r < 5 and depth > 1:
            text.append("]")
            length += 1
            has_item.pop()
        else:
            if has_item[-1]:
                text.append(",")
                length += 1
            num = str(rng.int(-MAX_VALUE, MAX_VALUE))
            text.append(num)
            length += len(num)
            has_item[-1] = True
    while has_item:
        text.append("]")
        has_item.pop()
    return {"s": "".join(text)}
