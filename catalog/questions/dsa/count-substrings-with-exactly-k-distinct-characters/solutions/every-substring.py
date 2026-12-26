def count_k_distinct(s: str, k: int) -> int:
    total = 0
    for start in range(len(s)):
        seen = set()
        found = 0  # substrings from this start with exactly k different letters
        for end in range(start, len(s)):
            seen.add(s[end])
            if len(seen) > k:
                break  # every longer one holds these letters too
            if len(seen) == k:
                found += 1
        total += found
    return total
