def distinct_echo_substrings(text: str) -> int:
    # Wrong on purpose: the start range stops one short, so an echo that ends on the last letter is never seen.
    n = len(text)
    seen = set()
    for half in range(1, n // 2 + 1):
        for start in range(n - 2 * half):
            if text[start:start + half] == text[start + half:start + 2 * half]:
                seen.add(text[start:start + 2 * half])
    return len(seen)
