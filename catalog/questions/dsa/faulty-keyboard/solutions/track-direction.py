from collections import deque


def final_string(s: str) -> str:
    text = deque()
    flipped = False
    for c in s:
        if c == "i":
            flipped = not flipped
        elif flipped:
            text.appendleft(c)
        else:
            text.append(c)
    return "".join(reversed(text)) if flipped else "".join(text)
