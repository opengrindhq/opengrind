function findConflictingMeetings(meetings) {
    const n = meetings.length;
    const ans = [];
    for (let i = 0; i < n; i++) {
        const [s, e] = meetings[i];
        let found = -1;
        for (let j = 0; j < n; j++) {
            if (j !== i && meetings[j][0] < e && s < meetings[j][1]) {
                found = j;
                break;
            }
        }
        ans.push(found);
    }
    return ans;
}
