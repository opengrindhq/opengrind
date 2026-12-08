def get_happy_string(n, k):
    # Wrong on purpose: after the first letter, each group is sized as if three letters were allowed.
    total = 3 * 2 ** (n - 1)
    if k > total:
        return ""
    idx = k - 1
    block = 2 ** (n - 1)
    first = "abc"[idx // block]
    idx %= block
    result = [first]
    prev = first
    for remaining in range(n - 2, -1, -1):
        size = 3 ** remaining
        choices = [c for c in "abc" if c != prev]
        nxt = choices[idx // size]
        idx %= size
        result.append(nxt)
        prev = nxt
    return "".join(result)
