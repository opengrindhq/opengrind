def longest_palindrome(s: str, t: str) -> int:
    # Wrong on purpose: it searches s + t as one word, so letters at the end of s and the start of t can never be left out.
    joined = s + t
    best = 0
    for start in range(len(joined)):
        for end in range(start + 1, len(joined) + 1):
            word = joined[start:end]
            if word == word[::-1]:
                best = max(best, end - start)
    return best
