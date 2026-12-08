def license_key_formatting(s: str, k: int) -> str:
    key = s.replace("-", "").upper()
    groups = []
    end = len(key)
    while end > 0:
        groups.append(key[max(0, end - k):end])
        end -= k
    return "-".join(reversed(groups))
