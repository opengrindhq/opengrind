# Wrong on purpose: handles single digits and even lengths, but skips odd lengths of three or more digits.
def find_palindromes(n: int) -> list[int]:
    result = list(range(1, min(n, 9) + 1))
    for length in range(2, len(str(n)) + 1, 2):
        half = length // 2
        for prefix in range(10 ** (half - 1), 10 ** half):
            digits = str(prefix)
            value = int(digits + digits[::-1])
            if value > n:
                break
            result.append(value)
    return result
