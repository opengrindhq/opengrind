def dist_money(money: int, children: int) -> int:
    if money < children:
        return -1
    money -= children
    count = money // 7
    rem = money % 7
    if count == children and rem == 0:
        return children
    if count >= children:
        return children - 1
    if count == children - 1 and rem == 3:
        return count - 1
    return count
