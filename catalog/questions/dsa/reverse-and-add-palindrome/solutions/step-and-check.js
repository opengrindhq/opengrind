/**
 * @param {number} n
 * @return {number}
 */
function reverseAndAdd(n) {
    const limit = 4294967295;
    let cur = n;
    for (let step = 0; ; step++) {
        const s = String(cur);
        const r = s.split('').reverse().join('');
        if (s === r) return cur;
        if (step === 1000) return -1;
        cur += Number(r);
        if (cur > limit) return -1;
    }
}
