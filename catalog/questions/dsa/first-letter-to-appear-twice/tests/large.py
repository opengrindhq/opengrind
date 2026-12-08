def full_length_random(rng):
    chars = [chr(ord("a") + rng.int(0, 25)) for _ in range(100)]
    return {"s": "".join(chars)}


def full_length_late_repeat(rng):
    first26 = [chr(ord("a") + i) for i in range(26)]
    rng.shuffle(first26)
    rest = [chr(ord("a") + rng.int(0, 25)) for _ in range(74)]
    return {"s": "".join(first26 + rest)}


def full_length_immediate_repeat(rng):
    chars = ["z", "z"] + [chr(ord("a") + rng.int(0, 25)) for _ in range(98)]
    return {"s": "".join(chars)}
