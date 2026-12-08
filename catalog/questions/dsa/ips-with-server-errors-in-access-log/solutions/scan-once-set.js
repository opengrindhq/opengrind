function ipsWithServerErrors(lines) {
    const found = new Set();
    for (const line of lines) {
        const ip = line.slice(0, line.indexOf(' '));
        const first = line.indexOf('"');
        const second = line.indexOf('"', first + 1);
        const status = line.slice(second + 1).trim().split(' ')[0];
        if (status[0] === '5') found.add(ip);
    }
    return [...found];
}
