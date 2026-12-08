def max_removals(source: str, pattern: str, target_indices: list[int]) -> int:
    # Wrong on purpose: reads the pattern at its leftmost positions, then removes every target that is not used.
    used = set()
    j = 0
    for i, ch in enumerate(source):
        if j < len(pattern) and ch == pattern[j]:
            used.add(i)
            j += 1
    return sum(1 for t in target_indices if t not in used)
