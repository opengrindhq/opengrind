function killProcess(pid, ppid, kill) {
    const children = new Map();
    for (let i = 0; i < pid.length; i++) {
        const child = pid[i];
        const parent = ppid[i];
        if (!children.has(parent)) children.set(parent, []);
        const siblings = children.get(parent);
        siblings.push(child);
    }
    const killed = [];
    const pile = [kill];
    while (pile.length > 0) {
        const node = pile.pop();
        killed.push(node);
        const started = children.get(node) || [];
        for (const child of started) pile.push(child);
    }
    return killed.sort((a, b) => a - b);
}
