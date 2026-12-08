function countErrors(lines) {
    const counts = new Map();
    for (const line of lines) {
        const rest = line.slice(line.indexOf(' ') + 1);
        const sep = rest.indexOf(': ');
        if (rest.slice(0, sep) !== 'ERROR') continue;
        const message = rest.slice(sep + 2);
        counts.set(message, (counts.get(message) || 0) + 1);
    }
    return [...counts.keys()].sort().map(message => `${counts.get(message)} ${message}`);
}
