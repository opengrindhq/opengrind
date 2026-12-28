/**
 * @param {number} numberOfUsers
 * @param {string[][]} events
 * @return {number[]}
 */
function countMentions(numberOfUsers, events) {
    const mentions = new Array(numberOfUsers).fill(0);
    // A user is online at any time from their return time on; 0 means they never went offline.
    const backOnlineAt = new Array(numberOfUsers).fill(0);
    // A status change at a time is applied before any message at that time.
    const ordered = [...events].sort((a, b) => {
        const timeA = Number(a[1]);
        const timeB = Number(b[1]);
        if (timeA !== timeB) return timeA - timeB;
        return (a[0] === "OFFLINE" ? 0 : 1) - (b[0] === "OFFLINE" ? 0 : 1);
    });
    for (const [kind, timestamp, payload] of ordered) {
        const now = Number(timestamp);
        if (kind === "OFFLINE") {
            const user = Number(payload);
            backOnlineAt[user] = now + 60;
        } else if (payload === "ALL") {
            for (let user = 0; user < numberOfUsers; user++) mentions[user]++;
        } else if (payload === "HERE") {
            for (let user = 0; user < numberOfUsers; user++) {
                if (backOnlineAt[user] <= now) mentions[user]++;
            }
        } else {
            for (const token of payload.split(" ")) {
                mentions[Number(token.slice(2))]++;
            }
        }
    }
    return mentions;
}
