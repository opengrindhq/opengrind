def repeated_string_match(a: str, b: str) -> int:
    # Wrong on purpose: only the fewest copies that are long enough, never one more.
    copies = -(-len(b) // len(a))
    return copies if b in a * copies else -1
