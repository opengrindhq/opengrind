def print_vertically(s: str) -> list[str]:
    words = s.split(" ")
    longest = max(len(word) for word in words)
    rows = []
    for i in range(longest):
        padded = ""
        for word in words:
            padded += word[i] if i < len(word) else " "
        row = padded.rstrip(" ")
        rows.append(row)
    return rows
