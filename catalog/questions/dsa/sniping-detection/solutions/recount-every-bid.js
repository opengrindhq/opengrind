function snipingDetection(user_ids, timestamps, k, w) {
    const out = [];
    for (let i = 0; i < user_ids.length; i++) {
        const uid = user_ids[i];
        const t = timestamps[i];
        const counts = new Map(); // user -> their bids that count now
        let oldest = i + 1;
        while (oldest > 0 && t - timestamps[oldest - 1] < w) {
            oldest--;
            const user = user_ids[oldest];
            counts.set(user, (counts.get(user) || 0) + 1);
        }
        let smallest = -1;
        for (const [user, count] of counts) {
            if (count >= k && (smallest === -1 || user < smallest)) smallest = user;
        }
        const qualifies = counts.get(uid) >= k ? 1 : 0;
        out.push([qualifies, smallest]);
    }
    return out;
}
