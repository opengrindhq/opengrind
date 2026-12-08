def print_vertically(s: str) -> list[str]:
    words = s.split(" ")
    rows = []
    for i in range(max(len(word) for word in words)):
        row = "".join(word[i] if i < len(word) else " " for word in words)
        rows.append(row.rstrip(" "))
    return rows
