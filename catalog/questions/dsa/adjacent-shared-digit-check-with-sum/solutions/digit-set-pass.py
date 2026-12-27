def audit_ids(ids: list[int]) -> list[int]:
    verified = 1
    total = 0
    previous = None
    for value in ids:
        total += value
        digits = set(str(value))
        if previous is not None:
            shared = previous & digits
            if not shared:
                verified = 0
        previous = digits
    return [verified, total]
