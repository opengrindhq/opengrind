/**
 * @param {string[]} cpdomains
 * @return {string[]}
 */
function subdomainVisits(cpdomains) {
    const totals = new Map();
    for (const record of cpdomains) {
        const space = record.indexOf(" ");
        const count = Number(record.slice(0, space));
        const domain = record.slice(space + 1);
        const starts = [0];
        for (let i = 0; i < domain.length; i++) {
            if (domain[i] === ".") starts.push(i + 1);
        }
        for (const start of starts) {
            const name = domain.slice(start);
            const before = totals.get(name) || 0;
            totals.set(name, before + count);
        }
    }
    return [...totals].map(([name, total]) => `${total} ${name}`);
}
