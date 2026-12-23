from collections import Counter


def reorganize_string(s: str) -> str:
    # Wrong on purpose: fills the places without first checking that the most common letter fits.
    n = len(s)
    out = [""] * n
    slot = 0
    for letter, count in Counter(s).most_common():
        for copy in range(count):
            out[slot] = letter
            slot += 2
            if slot >= n:
                slot = 1
    return "".join(out)
