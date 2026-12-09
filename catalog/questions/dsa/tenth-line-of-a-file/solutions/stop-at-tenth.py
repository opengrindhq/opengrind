def tenth_line(text):
    start = 0
    for _ in range(9):
        newline = text.find("\n", start)
        if newline == -1:
            return ""
        start = newline + 1
    end = text.find("\n", start)
    return text[start:] if end == -1 else text[start:end]
