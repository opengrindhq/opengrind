def _sorted_values(rng, k):
    seen = set()
    while len(seen) < k:
        seen.add(rng.int(1, 10**9))
    return sorted(seen)

def _listing_random(rng, vals, lo, hi, out):
    if lo >= hi:
        out.append(-1)
        return
    root = rng.int(lo, hi - 1)
    out.append(vals[root])
    _listing_random(rng, vals, lo, root, out)
    _listing_random(rng, vals, root + 1, hi, out)

def _listing_middle(vals, lo, hi, out):
    if lo >= hi:
        out.append(-1)
        return
    mid = (lo + hi) // 2
    out.append(vals[mid])
    _listing_middle(vals, lo, mid, out)
    _listing_middle(vals, mid + 1, hi, out)

def random_tree(rng):
    vals = _sorted_values(rng, 100000)
    out = []
    _listing_random(rng, vals, 0, len(vals), out)
    return {"preorder": out}

def balanced_tree(rng):
    vals = _sorted_values(rng, 100000)
    out = []
    _listing_middle(vals, 0, len(vals), out)
    return {"preorder": out}

def left_chain(rng):
    vals = _sorted_values(rng, 100000)
    out = vals[::-1] + [-1] * (len(vals) + 1)
    return {"preorder": out}
