def max_matched(g: list[int], s: list[int]) -> int:
    # Wrong on purpose: ignores parity and uses the usual cookie-matching greedy.
    kids = sorted(g)
    cookies = sorted(s)
    i = 0
    for cookie in cookies:
        if i < len(kids) and cookie >= kids[i]:
            i += 1
    return i
