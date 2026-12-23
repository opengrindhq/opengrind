/**
 * @param {string[]} transactions
 * @return {string[]}
 */
function invalidTransactions(transactions) {
    const rows = transactions.map((text, idx) => {
        const [name, time, amount, city] = text.split(",");
        return { name, time: Number(time), amount: Number(amount), city, idx };
    });
    const flagged = new Set();
    const byName = new Map();
    for (const row of rows) {
        if (row.amount > 1000) {
            flagged.add(row.idx);
        }
        if (!byName.has(row.name)) {
            byName.set(row.name, []);
        }
        byName.get(row.name).push(row);
    }

    for (const group of byName.values()) {
        group.sort((a, b) => a.time - b.time);
        const cityCount = new Map();
        let lo = 0, hi = 0;
        for (const record of group) {
            const earliest = record.time - 60, latest = record.time + 60;
            while (hi < group.length && group[hi].time <= latest) {
                cityCount.set(group[hi].city, (cityCount.get(group[hi].city) || 0) + 1);
                hi++;
            }
            while (group[lo].time < earliest) {
                cityCount.set(group[lo].city, cityCount.get(group[lo].city) - 1);
                lo++;
            }
            const inWindow = hi - lo;
            const sameCity = cityCount.get(record.city);
            const others = inWindow - sameCity;
            if (others > 0) {
                flagged.add(record.idx);
            }
        }
    }

    return [...flagged].sort((a, b) => a - b).map((i) => transactions[i]);
}
