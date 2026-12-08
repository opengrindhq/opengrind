def check(args, expected, actual):
    n = args["n"]
    if not isinstance(actual, list) or len(actual) >= 2 ** n:
        return False
    rods = {1: list(range(n, 0, -1)), 2: [], 3: []}
    for move in actual:
        if not isinstance(move, list) or len(move) != 2:
            return False
        src, dst = move
        if src not in (1, 2, 3) or dst not in (1, 2, 3) or src == dst:
            return False
        if not rods[src]:
            return False
        disk = rods[src][-1]
        if rods[dst] and rods[dst][-1] < disk:
            return False
        rods[src].pop()
        rods[dst].append(disk)
    return not rods[1] and (len(rods[2]) == n or len(rods[3]) == n)
