def delete_line(text: str, index: int) -> str:
    # Wrong on purpose: treats the number as counting from 1.
    lines = text.split("\n")
    del lines[index - 1]
    return "\n".join(lines)
