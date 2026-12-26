def num_of_strings(patterns: list[str], word: str) -> int:
    # Wrong on purpose: only a pattern at the front of the word is counted.
    count = 0
    for p in patterns:
        front = word[:len(p)]
        if front == p:
            count += 1
    return count
