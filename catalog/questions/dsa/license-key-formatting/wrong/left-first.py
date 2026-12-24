def license_key_formatting(s: str, k: int) -> str:
    # Wrong on purpose: cuts full blocks from the left, so the short block ends up last.
    key = s.replace("-", "").upper()
    groups = []
    for start in range(0, len(key), k):
        block = key[start:start + k]
        groups.append(block)
    return "-".join(groups)
