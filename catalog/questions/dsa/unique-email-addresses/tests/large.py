"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def long_locals(rng):
    # 100 addresses at the 100-character limit: each local name is 88 characters, the domain is 11 plus "@".
    emails = []
    for _ in range(100):
        chars = [LETTERS[rng.int(0, 25)]]
        for _ in range(86):
            chars.append((LETTERS + ".")[rng.int(0, 26)])
        chars.append(LETTERS[rng.int(0, 25)])
        emails.append("".join(chars) + "@mailer.zone")
    return {"emails": emails}


def random_pool(rng):
    # A few names, with random dots and plus-suffixes, so many addresses reach the same mailbox.
    names = ["ann", "bob", "kai", "lu", "zed"]
    domains = ["mailer.zone", "other.zone"]
    emails = []
    for _ in range(100):
        name = names[rng.int(0, len(names) - 1)]
        local = ""
        for k, ch in enumerate(name):
            local += ch
            if k < len(name) - 1 and rng.int(0, 2) == 0:
                local += "."
        if rng.int(0, 2) == 0:
            local += "+" + names[rng.int(0, len(names) - 1)]
        emails.append(local + "@" + domains[rng.int(0, 1)])
    return {"emails": emails}


def distinct_large(rng):
    # 100 addresses that all differ: the answer is 100.
    emails = []
    for i in range(100):
        emails.append("u" + LETTERS[i // 10] + LETTERS[i % 10] + "@mailer.zone")
    return {"emails": emails}
