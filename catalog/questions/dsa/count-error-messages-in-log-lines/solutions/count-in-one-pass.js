function countErrors(lines) {
    const counts = new Map();
    for (const line of lines) {
        const rest = line.slice(line.indexOf(' ') + 1);
        const sep = rest.indexOf(': ');
        const level = rest.slice(0, sep);
        const message = rest.slice(sep + 2);
        if (level === 'ERROR') {
            counts.set(message, (counts.get(message) || 0) + 1);
        }
    }
    const result = [];
    for (const key of [...counts.keys()].sort()) {
        result.push(`${counts.get(key)} ${key}`);
    }
    return result;
}
