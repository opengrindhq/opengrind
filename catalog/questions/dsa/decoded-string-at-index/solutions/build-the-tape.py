def decode_at_index(s: str, k: int) -> str:
    tape: list[str] = []
    for ch in s:
        if ch.isdigit():
            tape = tape * int(ch)
        else:
            tape.append(ch)
    return tape[k - 1]
