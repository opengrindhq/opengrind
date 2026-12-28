from itertools import product


def split_loop_max(strings: list[str]) -> str:
    best = ''
    for flips in product((False, True), repeat=len(strings)):
        pieces = [s[::-1] if f else s for s, f in zip(strings, flips)]
        loop = ''.join(pieces)
        # The largest line from this ring: every cut, read both ways round.
        top = max(text[j:] + text[:j] for text in (loop, loop[::-1]) for j in range(len(text)))
        if top > best:
            best = top
    return best
