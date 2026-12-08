function repeatLimitedString(s, repeatLimit) {
    const count = new Array(26).fill(0);
    for (const ch of s) count[ch.charCodeAt(0) - 97]++;
    const out = [];
    let big = 25;
    while (big >= 0) {
        if (count[big] === 0) {
            big--;
            continue;
        }
        // Write the largest letter that is left, up to the limit.
        const take = Math.min(count[big], repeatLimit);
        out.push(String.fromCharCode(97 + big).repeat(take));
        count[big] -= take;
        if (count[big] === 0) {
            big--;
            continue;
        }
        // Copies are left, so one smaller letter must break the run.
        let small = big - 1;
        while (small >= 0 && count[small] === 0) small--;
        if (small < 0) break;
        out.push(String.fromCharCode(97 + small));
        count[small]--;
    }
    return out.join('');
}
