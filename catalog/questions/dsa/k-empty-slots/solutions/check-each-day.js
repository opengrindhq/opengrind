function kEmptySlots(bulbs, k) {
    const n = bulbs.length;
    const lit = new Array(n + 1).fill(false);  // lit[p]: is lamp p on? place 0 is unused
    for (let day = 1; day <= n; day++) {
        const lamp = bulbs[day - 1];
        lit[lamp] = true;
        for (const partner of [lamp - k - 1, lamp + k + 1]) {
            if (partner < 1 || partner > n || !lit[partner]) continue;
            const left = Math.min(lamp, partner), right = Math.max(lamp, partner);
            let stop = left + 1;  // the first lit lamp after the left end
            while (!lit[stop]) stop++;
            if (stop === right) return day;  // every lamp between them is dark
        }
    }
    return -1;
}
