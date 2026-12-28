function balancedString(s) {
    const n = s.length, target = n / 4;
    // How many extra copies of each over-used letter the overwritten stretch has to hold.
    const surplus = {}, inside = {};
    let any = false;
    for (const letter of "QWER") {
        const have = s.split(letter).length - 1;
        const extra = have - target;
        if (extra > 0) {
            surplus[letter] = extra;
            inside[letter] = 0;
            any = true;
        }
    }
    if (!any) return 0;
    let best = n, left = 0;
    for (let right = 0; right < n; right++) {
        const ch = s[right];
        if (ch in inside) inside[ch]++;
        while (true) {
            const length = right - left + 1;
            // Extra copies the window still lacks, over all the over-used letters.
            let missing = 0;
            for (const c in surplus) missing += Math.max(0, surplus[c] - inside[c]);
            if (missing > 0) break;
            best = Math.min(best, length);
            const dropped = s[left];
            if (dropped in inside) inside[dropped]--;
            left++;
        }
    }
    return best;
}
