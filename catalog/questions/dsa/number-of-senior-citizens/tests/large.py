"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_fleet(rng):
    # 100 passengers with random genders and ages. Phones and seats are distinct by construction.
    details = []
    for i in range(100):
        phone = "%010d" % (1000000000 + 7 * i + rng.int(0, 6))
        gender = "MFO"[rng.int(0, 2)]
        age = "%02d" % rng.int(0, 99)
        seat = "%02d" % i
        details.append(phone + gender + age + seat)
    return {"details": details}


def all_seniors_fleet(rng):
    # 100 passengers, every one aged 61 to 99.
    details = []
    for i in range(100):
        phone = "%010d" % (2000000000 + 7 * i + rng.int(0, 6))
        gender = "MFO"[rng.int(0, 2)]
        age = "%02d" % rng.int(61, 99)
        seat = "%02d" % i
        details.append(phone + gender + age + seat)
    return {"details": details}


def no_seniors_fleet(rng):
    # 100 passengers, every one aged 0 to 60, so the boundary value 60 can appear.
    details = []
    for i in range(100):
        phone = "%010d" % (3000000000 + 7 * i + rng.int(0, 6))
        gender = "MFO"[rng.int(0, 2)]
        age = "%02d" % rng.int(0, 60)
        seat = "%02d" % i
        details.append(phone + gender + age + seat)
    return {"details": details}
