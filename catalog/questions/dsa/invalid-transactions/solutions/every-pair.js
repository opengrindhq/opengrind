/**
 * @param {string[]} transactions
 * @return {string[]}
 */
function invalidTransactions(transactions) {
    const rows = transactions.map((text) => {
        const [name, time, amount, city] = text.split(",");
        return { name, time: Number(time), amount: Number(amount), city };
    });
    const out = [];
    for (let i = 0; i < rows.length; i++) {
        let bad = rows[i].amount > 1000;
        for (let j = 0; j < rows.length; j++) {
            if (j === i) {
                continue;
            }
            const gap = Math.abs(rows[j].time - rows[i].time);
            const clash = rows[j].name === rows[i].name && rows[j].city !== rows[i].city && gap <= 60;
            if (clash) {
                bad = true;
                break;
            }
        }
        if (bad) {
            out.push(transactions[i]);
        }
    }
    return out;
}
