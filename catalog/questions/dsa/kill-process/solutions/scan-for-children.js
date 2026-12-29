function killProcess(pid, ppid, kill) {
    const killed = [];
    const pile = [kill];
    while (pile.length > 0) {
        const node = pile.pop();
        killed.push(node);
        // Read the whole list again to find the processes this one started.
        const started = [];
        for (let i = 0; i < pid.length; i++) {
            if (ppid[i] === node) started.push(pid[i]);
        }
        for (const child of started) pile.push(child);
    }
    return killed.sort((a, b) => a - b);
}
