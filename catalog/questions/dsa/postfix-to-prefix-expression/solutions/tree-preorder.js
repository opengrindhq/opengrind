function postfixToPrefix(expr) {
    const n = expr.length;
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(-1);
    const pending = [];
    for (let i = 0; i < n; i++) {
        const ch = expr[i];
        if (ch >= 'a' && ch <= 'z') {
            pending.push(i);
        } else {
            right[i] = pending.pop();
            left[i] = pending.pop();
            pending.push(i);
        }
    }
    const out = [];
    const todo = [pending[pending.length - 1]];
    while (todo.length > 0) {
        const v = todo.pop();
        out.push(expr[v]);
        if (right[v] !== -1) todo.push(right[v]);
        if (left[v] !== -1) todo.push(left[v]);
    }
    return out.join('');
}
