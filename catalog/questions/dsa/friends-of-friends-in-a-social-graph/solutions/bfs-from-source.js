function friendsOfFriends(users, left, right, source) {
    const adj = Array.from({length: users}, () => []);
    for (let i = 0; i < left.length; i++) {
        adj[left[i]].push(right[i]);
        adj[right[i]].push(left[i]);
    }
    const dist = new Array(users).fill(-1);
    dist[source] = 0;
    const queue = [source];
    let head = 0;
    while (head < queue.length) {
        const u = queue[head++];
        for (const v of adj[u]) {
            if (dist[v] === -1) {
                dist[v] = dist[u] + 1;
                queue.push(v);
            }
        }
    }
    const result = [];
    for (let user = 0; user < users; user++) {
        if (dist[user] === 2) result.push(user);
    }
    return result;
}
