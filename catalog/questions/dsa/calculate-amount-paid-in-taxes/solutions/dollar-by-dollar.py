def calculate_tax(brackets: list[list[int]], income: int) -> float:
    cents = 0  # one dollar at p percent owes p cents
    for dollar in range(1, income + 1):
        # The first bracket that reaches this dollar is the one that taxes it.
        for i in range(len(brackets)):
            upper, percent = brackets[i]
            if dollar <= upper:
                cents += percent
                break
    return cents / 100
