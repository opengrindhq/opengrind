/**
 * @param {string} time
 * @return {number}
 */
function countTime(time) {
    let fills = [""];
    for (const ch of time) {
        const choices = ch === "?" ? "0123456789" : ch;
        const longer = [];
        for (const fill of fills) {
            for (const choice of choices) {
                longer.push(fill + choice);
            }
        }
        fills = longer;
    }

    let total = 0;
    for (const fill of fills) {
        const hour = Number(fill.slice(0, 2));
        const minute = Number(fill.slice(3));
        if (hour <= 23 && minute <= 59) {
            total++;
        }
    }
    return total;
}
