def num_pairs_divisible_by60(time):
    total = 0
    for i in range(len(time)):
        for j in range(i + 1, len(time)):
            if (time[i] + time[j]) % 60 == 0:
                total += 1
    return total
