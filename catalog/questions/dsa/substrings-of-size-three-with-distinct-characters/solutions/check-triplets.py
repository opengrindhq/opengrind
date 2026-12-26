def count_good_substrings(s):
    count = 0
    for i in range(len(s) - 2):
        first, second, third = s[i], s[i + 1], s[i + 2]
        if first != second and first != third and second != third:
            count += 1
    return count
