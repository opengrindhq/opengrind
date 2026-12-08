def restore_ip_addresses(s: str) -> list[str]:
    # Wrong on purpose: a part only has to be one to three digits with no leading zero.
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
            if part != "0" and part[0] == "0":
                continue
            parts.append(part)
            place(end)
            parts.pop()

    place(0)
    return answers
