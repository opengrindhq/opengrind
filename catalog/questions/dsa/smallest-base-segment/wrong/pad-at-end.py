def smallest_base_segment(segment_size: int, missing_data: str) -> str:
    # Wrong on purpose: spare slots are padded with 'a' at the end instead of the front.
    freq = {}
    for ch in missing_data:
        freq[ch] = freq.get(ch, 0) + 1
    if len(freq) > segment_size:
        return "-1"
    k = 1
    while sum((f + k - 1) // k for f in freq.values()) > segment_size:
        k += 1
    base = "".join(c * ((f + k - 1) // k) for c, f in sorted(freq.items()))
    return base + "a" * (segment_size - len(base))
