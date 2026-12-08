def last_remaining(n):
    row = list(range(1, n + 1))
    from_left = True
    while len(row) > 1:
        if from_left:
            row = row[1::2]
        else:
            row = row[-2::-2][::-1]
        from_left = not from_left
    return row[0]
