def join(x: str, y: str) -> str:
    if x and y and x[-1] == y[0]:
        return x + y[1:]
    return x + y


def minimize_concatenated_length(words: list[str]) -> int:
    # Wrong on purpose: keep one string. Take the shorter join; on a tie, keep the join that puts the current string first.
    cur = words[0]
    for word in words[1:]:
        on_right, on_left = join(cur, word), join(word, cur)
        cur = on_left if len(on_left) < len(on_right) else on_right
    return len(cur)
