def distinct_names(ideas: list[str]) -> int:
    # Group the ideas by first letter; each group holds the tails (the rest of each word).
    groups = [set() for _ in range(26)]
    for word in ideas:
        groups[ord(word[0]) - ord("a")].add(word[1:])
    total = 0
    for a in range(26):
        for b in range(26):
            if a == b or not groups[a] or not groups[b]:
                continue
            # A tail shared by both groups makes one of the swapped words already exist, so it is not free.
            shared = len(groups[a] & groups[b])
            total += (len(groups[a]) - shared) * (len(groups[b]) - shared)
    return total
