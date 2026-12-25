def num_teams(rating):
    n = len(rating)
    total = 0
    for i in range(n - 2):
        for j in range(i + 1, n - 1):
            for k in range(j + 1, n):
                a, b, c = rating[i], rating[j], rating[k]
                rises = a < b < c
                falls = a > b > c
                if rises or falls:
                    total += 1
    return total
