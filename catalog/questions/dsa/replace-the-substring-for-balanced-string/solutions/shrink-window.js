function balancedString(s) {
    const n = s.length, target = n / 4;
    const letters = "QWER";
    const surplus = {}, inside = {};
    let any = false;
    for (const c of letters) {
        const have = s.split(c).length - 1;
        surplus[c] = Math.max(0, have - target);
        inside[c] = 0;
        if (surplus[c] > 0) any = true;
    }
    if (!any) return 0;
    let best = n, left = 0;
    for (let right = 0; right < n; right++) {
        if (s[right] in inside) inside[s[right]]++;
        while (letters.split("").every((c) => inside[c] >= surplus[c])) {
            best = Math.min(best, right - left + 1);
            if (s[left] in inside) inside[s[left]]--;
            left++;
        }
    }
    return best;
}
