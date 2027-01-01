function countPending(managers, statuses) {
    const names = [...new Set(managers)].sort();
    const answer = [];
    for (const name of names) {
        let pending = 0;
        for (let i = 0; i < managers.length; i++) {
            if (managers[i] === name && statuses[i] === "pending") pending++;
        }
        answer.push(`${name}:${pending}`);
    }
    return answer;
}
