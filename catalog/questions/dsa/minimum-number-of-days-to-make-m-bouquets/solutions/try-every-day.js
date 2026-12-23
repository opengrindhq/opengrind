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
            }
        }
        return bouquets;
    }

    let day = bloomDay[0];
    for (const bloom of bloomDay) {
        day = Math.min(day, bloom);
    }
    while (true) {
        const bouquets = countBouquets(day);
        if (bouquets >= m) {
            return day;
        }
        day++;  // by the last bloom day the whole row is in bloom, which is always enough
    }
}
