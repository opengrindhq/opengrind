function threeStacks(stack, value) {
    const n = stack.length;
    const arr = new Array(n).fill(0);
    // nxt[slot] is the slot below it in its stack or, when the slot is free, the next free slot.
    const nxt = new Array(n);
    for (let slot = 0; slot < n; slot++) nxt[slot] = slot + 1;
    if (n > 0) nxt[n - 1] = -1;
    const top = [-1, -1, -1];
    let free = 0;
    const out = [];
    for (let i = 0; i < n; i++) {
        const s = stack[i];
        const v = value[i];
        if (v === -1) {
            if (top[s] === -1) {
                out.push(-1);
            } else {
                const slot = top[s];
                out.push(arr[slot]);
                top[s] = nxt[slot];
                nxt[slot] = free;
                free = slot;
            }
        } else {
            const slot = free;
            free = nxt[slot];
            arr[slot] = v;
            nxt[slot] = top[s];
            top[s] = slot;
        }
    }
    return out;
}
