def decode_at_index(s: str, k: int) -> str:
    size = 0
    for ch in s:
        size = size * int(ch) if ch.isdigit() else size + 1
    t = k - 1  # zero-based position in the tape
    for ch in reversed(s):
        if ch.isdigit():
            size //= int(ch)
            t %= size
        else:
            if t == size - 1:
                return ch
            size -= 1
    return ""
