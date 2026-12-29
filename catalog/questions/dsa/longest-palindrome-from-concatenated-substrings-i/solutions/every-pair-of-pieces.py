def longest_palindrome(s: str, t: str) -> int:
    # Every piece of s, the empty one included, is joined with every piece of t, the empty one included.
    longest = ""
    for i in range(len(s) + 1):
        for j in range(i, len(s) + 1):
            first = s[i:j]
            for k in range(len(t) + 1):
                for l in range(k, len(t) + 1):
                    word = first + t[k:l]
                    if len(word) > len(longest) and word == word[::-1]:
                        longest = word
    return len(longest)
