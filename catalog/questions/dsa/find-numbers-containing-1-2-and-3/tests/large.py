N = 100000

# Random values across the whole range; only a few of them contain all three digits.
def random_list(rng):
    return {"nums": [rng.int(0, 1000000000) for _ in range(N)]}

# Every value starts with 1, 2, 3, so almost all of them qualify.
def digit_heavy(rng):
    return {"nums": [123000000 + rng.int(0, 999999) for _ in range(N)]}

# A small pool of values repeated many times, so the answer is much shorter than the list.
def repeats(rng):
    pool = [rng.int(0, 1000000000) for _ in range(500)]
    return {"nums": [pool[rng.int(0, 499)] for _ in range(N)]}
