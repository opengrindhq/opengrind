def large_random(rng):
    pool = list(range(201))
    sampled = rng.sample(pool, 200)
    return {"nums": sorted(sampled), "diff": rng.int(1, 15)}


def large_all_valid_chain(rng):
    return {"nums": list(range(200)), "diff": 1}


def large_no_match(rng):
    return {"nums": [i * 3 for i in range(65)], "diff": 2}
