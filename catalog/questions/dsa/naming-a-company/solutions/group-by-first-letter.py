def distinct_names(ideas: list[str]) -> int:
    # Group the ideas by first letter; each group holds the tails (the rest of each word).
    groups = [set() for _ in range(26)]
    for word in ideas:
        groups[ord(word[0]) - ord("a")].add(word[1:])
    used = [i for i in range(26) if groups[i]]
    total = 0
    for a in used:
        for b in used:
            if a == b:
                continue
            # A tail in both groups turns its word into a listed word, so it is not free.
            shared = groups[a] & groups[b]
            free_a = len(groups[a]) - len(shared)
            free_b = len(groups[b]) - len(shared)
            count = free_a * free_b
            total += count
    return total
