function canConvertWithin(a, b, k) {
    let now = b;
    let changes = 0;
    while (now !== a) {
        let i = 0;
        while (now[i] === a[i]) i++;
        now = now.slice(0, i) + a[i] + now.slice(i + 1);
        changes++;
    }
    return changes <= k;
}
