def max_a(n: int) -> int:
    result = most(n)
    return result


def most(presses: int) -> int:
    best = presses  # type an A with every press
    # The last copy happens after `start` presses. Leave room for select, copy and one paste.
    for start in range(1, presses - 2):
        copies = presses - start - 1  # the text already there, plus one for each paste
        kept = most(start)
        made = kept * copies
        best = max(best, made)
    return best
