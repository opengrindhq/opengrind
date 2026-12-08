function findConflictingMeetings(meetings) {
    const n = meetings.length;
    const order = [...Array(n).keys()].sort((a, b) => meetings[a][0] - meetings[b][0]);
    const ans = new Array(n).fill(-1);
    let best = -1;
    for (let p = 0; p < n; p++) {
        const i = order[p];
        const s = meetings[i][0], e = meetings[i][1];
        if (best !== -1 && meetings[best][1] > s) ans[i] = best;
        if (best === -1 || e > meetings[best][1]) best = i;
        if (ans[i] === -1 && p + 1 < n && meetings[order[p + 1]][0] < e) ans[i] = order[p + 1];
    }
    return ans;
}
