def max_coins(piles: list[int]) -> int:
    arr = list(piles)
    total = 0
    rounds = len(arr) // 3

    for _ in range(rounds):
        mx1 = max(arr)  # the first participant's pile
        arr.remove(mx1)
        mx2 = max(arr)  # yours
        arr.remove(mx2)
        total += mx2
        mn = min(arr)  # the third participant's pile
        arr.remove(mn)

    return total
