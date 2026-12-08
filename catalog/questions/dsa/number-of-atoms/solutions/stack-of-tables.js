/**
 * @param {string} formula
 * @return {string}
 */
function countOfAtoms(formula) {
    const isDigit = (c) => c >= "0" && c <= "9";
    const isLower = (c) => c >= "a" && c <= "z";
    const frames = [new Map()];
    const n = formula.length;
    let i = 0;
    while (i < n) {
        const ch = formula[i];
        if (ch === "(") {
            frames.push(new Map());
            i++;
        } else if (ch === ")") {
            i++;
            const start = i;
            while (i < n && isDigit(formula[i])) i++;
            const times = start === i ? 1 : Number(formula.slice(start, i));
            const group = frames.pop();
            const below = frames[frames.length - 1];
            for (const [name, count] of group) {
                below.set(name, (below.get(name) || 0) + count * times);
            }
        } else {
            const start = i++;
            while (i < n && isLower(formula[i])) i++;
            const name = formula.slice(start, i);
            const countStart = i;
            while (i < n && isDigit(formula[i])) i++;
            const count = countStart === i ? 1 : Number(formula.slice(countStart, i));
            const top = frames[frames.length - 1];
            top.set(name, (top.get(name) || 0) + count);
        }
    }
    const totals = frames[0];
    let out = "";
    for (const name of [...totals.keys()].sort()) {
        out += name;
        if (totals.get(name) > 1) out += totals.get(name);
    }
    return out;
}
