from collections import Counter


def original_digits(s: str) -> str:
    c = Counter(s)
    count = [0] * 10
    # Zero, two, four, six and eight each have a letter that no other digit word uses.
    count[0] = c["z"]
    count[2] = c["w"]
    count[4] = c["u"]
    count[6] = c["x"]
    count[8] = c["g"]
    # The rest share letters with those words, so the shared letters come out before reading them.
    count[1] = c["o"] - count[0] - count[2] - count[4]
    count[3] = c["h"] - count[8]
    count[5] = c["f"] - count[4]
    count[7] = c["s"] - count[6]
    count[9] = c["i"] - count[5] - count[6] - count[8]
    return "".join(str(d) * count[d] for d in range(10))
