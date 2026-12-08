"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def random_session(rng):
    # 100 calls chosen at random. A pop or top is only made while the stack is not empty.
    names, args = ["MyStack"], [[]]
    size = 0
    for _ in range(100):
        op = rng.int(0, 3)  # 0 push, 1 pop, 2 top, 3 empty
        if op in (1, 2) and size == 0:
            op = 0
        if op == 0:
            names.append("push")
            args.append([rng.int(1, 9)])
            size += 1
        elif op == 1:
            names.append("pop")
            args.append([])
            size -= 1
        elif op == 2:
            names.append("top")
            args.append([])
        else:
            names.append("empty")
            args.append([])
    return {"calls": names, "inputs": args}


def fill_and_drain(rng):
    # 60 pushes of random values, then 40 calls alternating top and pop: 20 pops, all valid.
    names, args = ["MyStack"], [[]]
    for _ in range(60):
        names.append("push")
        args.append([rng.int(1, 9)])
    for i in range(40):
        names.append("top" if i % 2 == 0 else "pop")
        args.append([])
    return {"calls": names, "inputs": args}
