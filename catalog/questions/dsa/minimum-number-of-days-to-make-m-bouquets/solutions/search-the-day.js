function minDays(bloomDay, m, k) {
    if (m * k > bloomDay.length) {
        return -1;
    }

    function canMake(day) {
        let bouquets = 0;
        let run = 0;
        for (const bloom of bloomDay) {
            run = bloom <= day ? run + 1 : 0;
            if (run === k) {
                bouquets++;
                run = 0;
                if (bouquets === m) {
                    return true;
                }
            }
        }
        return false;
    }

    let low = bloomDay[0];
    let high = bloomDay[0];
    for (const day of bloomDay) {
        low = Math.min(low, day);
        high = Math.max(high, day);
    }
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        if (canMake(mid)) {
            high = mid;
        } else {
            low = mid + 1;
        }
    }
    return low;
}
