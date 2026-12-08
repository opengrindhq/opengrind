def decode_at_index(s: str, k: int) -> str:
    # Wrong on purpose: after a digit, one copy's length is taken off k once, not reduced to the remainder.
    size = 0
    for ch in s:
        size = size * int(ch) if ch.isdigit() else size + 1
    for ch in reversed(s):
        if ch.isdigit():
            size //= int(ch)
            if k > size:
                k -= size
        else:
            if k == size:
                return ch
            size -= 1
    return ""
