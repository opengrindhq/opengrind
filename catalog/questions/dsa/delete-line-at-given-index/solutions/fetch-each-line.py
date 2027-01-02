def delete_line(text: str, index: int) -> str:
    total = text.count("\n") + 1
    kept = []
    for number in range(total):
        if number == index:
            continue
        # The text can't say where a line starts, so walk there from the top.
        start = 0
        for _ in range(number):
            start = text.index("\n", start) + 1
        end = text.find("\n", start)
        if end == -1:
            end = len(text)
        line = text[start:end]
        kept.append(line)
    return "\n".join(kept)
