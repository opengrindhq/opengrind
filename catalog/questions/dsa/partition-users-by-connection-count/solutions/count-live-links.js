function partitionUsers(events, n) {
    const links = new Set();
    const count = new Map();
    for (const [action, a, b] of events) {
        if (!count.has(a)) count.set(a, 0);
        if (!count.has(b)) count.set(b, 0);
        const key = JSON.stringify(a < b ? [a, b] : [b, a]);
        if (action === 'CONNECT') {
            links.add(key);
        } else {
            links.delete(key);
        }
    }
    for (const key of links) {
        for (const u of JSON.parse(key)) {
            count.set(u, count.get(u) + 1);
        }
    }
    const fewer = [];
    const more = [];
    for (const [u, c] of count) {
        if (c < n) fewer.push(u); else more.push(u);
    }
    return [fewer, more];
}
