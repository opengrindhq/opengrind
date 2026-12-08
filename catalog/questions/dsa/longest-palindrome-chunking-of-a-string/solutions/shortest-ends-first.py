def longest_decomposition(text: str) -> int:
    count = 0
    while text:
        for size in range(1, len(text) // 2 + 1):
            if text[:size] == text[-size:]:
                count += 2
                text = text[size:-size]
                break
        else:
            return count + 1
    return count
