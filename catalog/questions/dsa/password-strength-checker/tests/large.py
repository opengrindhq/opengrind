ALNUM = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
LOWER = "abcdefghijklmnopqrstuvwxyz"
UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
DIGITS = "0123456789"


def random_passwords(rng):
    words = ["".join(ALNUM[rng.int(0, 61)] for _ in range(rng.int(3, 10))) for _ in range(100)]
    passwords = ["".join(ALNUM[rng.int(0, 61)] for _ in range(rng.int(0, 30))) for _ in range(10000)]
    return {"passwords": passwords, "common_words": words}


def long_mixed(rng):
    # Every password at the length limit, so the length rule never fires.
    words = ["".join(ALNUM[rng.int(0, 61)] for _ in range(10)) for _ in range(100)]
    passwords = ["".join(ALNUM[rng.int(0, 61)] for _ in range(30)) for _ in range(10000)]
    return {"passwords": passwords, "common_words": words}


def digit_runs(rng):
    # Each password is drawn from one character class, so the all-digit and all-letter rules fire often.
    words = ["word" + str(i) for i in range(100)]
    passwords = []
    for _ in range(10000):
        pool = [DIGITS, LOWER, UPPER, ALNUM][rng.int(0, 3)]
        passwords.append("".join(pool[rng.int(0, len(pool) - 1)] for _ in range(rng.int(0, 30))))
    return {"passwords": passwords, "common_words": words}
