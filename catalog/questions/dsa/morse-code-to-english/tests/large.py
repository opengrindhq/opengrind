# Generators for the large tests: each takes the seeded rng and returns the arguments by name.

CODES = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..", "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----."]


def random_code(rng):
    return {"code": " ".join([CODES[rng.int(0, 35)] for _ in range(105000)])}


def all_zeros(rng):
    return {"code": " ".join(["-----"] * 83000)}


def cycle_codes(rng):
    return {"code": " ".join([CODES[i % 36] for i in range(105000)])}
