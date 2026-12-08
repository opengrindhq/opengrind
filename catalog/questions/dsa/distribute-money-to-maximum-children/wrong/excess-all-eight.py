def dist_money(money: int, children: int) -> int:
    # Incorrectly assumes that if every child can get 8, all children keep 8 despite excess money
    if money < children:
        return -1
    money -= children
    count = money // 7
    rem = money % 7
    if count >= children:
        return children
    if count == children - 1 and rem == 3:
        return count - 1
    return count
