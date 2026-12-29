function partitionUsers(events, n) {
    const links = new Set(); // the pairs linked right now
    const count = new Map();
    for (const [action, a, b] of events) {
        if (!count.has(a)) count.set(a, 0); // every user named gets a place, linked or not
        if (!count.has(b)) count.set(b, 0);
        const key = JSON.stringify(a < b ? [a, b] : [b, a]); // one name for the pair, whichever user comes first
        if (action === 'CONNECT') {
            links.add(key);
        } else {
            links.delete(key);
        }
    }
    for (const key of links) {
        const [first, second] = JSON.parse(key);
        count.set(first, count.get(first) + 1);
        count.set(second, count.get(second) + 1);
    }
    const fewer = [];
    const more = [];
    for (const [user, total] of count) {
        if (total < n) {
            fewer.push(user);
        } else {
            more.push(user);
        }
    }
    return [fewer, more];
}
