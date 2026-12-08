"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_LEN = 200
MAX_VALUE = 2 ** 31


def chain_200(rng):
    # Start with two small numbers and keep adding the chain's next number while it stays below 2^31 and the digits fit.
    terms = [rng.int(1, 9), rng.int(1, 9)]
    text = str(terms[0]) + str(terms[1])
    while True:
        nxt = terms[-1] + terms[-2]
        if nxt >= MAX_VALUE or len(text) + len(str(nxt)) > MAX_LEN:
            break
        terms.append(nxt)
        text += str(nxt)
    return {"num": text}


def random_200(rng):
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(MAX_LEN))}


def zeros_200(rng):
    return {"num": "0" * MAX_LEN}
