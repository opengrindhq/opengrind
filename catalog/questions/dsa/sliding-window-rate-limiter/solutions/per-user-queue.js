function allowRequests(userIds, times, limit, window) {
    const history = new Map();
    const refused = new Set();
    const answers = [];
    for (let i = 0; i < userIds.length; i++) {
        const user = userIds[i];
        const now = times[i];
        const start = now - window;  // times at start or before are too old
        if (refused.has(user)) {
            answers.push(false);
            continue;
        }
        if (!history.has(user)) {
            history.set(user, { items: [], head: 0 });
        }
        const recent = history.get(user);
        while (recent.head < recent.items.length && recent.items[recent.head] <= start) {
            recent.head++;
        }
        recent.items.push(now);
        const count = recent.items.length - recent.head;
        const allowed = count <= limit;
        if (!allowed) {
            refused.add(user);
        }
        answers.push(allowed);
    }
    return answers;
}
