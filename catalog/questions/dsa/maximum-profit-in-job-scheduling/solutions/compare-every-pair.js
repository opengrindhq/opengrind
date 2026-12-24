function jobScheduling(startTime, endTime, profit) {
    const n = startTime.length;
    const order = Array.from({ length: n }, (_, i) => i).sort((a, b) => endTime[a] - endTime[b]);

    const chain = [];  // chain[i]: most profit when job i is the last one taken
    let most = 0;
    for (let i = 0; i < n; i++) {
        const start = startTime[order[i]];
        const gain = profit[order[i]];
        let before = 0;  // the best total among the jobs that end by this start
        for (let j = 0; j < i; j++) {
            if (endTime[order[j]] <= start) before = Math.max(before, chain[j]);
        }
        chain.push(before + gain);
        most = Math.max(most, chain[i]);
    }
    return most;
}
