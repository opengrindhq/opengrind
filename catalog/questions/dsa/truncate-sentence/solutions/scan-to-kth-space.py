def truncate_sentence(s: str, k: int) -> str:
    count = 0
    for i, ch in enumerate(s):
        if ch == " ":
            count += 1
            if count == k:
                return s[:i]
    return s
