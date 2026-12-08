def join(x: str, y: str) -> str:
    if x and y and x[-1] == y[0]:
        return x + y[1:]
    return x + y


def minimize_concatenated_length(words: list[str]) -> int:
    # Wrong on purpose: keep one string. Take the shorter join; on a tie, keep the join that puts the current string first.
    cur = words[0]
    for word in words[1:]:
        left, right = join(cur, word), join(word, cur)
        cur = right if len(right) < len(left) else left
    return len(cur)
