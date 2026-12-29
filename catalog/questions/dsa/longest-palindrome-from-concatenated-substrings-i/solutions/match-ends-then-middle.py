def longest_palindrome(s: str, t: str) -> int:
    starts_in_s = palindromes_at(s)[0]
    ends_in_t = palindromes_at(t)[1]
    best = 0
    # The joined word begins at s[i] and finishes at t[j].
    for i in range(len(s)):
        for j in range(len(t)):
            left, right = i, j
            while left < len(s) and right >= 0 and s[left] == t[right]:
                left += 1
                right -= 1
            pairs = left - i
            # What is left for the middle comes from one string alone.
            from_s = starts_in_s[left] if left < len(s) else 0
            from_t = ends_in_t[right] if right >= 0 else 0
            middle = max(from_s, from_t)
            length = 2 * pairs + middle
            best = max(best, length)
    return best


def palindromes_at(text: str) -> tuple[list[int], list[int]]:
    # The longest palindrome that starts at each letter, and the longest that ends at each letter.
    starting = [0] * len(text)
    ending = [0] * len(text)
    for center in range(2 * len(text) - 1):  # each letter, and each gap between two letters
        left = center // 2
        right = left + center % 2
        while left >= 0 and right < len(text) and text[left] == text[right]:
            length = right - left + 1
            starting[left] = max(starting[left], length)
            ending[right] = max(ending[right], length)
            left -= 1
            right += 1
    return starting, ending
