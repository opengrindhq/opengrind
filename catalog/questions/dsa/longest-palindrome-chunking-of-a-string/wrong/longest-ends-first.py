def longest_decomposition(text: str) -> int:
    # Wrong on purpose: the longest matching prefix and suffix are cut first.
    count = 0
    while text:
        for size in range(len(text) // 2, 0, -1):
            if text[:size] == text[-size:]:
                count += 2
                text = text[size:-size]
                break
        else:
            return count + 1
    return count
