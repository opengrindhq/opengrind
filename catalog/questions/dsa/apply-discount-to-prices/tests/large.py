"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 99_000
DECOYS = ["$", "5$", "$7$", "$1e5", "a$1", "$x", "1$2", "$$"]


def priced_mix(rng):
    # Prices, plain numbers, letter words and dollar-sign decoys, mixed at random, close to the length limit.
    words, size = [], 0
    while size < LIMIT:
        roll = rng.int(0, 4)
        if roll <= 1:
            digits = str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(rng.int(0, 8)))
            word = "$" + digits
        elif roll == 2:
            word = str(rng.int(1, 999)) + "$"
        elif roll == 3:
            word = "".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 5)))
        else:
            word = str(rng.int(1, 999))
        words.append(word)
        size += len(word) + 1
    return {"sentence": " ".join(words), "discount": rng.int(0, 100)}


def all_max_prices(rng):
    # Every word is a ten-digit price, the largest allowed.
    return {"sentence": " ".join(["$9999999999"] * 8000), "discount": 37}


def decoys(rng):
    # Almost every word is a dollar-sign decoy, with a price now and then.
    words, size = [], 0
    while size < LIMIT:
        if rng.int(0, 3) == 0:
            word = "$" + str(rng.int(1, 9999))
        else:
            word = DECOYS[rng.int(0, len(DECOYS) - 1)]
        words.append(word)
        size += len(word) + 1
    return {"sentence": " ".join(words), "discount": rng.int(1, 99)}
