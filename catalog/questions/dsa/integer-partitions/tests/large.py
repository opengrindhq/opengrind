# Each generator returns the arguments for one large test. The answer lists every partition, so n stays at 18 or below to keep the stored answer small.


def max_n(rng):
    return {"n": 18}


def one_less(rng):
    return {"n": 17}


def two_less(rng):
    return {"n": 16}
