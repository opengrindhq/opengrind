def mice_and_cheese(reward1: list[int], reward2: list[int], k: int) -> int:
    # Let the second mouse eat everything, and note what each cheese would gain by switching.
    all_second = 0
    gains = []
    for i in range(len(reward1)):
        a, b = reward1[i], reward2[i]
        all_second += b
        gain = a - b
        gains.append(gain)
    # Then switch the k cheeses with the biggest gains.
    biggest = sorted(gains, reverse=True)
    total = all_second
    for j in range(k):
        taken = biggest[j]
        total += taken
    return total
