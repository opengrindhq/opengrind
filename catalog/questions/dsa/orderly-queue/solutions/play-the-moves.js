function orderlyQueue(s, k) {
    const n = s.length;
    if (k === 1) {
        // Only the first letter may move, so n - 1 moves show every string there is.
        let best = s;
        for (let turn = 1; turn < n; turn++) {
            s = s.slice(1) + s[0];
            if (s < best) best = s;
        }
        return best;
    }
    for (let roundNo = 1; roundNo < n; roundNo++) {
        for (let move = 1; move <= n; move++) {
            // Send the smaller of the front two, so the larger stays in front. The last move sends that one too.
            const spot = move < n && s[1] < s[0] ? 1 : 0;
            const sent = s[spot];
            s = s.slice(0, spot) + s.slice(spot + 1) + sent;
        }
    }
    return s;
}
