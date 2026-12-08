def split_message(message: str, limit: int) -> list[str]:
    # Wrong on purpose: every tag is taken to be as wide as the last piece's tag.
    total = len(message)
    for k in range(1, total + 1):
        width = len(str(k))
        full = limit - 3 - 2 * width
        if k > 1 and full < 1:
            continue
        last = total - (k - 1) * full
        if 1 <= last <= limit - 3 - 2 * width:
            pieces = []
            start = 0
            for i in range(1, k):
                pieces.append(message[start:start + full] + f"<{i}/{k}>")
                start += full
            pieces.append(message[start:] + f"<{k}/{k}>")
            return pieces
    return []
