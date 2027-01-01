def concatenate_largest_digits(a: int, b: int, c: int) -> int:
    texts = [str(a), str(b), str(c)]
    answer = ""
    for text in texts:
        best = 0
        for i in range(1, len(text)):
            if text[i] > text[best]:
                best = i
        answer += text[best]
    return int(answer)
