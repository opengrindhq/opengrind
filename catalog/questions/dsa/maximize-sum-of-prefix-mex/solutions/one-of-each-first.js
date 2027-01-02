function maxPrefixMexSum(arr) {
    const firsts = [];
    const spares = [];
    for (const value of [...arr].sort((a, b) => a - b)) {
        if (firsts.length > 0 && firsts[firsts.length - 1] === value) spares.push(value);
        else firsts.push(value);
    }
    const order = firsts.concat(spares);

    let total = 0;
    let mex = 0;
    for (let placed = 1; placed <= order.length; placed++) {
        const value = order[placed - 1];
        // Only the value the MEX is waiting for can raise it.
        if (value === mex) mex++;
        total += mex;
    }
    return total;
}
