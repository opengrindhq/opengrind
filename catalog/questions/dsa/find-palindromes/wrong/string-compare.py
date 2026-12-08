# Wrong on purpose: compares the text of each palindrome with the text of N.
def find_palindromes(n: int) -> list[int]:
    limit = str(n)
    result = []
    for length in range(1, len(limit) + 1):
        half = (length + 1) // 2
        for prefix in range(10 ** (half - 1), 10 ** half):
            digits = str(prefix)
            tail = digits[:-1] if length % 2 else digits
            text = digits + tail[::-1]
            if text <= limit:
                result.append(int(text))
    return result
