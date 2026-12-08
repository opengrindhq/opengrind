SYM = "AHIMOTUVWXY"


def mirror_row(rng):
    half = "".join(SYM[rng.int(0, 10)] for _ in range(50000))
    return {"s": half + half[::-1]}


def random_letters(rng):
    letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    return {"s": "".join(letters[rng.int(0, 25)] for _ in range(100000))}


def mirror_odd_trap(rng):
    half = "".join(SYM[rng.int(0, 10)] for _ in range(49999))
    return {"s": half + "B" + half[::-1]}
