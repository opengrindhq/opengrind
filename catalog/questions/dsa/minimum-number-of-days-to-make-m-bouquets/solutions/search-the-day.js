function minDays(bloomDay, m, k) {
    if (m * k > bloomDay.length) {
        return -1;
    }

    function countBouquets(day) {
        let bouquets = 0;
        let run = 0;
        for (const bloom of bloomDay) {
            run = bloom <= day ? run + 1 : 0;
            if (run === k) {
                bouquets++;
                run = 0;
                if (bouquets === m) {
                    break;  // enough: no need to read the rest of the row
                }
            }
        }
        return bouquets;
    }

    let low = bloomDay[0];
    let high = bloomDay[0];
    for (const day of bloomDay) {
        low = Math.min(low, day);
        high = Math.max(high, day);
    }
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        const bouquets = countBouquets(mid);
        if (bouquets === m) {
            high = mid;  // every later day has enough too; mid may still be the earliest
        } else {
            low = mid + 1;  // mid is too early, so every earlier day is too
        }
    }
    return low;
}
