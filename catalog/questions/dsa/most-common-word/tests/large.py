"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def _banned_word(i):
    # Three lower case letters, different for each i from 0 to 99.
    return "x" + chr(97 + i // 26) + chr(97 + i % 26)


def many_banned(rng):
    # One hundred banned words, and a paragraph where only "ok" is allowed.
    banned = [_banned_word(i) for i in range(100)]
    tokens = ["ok"] * 5
    for _ in range(200):
        tokens.append(banned[rng.int(0, 99)])
    rng.shuffle(tokens)
    return {"paragraph": " ".join(tokens) + "!", "banned": banned}


def long_paragraph(rng):
    # "mix" appears 60 times in random capitals, every other allowed word only 30 times.
    tokens = ["Mix"] * 60
    for word in ["ab", "cd", "ef", "gh", "ij"]:
        tokens = tokens + [word] * 30
    cased = ["".join(c.upper() if rng.int(0, 1) == 1 else c for c in t) for t in tokens]
    rng.shuffle(cased)
    return {"paragraph": ", ".join(cased) + ".", "banned": ["gh"]}
