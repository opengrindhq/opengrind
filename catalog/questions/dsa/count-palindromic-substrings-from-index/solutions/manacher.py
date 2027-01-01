def count_palindromes_from(s: str, start: int, min_len: int) -> int:
    # A separator on each side of every letter, so odd and even lengths both have a middle.
    text = ["#"]
    for letter in s:
        text.append(letter)
        text.append("#")
    m = len(text)

    # radius[i]: how many steps out from i the two sides still match.
    radius = [0] * m
    # The palindrome found so far that ends furthest right.
    left = right = 0
    for i in range(m):
        known = 0
        if i < right:
            mirror = left + right - i
            known = min(right - i, radius[mirror])
        low, high = i - known - 1, i + known + 1
        while low >= 0 and high < m and text[low] == text[high]:
            low -= 1
            high += 1
        radius[i] = high - i - 1
        if high - 1 > right:
            left, right = low + 1, high - 1

    first = start - 1
    count = 0
    for last in range(first + min_len - 1, len(s)):
        length = last - first + 1
        middle = first + last + 1
        # The radius at a middle is also the length of the longest palindrome there.
        reach = radius[middle]
        if reach >= length:
            count += 1
    return count
