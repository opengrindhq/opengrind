def tenth_line(text):
    lines = [line for line in text.split("\n") if line != ""]
    return lines[9] if len(lines) > 9 else ""
