from collections import deque


def final_string(s: str) -> str:
    # Wrong on purpose: tracks the reversed state, then forgets to reverse the text at the end.
    text = deque()
    flipped = False
    for c in s:
        if c == "i":
            flipped = not flipped
        elif flipped:
            text.appendleft(c)
        else:
            text.append(c)
    return "".join(text)
