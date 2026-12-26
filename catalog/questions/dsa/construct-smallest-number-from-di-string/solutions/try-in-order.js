function smallestNumber(pattern) {
    const n = pattern.length + 1;
    const used = new Array(n + 1).fill(false);
    const chosen = [];

    function place(pos) {
        if (pos === n) {
            return true;
        }
        for (let d = 1; d <= n; d++) {
            if (used[d]) {
                continue;
            }
            if (pos > 0) {
                const last = chosen[chosen.length - 1];
                if (pattern[pos - 1] === "I" && !(last < d)) {
                    continue;
                }
                if (pattern[pos - 1] === "D" && !(last > d)) {
                    continue;
                }
            }
            used[d] = true;
            chosen.push(d);
            if (place(pos + 1)) {
                return true;
            }
            chosen.pop();
            used[d] = false;
        }
        return false;
    }

    place(0);
    return chosen.join("");
}
