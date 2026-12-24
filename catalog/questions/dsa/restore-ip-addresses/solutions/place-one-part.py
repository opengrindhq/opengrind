def restore_ip_addresses(s: str) -> list[str]:
    answers = []
    parts = []  # the parts taken so far, shared by every call

    def place(start: int) -> None:
        if len(parts) == 4:
            if start == len(s):
                address = ".".join(parts)
                answers.append(address)
            return
        for length in (1, 2, 3):
            end = start + length
            if end > len(s):
                break
            part = s[start:end]
            value = int(part)
            leading_zero = length > 1 and part[0] == "0"
            allowed = value <= 255 and not leading_zero
            if not allowed:
                continue
            parts.append(part)
            place(end)
            parts.pop()

    place(0)
    return answers
