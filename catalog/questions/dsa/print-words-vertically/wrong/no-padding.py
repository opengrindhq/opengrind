def print_vertically(s: str) -> list[str]:
    # Wrong on purpose: a row takes letters only from the words that still have one, so later letters shift left.
    words = s.split(" ")
    rows = []
    for i in range(max(len(word) for word in words)):
        rows.append("".join(word[i] for word in words if i < len(word)))
    return rows
