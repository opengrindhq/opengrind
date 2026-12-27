function allowRequests(userIds, times, limit, window) {
    const answers = [];
    for (let i = 0; i < userIds.length; i++) {
        const user = userIds[i];
        const now = times[i];
        const start = now - window;  // times at start or before are too old
        let count = 0;
        let refused = false;
        for (let j = 0; j <= i; j++) {
            if (userIds[j] !== user) {
                continue;
            }
            if (times[j] > start) {
                count++;
            }
            if (j < i && !answers[j]) {
                refused = true;
            }
        }
        const allowed = count <= limit && !refused;
        answers.push(allowed);
    }
    return answers;
}
