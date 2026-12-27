function assignTasks(servers, tasks) {
    const freeAt = new Array(servers.length).fill(0); // the second each server is free again
    const answers = [];
    for (let j = 0; j < tasks.length; j++) {
        let first = freeAt[0];
        for (const second of freeAt) first = Math.min(first, second);
        const start = Math.max(j, first); // the arrival, or the first finish if every server is busy
        let server = -1;
        for (let i = 0; i < servers.length; i++) {
            // Free by then, and strictly lighter, so a tie keeps the lower index.
            if (freeAt[i] <= start && (server === -1 || servers[i] < servers[server])) server = i;
        }
        const finish = start + tasks[j];
        freeAt[server] = finish;
        answers.push(server);
    }
    return answers;
}
