def number_of_powerful_int(start, finish, limit, s):
    count = 0
    for x in range(start, finish + 1):
        if str(x).endswith(s):
            count += 1
    return count
