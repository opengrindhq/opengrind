def get_happy_string(n: int, k: int) -> str:
    # Each first letter starts a group of 2^(n-1) valid strings.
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
        # After the first letter, each position has two allowed letters, and 2^remaining strings under each.
        size = 2 ** remaining
        choices = [c for c in "abc" if c != prev]
        nxt = choices[idx // size]
        idx %= size
        result.append(nxt)
        prev = nxt
    return "".join(result)
