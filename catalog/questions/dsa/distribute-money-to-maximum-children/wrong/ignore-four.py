def dist_money(money: int, children: int) -> int:
    # Misses the condition where one child is left with 4 dollars
    if money < children:
        return -1
    money -= children
    count = money // 7
    rem = money % 7
    if count == children and rem == 0:
        return children
    if count >= children:
        return children - 1
    return count
