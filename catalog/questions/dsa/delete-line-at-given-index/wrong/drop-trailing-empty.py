def delete_line(text: str, index: int) -> str:
    # Wrong on purpose: splitlines drops a final empty line that still counts as a line.
    lines = text.splitlines()
    del lines[index]
    return "\n".join(lines)
