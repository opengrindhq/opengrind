def is_substring_present(s: str) -> bool:
    backward = s[::-1]
    pieces = set()
    for i in range(len(s) - 1):
        piece = s[i:i + 2]
        pieces.add(piece)
    for j in range(len(backward) - 1):
        other = backward[j:j + 2]
        if other in pieces:
            return True
    return False
