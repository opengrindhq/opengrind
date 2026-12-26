/**
 * @param {string[]} cpdomains
 * @return {string[]}
 */
function subdomainVisits(cpdomains) {
    const names = []; // in the order they first appear
    const totals = []; // totals[place] belongs to names[place]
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
            let place = 0;
            while (place < names.length && names[place] !== name) place++;
            if (place === names.length) {
                names.push(name);
                totals.push(0);
            }
            const before = totals[place];
            totals[place] = before + count;
        }
    }
    return names.map((name, place) => `${totals[place]} ${name}`);
}
