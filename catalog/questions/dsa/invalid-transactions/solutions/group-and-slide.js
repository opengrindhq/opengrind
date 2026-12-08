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
    const groups = new Map();
    for (const row of rows) {
        if (row.amount > 1000) {
            flagged.add(row.idx);
        }
        if (!groups.has(row.name)) {
            groups.set(row.name, []);
        }
        groups.get(row.name).push(row);
    }

    for (const group of groups.values()) {
        group.sort((a, b) => a.time - b.time);
        const cityCount = new Map();
        let lo = 0, hi = 0;
        for (const row of group) {
            while (hi < group.length && group[hi].time <= row.time + 60) {
                cityCount.set(group[hi].city, (cityCount.get(group[hi].city) || 0) + 1);
                hi++;
            }
            while (group[lo].time < row.time - 60) {
                cityCount.set(group[lo].city, cityCount.get(group[lo].city) - 1);
                lo++;
            }
            if (hi - lo - (cityCount.get(row.city) || 0) > 0) {
                flagged.add(row.idx);
            }
        }
    }

    return [...flagged].sort((a, b) => a - b).map((i) => transactions[i]);
}
