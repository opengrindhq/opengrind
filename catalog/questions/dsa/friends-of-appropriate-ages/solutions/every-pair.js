function numFriendRequests(ages) {
    const n = ages.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        const x = ages[i];
        const limit = Math.floor(x / 2) + 7;  // y is a whole number, so rounding the limit down changes nothing
        let sent = 0;
        for (let j = 0; j < n; j++) {
            const y = ages[j];
            if (i === j || y <= limit || y > x || (y > 100 && x < 100)) continue;
            sent++;
        }
        total += sent;
    }
    return total;
}
