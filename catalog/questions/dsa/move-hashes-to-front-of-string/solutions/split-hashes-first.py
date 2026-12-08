def move_hashes_to_front(text: str) -> str:
    hashes = ''.join(c for c in text if c == '#')
    others = ''.join(c for c in text if c != '#')
    return hashes + others
