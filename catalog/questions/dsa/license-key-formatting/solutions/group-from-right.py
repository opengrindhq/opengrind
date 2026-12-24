def license_key_formatting(s: str, k: int) -> str:
    key = s.replace("-", "").upper()
    groups = []
    end = len(key)  # how many characters are still uncut
    while end > 0:
        start = max(0, end - k)  # the last cut may reach past the front
        block = key[start:end]
        groups.append(block)
        end -= k
    return "-".join(reversed(groups))
