def license_key_formatting(s: str, k: int) -> str:
    # Wrong on purpose: cuts full blocks from the left, so the short block ends up last.
    key = s.replace("-", "").upper()
    groups = [key[i:i + k] for i in range(0, len(key), k)]
    return "-".join(groups)
