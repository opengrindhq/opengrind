def random_bst(rng):
    n = 100000
    seen = set()
    vals = []
    while len(vals) < n:
        v = rng.int(-1000000000, 1000000000)
        if v not in seen:
            seen.add(v)
            vals.append(v)
    vals.sort()
    arr = [0] * n
    stack = []
    i = 0
    pos = 0
    while stack or i < n:
        while i < n:
            stack.append(i)
            i = 2 * i + 1
        i = stack.pop()
        arr[i] = vals[pos]
        pos += 1
        i = 2 * i + 2
    lows = []
    highs = []
    for _ in range(100000):
        a = rng.int(-1000000000, 1000000000)
        b = rng.int(-1000000000, 1000000000)
        lows.append(min(a, b))
        highs.append(max(a, b))
    return {"root": arr, "lows": lows, "highs": highs}


def chain_bst(rng):
    n = 100000
    seen = set()
    vals = []
    while len(vals) < n:
        v = rng.int(-1000000000, 1000000000)
        if v not in seen:
            seen.add(v)
            vals.append(v)
    vals.sort()
    root = []
    for k, v in enumerate(vals):
        if k > 0:
            root.append(None)
        root.append(v)
    lows = []
    highs = []
    for _ in range(100000):
        a = rng.int(-1000000000, 1000000000)
        b = rng.int(-1000000000, 1000000000)
        lows.append(min(a, b))
        highs.append(max(a, b))
    return {"root": root, "lows": lows, "highs": highs}


def extreme_bst(rng):
    n = 100000
    seen = {-1000000000, 1000000000}
    vals = [-1000000000, 1000000000]
    while len(vals) < n:
        v = rng.int(-1000000000, 1000000000)
        if v not in seen:
            seen.add(v)
            vals.append(v)
    vals.sort()
    arr = [0] * n
    stack = []
    i = 0
    pos = 0
    while stack or i < n:
        while i < n:
            stack.append(i)
            i = 2 * i + 1
        i = stack.pop()
        arr[i] = vals[pos]
        pos += 1
        i = 2 * i + 2
    lows = []
    highs = []
    for i in range(100000):
        if i % 2 == 0:
            lows.append(-1000000000)
            highs.append(1000000000)
        else:
            a = rng.int(-1000000000, 1000000000)
            b = rng.int(-1000000000, 1000000000)
            lows.append(min(a, b))
            highs.append(max(a, b))
    return {"root": arr, "lows": lows, "highs": highs}
