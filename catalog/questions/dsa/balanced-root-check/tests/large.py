# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Lists follow the statement: the root first, then two entries per existing node in level order.


def random_tree(rng):
    count = 40000
    values = [rng.int(0, 10000)]
    made = 1
    k = 0
    while k < made:
        for _ in range(2):
            if made < count and rng.int(0, 2) > 0:
                values.append(rng.int(0, 10000))
                made += 1
            else:
                values.append(-1)
        k += 1
    return {"values": values}


def skewed_tree(rng):
    # A left-leaning chain of 49,999 nodes: the deepest case for recursive solutions.
    count = 49999
    values = [rng.int(0, 10000)]
    for k in range(count):
        values.append(rng.int(0, 10000) if k + 1 < count else -1)
        values.append(-1)
    return {"values": values}


def full_tree(rng):
    # A level-filled tree of 49,999 nodes (length 99,999, near the limit). Its left branch reaches
    # depth 15 and so does its right branch, so both sides match.
    count = 49999
    values = [rng.int(0, 10000)]
    made = 1
    k = 0
    while k < made:
        for _ in range(2):
            if made < count:
                values.append(rng.int(0, 10000))
                made += 1
            else:
                values.append(-1)
        k += 1
    return {"values": values}
