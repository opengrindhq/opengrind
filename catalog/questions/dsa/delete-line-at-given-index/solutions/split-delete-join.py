def delete_line(text: str, index: int) -> str:
    lines = text.split("\n")
    kept = []
    for number in range(len(lines)):
        if number != index:
            kept.append(lines[number])
    result = "\n".join(kept)
    return result
