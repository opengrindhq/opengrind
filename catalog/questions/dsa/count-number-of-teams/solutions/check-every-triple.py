def num_teams(rating):
    n = len(rating)
    total = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                a, b, c = rating[i], rating[j], rating[k]
                if a < b < c or a > b > c:
                    total += 1
    return total
