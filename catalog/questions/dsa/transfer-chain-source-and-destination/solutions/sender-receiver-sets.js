function transferChainEnds(transfers) {
    const senders = new Set();
    const receivers = new Set();
    for (const t of transfers) {
        senders.add(t[0]);
        receivers.add(t[1]);
    }
    let start = -1, end = -1;
    for (const s of senders)
        if (!receivers.has(s)) start = s;
    for (const r of receivers)
        if (!senders.has(r)) end = r;
    return [start, end];
}
