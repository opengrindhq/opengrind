function findingUsersActiveMinutes(logs, k) {
    const minutes = new Map();
    for (const [user, minute] of logs) {
        if (!minutes.has(user)) minutes.set(user, new Set());
        const seen = minutes.get(user);
        seen.add(minute);
    }
    const answer = new Array(k).fill(0);
    for (const active of minutes.values()) {
        const count = active.size;
        // The first item, at index 0, counts users with exactly 1 active minute.
        const place = count - 1;
        answer[place] += 1;
    }
    return answer;
}
