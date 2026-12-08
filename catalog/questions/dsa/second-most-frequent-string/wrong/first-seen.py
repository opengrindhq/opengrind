def second_most_frequent(words: list[str]) -> str:
    # Wrong on purpose: returns the second distinct word in the order each word first appears.
    seen = []
    for w in words:
        if w not in seen:
            seen.append(w)
    return seen[1] if len(seen) >= 2 else ""
