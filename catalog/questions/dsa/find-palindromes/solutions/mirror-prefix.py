def find_palindromes(n: int) -> list[int]:
    result = []
    for length in range(1, len(str(n)) + 1):
        half = (length + 1) // 2
        for prefix in range(10 ** (half - 1), 10 ** half):
            digits = str(prefix)
            tail = digits[:-1] if length % 2 else digits
            value = int(digits + tail[::-1])
            if value > n:
                break
            result.append(value)
    return result
