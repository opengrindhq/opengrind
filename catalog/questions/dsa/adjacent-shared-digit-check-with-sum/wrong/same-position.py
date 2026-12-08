def audit_ids(ids: list[int]) -> list[int]:
    # Wrong on purpose: compares digits only at the same position.
    verified = 1
    total = sum(ids)
    for a, b in zip(ids, ids[1:]):
        sa, sb = str(a), str(b)
        if not any(x == y for x, y in zip(sa, sb)):
            verified = 0
    return [verified, total]
