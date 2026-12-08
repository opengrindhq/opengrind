function transferChainEnds(transfers) {
    const senders = new Set(transfers.map(t => t[0]));
    const receivers = new Set(transfers.map(t => t[1]));
    let start = -1, end = -1;
    for (const s of senders) if (!receivers.has(s)) start = s;
    for (const r of receivers) if (!senders.has(r)) end = r;
    return [start, end];
}
