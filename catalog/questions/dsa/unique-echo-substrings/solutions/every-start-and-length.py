def distinct_echo_substrings(text: str) -> int:
    n = len(text)
    seen = set()
    for half in range(1, n // 2 + 1):
        for start in range(n - 2 * half + 1):
            end = start + 2 * half
            piece = text[start:start + half]
            after = text[start + half:end]
            if piece == after:
                seen.add(piece + after)
    return len(seen)
