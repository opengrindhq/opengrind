N = 100_000


def random_row(rng):
    chars = []
    for _ in range(N):
        if rng.int(0, 4) == 0:
            chars.append(" ")
        else:
            chars.append(chr(97 + rng.int(0, 25)))
    return {"text": "".join(chars)}


def repeated_pairs(rng):
    # Every word is the same two letters, so every word ties.
    return {"text": " ".join(["ab"] * 33333)}


def odd_crowd(rng):
    # 24,000 three-letter words, then an eight-letter even word, then a longer eleven-letter odd word.
    words = ["abc"] * 24000
    words.append("abcdefgh")
    words.append("abcdefghijk")
    return {"text": " ".join(words)}


def short_pairs_then_longer(rng):
    # 33,332 two-letter words, then the only longer even word at the very end.
    return {"text": " ".join(["ab"] * 33332 + ["abcd"])}
