def second_most_frequent(words: list[str]) -> str:
    # Wrong on purpose: returns the second distinct word in the order the words first appear.
    seen = []
    for word in words:
        if word not in seen:
            seen.append(word)
    return seen[1] if len(seen) >= 2 else ""
