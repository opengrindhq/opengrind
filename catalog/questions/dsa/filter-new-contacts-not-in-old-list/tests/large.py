"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_contacts(rng):
    old_names = ["n" + str(rng.int(0, 999_999)) for _ in range(N)]
    old_phones = [str(rng.int(1_000_000, 9_999_999)) for _ in range(N)]
    new_names = ["n" + str(rng.int(0, 999_999)) for _ in range(N)]
    new_phones = [str(rng.int(1_000_000, 9_999_999)) for _ in range(N)]
    return {"old_names": old_names, "old_phones": old_phones, "new_names": new_names, "new_phones": new_phones}


def disjoint_contacts(rng):
    # No name or phone in the new list appears in the old list, so every position is kept.
    old_names = ["o" + str(i) for i in range(N)]
    old_phones = [str(1_000_000 + i) for i in range(N)]
    new_names = ["w" + str(i) for i in range(N)]
    new_phones = [str(9_000_000 + i) for i in range(N)]
    return {"old_names": old_names, "old_phones": old_phones, "new_names": new_names, "new_phones": new_phones}


def all_match_contacts(rng):
    # Every new contact reuses an old phone number under a new name, so nothing is kept.
    old_names = ["o" + str(i) for i in range(N)]
    old_phones = [str(1_000_000 + i) for i in range(N)]
    rng.shuffle(old_phones)
    new_names = ["w" + str(i) for i in range(N)]
    new_phones = list(old_phones)
    rng.shuffle(new_phones)
    return {"old_names": old_names, "old_phones": old_phones, "new_names": new_names, "new_phones": new_phones}
