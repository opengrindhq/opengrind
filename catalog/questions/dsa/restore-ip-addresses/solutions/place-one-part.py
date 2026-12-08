def restore_ip_addresses(s: str) -> list[str]:
    answers = []
    parts = []

    def valid(part: str) -> bool:
        return part == "0" or (part[0] != "0" and int(part) <= 255)

    def place(start: int) -> None:
        if len(parts) == 4:
            if start == len(s):
                answers.append(".".join(parts))
            return
        for length in (1, 2, 3):
            end = start + length
            if end > len(s):
                break
            part = s[start:end]
            if not valid(part):
                continue
            parts.append(part)
            place(end)
            parts.pop()

    place(0)
    return answers
