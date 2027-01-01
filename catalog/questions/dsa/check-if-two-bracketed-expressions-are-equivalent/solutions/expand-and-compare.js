function checkEquivalent(s1, s2) {
    return signature(s1) === signature(s2);
}

function signature(expr) {
    const totals = new Map();
    const groups = [1];
    let pending = 1;
    for (const ch of expr) {
        if (ch === "+") continue;
        if (ch === "-") {
            pending = -pending;
        } else if (ch === "(") {
            groups.push(groups[groups.length - 1] * pending);
            pending = 1;
        } else if (ch === ")") {
            groups.pop();
            pending = 1;
        } else {
            const sign = groups[groups.length - 1] * pending;
            totals.set(ch, (totals.get(ch) || 0) + sign);
            pending = 1;
        }
    }
    return [...totals.entries()]
        .filter(([, v]) => v !== 0)
        .sort((x, y) => (x[0] < y[0] ? -1 : x[0] > y[0] ? 1 : 0))
        .map(([k, v]) => k + ":" + v)
        .join(",");
}
