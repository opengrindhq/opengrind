def count_palindromes_from(s: str, start: int, min_len: int) -> int:
    first = start - 1
    count = 0
    for last in range(first + min_len - 1, len(s)):
        # Compare the two ends, then the next pair in, until a pair differs or the middle is reached.
        low, high = first, last
        while low < high and s[low] == s[high]:
            low += 1
            high -= 1
        if low >= high:
            count += 1
    return count
