N = 100_000


def _name(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 10)))


def _text(rng):
    return " ".join("".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 4))) for _ in range(rng.int(0, 20)))


def random_chat(rng):
    pool = [_name(rng) for _ in range(2000)]
    senders = [pool[rng.int(0, 1999)] for _ in range(N)]
    texts = [_text(rng) for _ in range(N)]
    return {"senders": senders, "texts": texts, "k": rng.int(1, 100)}


def many_senders(rng):
    senders = [_name(rng) for _ in range(N)]
    texts = [_text(rng) for _ in range(N)]
    return {"senders": senders, "texts": texts, "k": 1000}


def full_row(rng):
    # Every message at the text limit: 50 words, 99 characters.
    word_row = " ".join(["a"] * 50)
    return {"senders": ["zed"] * N, "texts": [word_row] * N, "k": 1}
