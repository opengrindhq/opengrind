def print_vertically(s: str) -> list[str]:
    # Wrong on purpose: a row takes letters only from the words that still have one, so later letters shift left.
    words = s.split(" ")
    longest = max(len(word) for word in words)
    rows = []
    for i in range(longest):
        row = ""
        for word in words:
            if i < len(word):
                row += word[i]
        rows.append(row)
    return rows
