def number_of_powerful_int(start, finish, limit, s):
    count = 0
    for x in range(start, finish + 1):
        text = str(x)
        if text.endswith(s) and all(ch <= str(limit) for ch in text):
            count += 1
    return count
