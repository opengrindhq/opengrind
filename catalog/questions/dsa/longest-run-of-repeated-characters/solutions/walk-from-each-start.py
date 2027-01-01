def longest_run(text: str) -> str:
    best_start, best_len = 0, 1
    for start in range(len(text)):
        end = start + 1
        while end < len(text) and text[end] == text[start]:
            end += 1
        length = end - start
        if length >= best_len:
            best_start, best_len = start, length
    return text[best_start:best_start + best_len]
