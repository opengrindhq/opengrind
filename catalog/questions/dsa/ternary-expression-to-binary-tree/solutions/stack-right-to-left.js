function ternaryTree(expression) {
    const n = expression.length;
    const value = [], left = [], right = [];
    const pending = [];
    for (let i = n - 1; i >= 0; i--) {
        const c = expression[i];
        if (c === '?' || c === ':') continue;
        const id = value.length;
        value.push(c);
        left.push(-1);
        right.push(-1);
        if (i + 1 < n && expression[i + 1] === '?') {
            left[id] = pending.pop();
            right[id] = pending.pop();
        }
        pending.push(id);
    }
    const out = [];
    const order = [pending[pending.length - 1]];
    for (let head = 0; head < order.length; head++) {
        const id = order[head];
        if (id < 0) {
            out.push('#');
            continue;
        }
        out.push(value[id]);
        order.push(left[id], right[id]);
    }
    while (out.length && out[out.length - 1] === '#') out.pop();
    return out;
}
