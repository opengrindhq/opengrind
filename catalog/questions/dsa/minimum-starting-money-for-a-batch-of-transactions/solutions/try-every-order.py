from itertools import permutations


def starting_money(transactions):
    most = 0
    for order in permutations(transactions):
        before = []  # how far down the money is before each transaction; negative means up
        starts = []  # the starting money each transaction asks for
        down = 0
        for cost, cashback in order:
            before.append(down)
            starts.append(down + cost)
            down += cost - cashback
        need = max(starts)
        most = max(most, need)
    return most
