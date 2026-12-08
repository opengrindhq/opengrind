"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOKENS = ["&amp;", "&quot;", "&apos;", "&gt;", "&lt;", "&frasl;", "&", "&amp", "&amp;quot;", "&copy;",
          "a", "b", " ", ";", "\t", "x y", "&&", "q;"]


def amp_quot_repeat(rng):
    # Every code decodes once to text that looks like another code. Ten characters a time, 10,000 times.
    return {"text": "&amp;quot;" * (N // 10)}


def random_tokens(rng):
    parts, size = [], 0
    while size < N:
        token = TOKENS[rng.int(0, len(TOKENS) - 1)]
        parts.append(token)
        size += len(token)
    return {"text": "".join(parts)[:N]}


def plain_with_ampersands(rng):
    letters = "abcdefghij klmnop"
    chars = [letters[rng.int(0, len(letters) - 1)] for _ in range(N)]
    for pos in range(0, N, 997):
        chars[pos] = "&"
    return {"text": "".join(chars)}
