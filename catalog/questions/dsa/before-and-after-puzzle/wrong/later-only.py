def before_and_after(phrases: list[str]) -> list[str]:
    # Wrong on purpose: only a phrase later in the list may come second.
    words = [p.split() for p in phrases]
    merged = set()
    for i in range(len(words)):
        for j in range(i + 1, len(words)):
            if words[j][0] == words[i][-1]:
                merged.add(" ".join(words[i] + words[j][1:]))
    return sorted(merged)
