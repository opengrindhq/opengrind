function countArrangement(n) {
    const used = new Array(n + 1).fill(false);

    function place(pos) {
        if (pos > n) return 1;
        let total = 0;
        for (let v = 1; v <= n; v++) {
            if (!used[v] && (v % pos === 0 || pos % v === 0)) {
                used[v] = true;
                total += place(pos + 1);
                used[v] = false;
            }
        }
        return total;
    }

    return place(1);
}
