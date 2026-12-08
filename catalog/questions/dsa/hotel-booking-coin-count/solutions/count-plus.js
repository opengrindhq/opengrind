function countCoins(queries) {
    let count = 0;
    for (const q of queries) {
        if (q[0] === '+') count++;
    }
    return count;
}
