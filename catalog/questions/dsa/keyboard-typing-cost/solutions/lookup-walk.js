function keyboardTypingCost(keyboard, message) {
    const pos = {};
    for (let i = 0; i < keyboard.length; i++) pos[keyboard[i]] = i;
    let cur = 0, total = 0;
    for (const c of message) {
        const nxt = pos[c];
        total += Math.abs(nxt - cur);
        cur = nxt;
    }
    return total;
}
