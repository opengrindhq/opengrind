def find_palindromes(n: int) -> list[int]:
    result = []
    for value in range(1, n + 1):
        text = str(value)
        if text == text[::-1]:
            result.append(value)
    return result
