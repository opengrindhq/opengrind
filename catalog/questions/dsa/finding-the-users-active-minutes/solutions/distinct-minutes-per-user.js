function findingUsersActiveMinutes(logs, k) {
    const minutes = new Map();
    for (const [user, minute] of logs) {
        if (!minutes.has(user)) minutes.set(user, new Set());
        minutes.get(user).add(minute);
    }
    const answer = new Array(k).fill(0);
    for (const seen of minutes.values()) {
        // The first item of the answer counts users with exactly 1 active minute.
        answer[seen.size - 1] += 1;
    }
    return answer;
}
