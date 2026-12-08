def find_occurrences(text: str, first: str, second: str) -> list[str]:
    pattern = first + " " + second + " "
    found = []
    start = 0
    while True:
        at = text.find(pattern, start)
        if at == -1:
            break
        rest = text[at + len(pattern):]
        found.append(rest.split(" ")[0])
        start = at + 1
    return found
