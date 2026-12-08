def restore_ip_addresses(s: str) -> list[str]:
    # Wrong on purpose: a part may have a leading zero as long as its value is at most 255.
    answers = []
    parts = []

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
            if int(part) > 255:
                continue
            parts.append(part)
            place(end)
            parts.pop()

    place(0)
    return answers
