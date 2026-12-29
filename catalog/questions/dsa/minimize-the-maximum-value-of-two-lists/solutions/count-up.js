function minimizeSet(divisor1, divisor2, uniqueCnt1, uniqueCnt2) {
    let limit = 0;
    let only1 = 0, only2 = 0, either = 0;  // numbers up to limit that only list 1, only list 2, or either list can hold
    while (true) {
        limit++;
        if (limit % divisor1 !== 0 && limit % divisor2 !== 0) either++;
        else if (limit % divisor1 !== 0) only1++;
        else if (limit % divisor2 !== 0) only2++;
        const missing1 = Math.max(0, uniqueCnt1 - only1);
        const missing2 = Math.max(0, uniqueCnt2 - only2);
        const missing = missing1 + missing2;
        if (missing <= either) return limit;
    }
}
