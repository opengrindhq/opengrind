function minRepairCost(s, t) {
    const sl = new Array(26).fill(0);
    const tl = new Array(26).fill(0);
    for (const ch of s) sl[ch.charCodeAt(0) - 97]++;
    for (const ch of t) tl[ch.charCodeAt(0) - 97]++;
    for (let i = 0; i < 26; i++) {
        const same = Math.min(sl[i], tl[i]);
        sl[i] -= same;
        tl[i] -= same;
    }
    let sVow = 0, sCon = 0, tVow = 0, tCon = 0;
    for (let i = 0; i < 26; i++) {
        const c = String.fromCharCode(97 + i);
        if ('aeiou'.includes(c)) {
            sVow += sl[i];
            tVow += tl[i];
        } else {
            sCon += sl[i];
            tCon += tl[i];
        }
    }
    const m = sVow + sCon;
    const cross = Math.min(sVow, tCon) + Math.min(sCon, tVow);
    return 2 * m - cross;
}
