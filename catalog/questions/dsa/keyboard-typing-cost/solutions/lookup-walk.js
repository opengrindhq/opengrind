function keyboardTypingCost(keyboard, message) {
    const pos = {};
    for (let i = 0; i < keyboard.length; i++) pos[keyboard[i]] = i;
    let cur = 0, total = 0;
    for (const c of message) {
        const nxt = pos[c];
        const cost = Math.abs(nxt - cur);
        total += cost;
        cur = nxt;
    }
    return total;
}
