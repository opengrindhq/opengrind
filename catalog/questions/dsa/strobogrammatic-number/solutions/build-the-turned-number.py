def is_strobogrammatic(num: str) -> bool:
    turn = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"}
    turned = []
    for i in range(len(num) - 1, -1, -1):
        digit = num[i]
        partner = turn.get(digit)
        if partner is None:  # this digit can't be turned
            return False
        turned.append(partner)
    return "".join(turned) == num
