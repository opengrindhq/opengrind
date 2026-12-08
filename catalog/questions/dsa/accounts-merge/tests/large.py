"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _name(rng, length=6):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(length))


def chain_shuffled(rng):
    # Account i joins email i to email i + 1, so all 1001 emails end up as one person.
    emails = [f"c{i}@m.co" for i in range(1001)]
    accounts = [["Chain", emails[i], emails[i + 1]] for i in range(1000)]
    rng.shuffle(accounts)
    return {"accounts": accounts}


def distinct_people(rng):
    # A thousand people with one account each, and no email shared with anyone.
    accounts = [[_name(rng), f"s{i}@m.co"] for i in range(1000)]
    rng.shuffle(accounts)
    return {"accounts": accounts}


def pool_of_people(rng):
    # Forty people, each with 25 emails of their own. Every account takes some of one person's emails.
    people = [(_name(rng), [f"p{p}e{j}@m.co" for j in range(25)]) for p in range(40)]
    accounts = []
    for _ in range(1000):
        name, pool = people[rng.int(0, 39)]
        accounts.append([name] + rng.sample(pool, rng.int(1, 9)))
    return {"accounts": accounts}
