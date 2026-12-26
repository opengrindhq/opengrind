function repeatLimitedString(s, repeatLimit) {
    const count = new Array(26).fill(0);
    for (const ch of s) count[ch.charCodeAt(0) - 97]++;
    const out = [];
    let big = 25;
    let last = -1;  // the letter just written, none so far
    while (big >= 0) {
        if (count[big] === 0) {
            big--;
            continue;
        }
        // Write the largest letter that is left, up to the limit.
        const take = Math.min(count[big], repeatLimit);
        out.push(String.fromCharCode(97 + big).repeat(take));
        count[big] -= take;
        last = big;
        if (count[big] === 0) {
            big--;
            continue;
        }
        // Copies are left, so the largest other letter goes in between as a break letter.
        let small = big - 1;
        while (small >= 0 && count[small] === 0) small--;
        if (small < 0) break;
        out.push(String.fromCharCode(97 + small));
        count[small]--;
        last = small;
    }
    return out.join('');
}
