/**
 * @param {number} n
 * @return {number}
 */
function reverseAndAdd(n) {
    const limit = 4294967295;
    const most = 1000;  // additions allowed
    let cur = n;
    let step = 0;  // additions made so far
    while (true) {
        const s = String(cur);
        const back = s.split('').reverse().join('');
        if (s === back) return cur;
        if (step === most) return -1;
        const reverse = Number(back);  // leading zeros disappear here
        cur += reverse;
        step++;
        if (cur > limit) return -1;
    }
}
