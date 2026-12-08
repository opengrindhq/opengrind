function threeStacks(stack, value) {
    const n = stack.length;
    const arr = new Array(n).fill(0);
    const nxt = new Array(n);
    for (let i = 0; i < n; i++) nxt[i] = i + 1;
    if (n > 0) nxt[n - 1] = -1;
    const top = [-1, -1, -1];
    const out = [];
    let freeHead = 0;
    for (let q = 0; q < n; q++) {
        const s = stack[q];
        if (value[q] === -1) {
            if (top[s] === -1) {
                out.push(-1);
            } else {
                const i = top[s];
                out.push(arr[i]);
                top[s] = nxt[i];
                nxt[i] = freeHead;
                freeHead = i;
            }
        } else {
            const i = freeHead;
            freeHead = nxt[i];
            arr[i] = value[q];
            nxt[i] = top[s];
            top[s] = i;
        }
    }
    return out;
}
