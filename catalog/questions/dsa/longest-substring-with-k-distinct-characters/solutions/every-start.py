def longest_exact_distinct(s: str, k: int) -> int:
    best = 0
    for start in range(len(s)):
        seen = set()
        shortest = 0  # letters read until there are k different ones
        while start + shortest < len(s) and len(seen) < k:
            seen.add(s[start + shortest])
            shortest += 1
        longest = shortest
        if len(seen) < k:
            break  # the string ran out, and it will for every later start too
        for end in range(start + shortest, len(s)):
            seen.add(s[end])
            if len(seen) > k:
                break  # every longer one holds this letter too
            longest += 1
        best = max(best, longest)
    return best
