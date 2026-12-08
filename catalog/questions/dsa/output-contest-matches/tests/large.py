# Generators for the sized tests. Each takes the harness's seeded rng and returns the arguments by name.
# Each size is a power of 2 and is used by exactly one test.


def size_32(rng):
    return {"n": 32}


def size_64(rng):
    return {"n": 64}


def size_128(rng):
    return {"n": 128}


def size_256(rng):
    return {"n": 256}


def size_512(rng):
    return {"n": 512}


def size_1024(rng):
    return {"n": 1024}


def size_2048(rng):
    return {"n": 2048}


def size_4096(rng):
    return {"n": 4096}


def size_8192(rng):
    return {"n": 8192}


def size_16384(rng):
    return {"n": 16384}


def size_32768(rng):
    return {"n": 32768}


def size_65536(rng):
    return {"n": 65536}
