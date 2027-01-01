def longest_run(text: str) -> str:
    # Wrong on purpose: a run is measured only when a different letter comes, so the last one never is.
    best_start, best_len = 0, 1
    start = 0
    for i in range(1, len(text)):
        if text[i] != text[start]:
            length = i - start
            if length >= best_len:
                best_start, best_len = start, length
            start = i
    return text[best_start:best_start + best_len]
