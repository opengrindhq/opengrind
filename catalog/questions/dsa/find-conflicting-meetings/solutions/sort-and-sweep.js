function findConflictingMeetings(meetings) {
    const n = meetings.length;
    const order = [...Array(n).keys()].sort((a, b) => meetings[a][0] - meetings[b][0]);
    const ans = new Array(n).fill(-1);
    let best = -1, latest = -1;
    for (let p = 0; p < n; p++) {
        const i = order[p];
        const s = meetings[i][0], e = meetings[i][1];
        const following = p + 1 < n ? order[p + 1] : -1;
        if (best !== -1 && latest > s) ans[i] = best;
        if (best === -1 || e > latest) {
            best = i;
            latest = e;
        }
        if (ans[i] === -1 && following !== -1 && meetings[following][0] < e) ans[i] = following;
    }
    return ans;
}
