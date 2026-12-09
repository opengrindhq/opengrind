def tenth_line(text):
    if text.count("\n") < 10:
        return ""
    return text.split("\n")[9]
