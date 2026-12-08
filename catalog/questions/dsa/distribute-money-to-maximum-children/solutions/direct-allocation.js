function distMoney(money, children) {
    if (money < children) {
        return -1;
    }
    money -= children;
    const count = Math.floor(money / 7);
    const rem = money % 7;
    if (count === children && rem === 0) {
        return children;
    }
    if (count >= children) {
        return children - 1;
    }
    if (count === children - 1 && rem === 3) {
        return count - 1;
    }
    return count;
}
