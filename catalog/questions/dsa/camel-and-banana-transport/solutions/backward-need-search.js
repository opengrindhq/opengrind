function maxBananas(bananas, capacity, distance) {
    const reachable = (count) => {
        let need = count;
        for (let step = 0; step < distance; step++) {
            if (need === 0) return true;
            const trips = Math.max(1, Math.ceil((need - 1) / (capacity - 2)));
            need += 2 * trips - 1;
            if (need > bananas) return false;
        }
        return need <= bananas;
    };
    let low = 0, high = bananas;
    while (low < high) {
        const mid = Math.floor((low + high + 1) / 2);
        if (reachable(mid)) {
            low = mid;
        } else {
            high = mid - 1;
        }
    }
    return low;
}
