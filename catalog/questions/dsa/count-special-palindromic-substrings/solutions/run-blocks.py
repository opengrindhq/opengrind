def count_special_palindromes(s):
    chars = []
    lens = []
    for c in s:
        if chars and chars[-1] == c:
            lens[-1] += 1
        else:
            chars.append(c)
            lens.append(1)
    total = sum(n * (n - 1) // 2 for n in lens)
    for j in range(1, len(chars) - 1):
        if lens[j] == 1 and chars[j - 1] == chars[j + 1]:
            total += min(lens[j - 1], lens[j + 1])
    return total
