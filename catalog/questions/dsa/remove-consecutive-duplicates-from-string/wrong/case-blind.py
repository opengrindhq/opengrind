def remove_consecutive_duplicates(s: str) -> str:
    # Wrong on purpose: compare letters without regard to case.
    kept = []
    for ch in s:
        if not kept or kept[-1].lower() != ch.lower():
            kept.append(ch)
    return ''.join(kept)
