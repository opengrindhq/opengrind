function printSeries(n, k) {
    const out = [];
    function walk(x, falling) {
        if (falling) {
            out.push(x);
            if (x <= 0) {
                walk(x + k, false);
            } else {
                walk(x - k, true);
            }
        } else {
            if (x > n) {
                return;
            }
            out.push(x);
            walk(x + k, false);
        }
    }
    walk(n, true);
    return out;
}
