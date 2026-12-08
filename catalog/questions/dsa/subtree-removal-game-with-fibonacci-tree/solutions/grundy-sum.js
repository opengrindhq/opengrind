function canAliceWin(n) {
    if (n <= 2) return false;
    const value = new Array(n).fill(0);
    value[1] = 1;
    value[2] = 1;
    for (let k = 3; k < n; k++) value[k] = 1 + (value[k - 2] ^ value[k - 1]);
    return (value[n - 2] ^ value[n - 1]) !== 0;
}
