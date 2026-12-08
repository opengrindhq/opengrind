def encode_string(s: str) -> str:
    # Wrong on purpose: only tries to repeat the whole string, never encodes a part of it.
    n = len(s)
    p = (s + s).find(s, 1)
    if p < n:
        cand = f'{n // p}[{s[:p]}]'
        if len(cand) < n:
            return cand
    return s
