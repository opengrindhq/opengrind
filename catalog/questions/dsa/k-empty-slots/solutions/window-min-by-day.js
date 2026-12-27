function kEmptySlots(bulbs, k) {
    const n = bulbs.length;
    const day = new Array(n + 1).fill(0);  // day[p]: the day lamp p lights; place 0 is unused
    for (let d = 1; d <= n; d++) day[bulbs[d - 1]] = d;
    let best = -1;
    const waiting = [];  // lamps between the ends, their days rising from front to back
    let head = 0;  // where the front of waiting is
    for (let lamp = 1; lamp < n; lamp++) {  // the last one between; the right end is next to it
        const left = lamp - k, right = lamp + 1;
        while (waiting.length > head && day[waiting[waiting.length - 1]] > day[lamp]) waiting.pop();
        waiting.push(lamp);
        while (head < waiting.length && waiting[head] <= left) head++;
        if (left >= 1) {
            const earliest = k > 0 ? day[waiting[head]] : n + 1;
            const later = Math.max(day[left], day[right]);
            if (earliest > later && (best === -1 || later < best)) best = later;
        }
    }
    return best;
}
