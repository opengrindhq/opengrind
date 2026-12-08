function killProcess(pid, ppid, kill) {
    const children = new Map();
    for (let i = 0; i < pid.length; i++) {
        if (!children.has(ppid[i])) children.set(ppid[i], []);
        children.get(ppid[i]).push(pid[i]);
    }
    const killed = [];
    const pile = [kill];
    while (pile.length > 0) {
        const node = pile.pop();
        killed.push(node);
        for (const c of children.get(node) || []) pile.push(c);
    }
    return killed.sort((a, b) => a - b);
}
