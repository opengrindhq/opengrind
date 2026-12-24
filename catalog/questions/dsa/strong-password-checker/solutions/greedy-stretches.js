function strongPasswordChecker(password) {
    const n = password.length;
    const kinds = [/[a-z]/.test(password), /[A-Z]/.test(password), /[0-9]/.test(password)];
    const missing = 3 - kinds.filter(Boolean).length;
    const stretches = [];  // lengths of runs of three or more equal characters
    for (let i = 0; i < n;) {
        let j = i;
        while (j < n && password[j] === password[i]) j++;
        if (j - i >= 3) stretches.push(j - i);
        i = j;
    }
    if (n < 6) return Math.max(6 - n, missing);
    let replace = 0;  // replacements the stretches need
    for (const L of stretches) {
        const breaks = Math.floor(L / 3);  // every third character of the stretch
        replace += breaks;
    }
    if (n <= 20) return Math.max(missing, replace);
    const forced = n - 20;  // deletions the length forces
    let extra = forced;  // the ones not spent yet
    // Every replacement saved is worth the same, so pay for the cheapest ones first.
    for (let cost = 1; cost <= 3; cost++) {
        for (let idx = 0; idx < stretches.length; idx++) {
            const L = stretches[idx];
            const need = L % 3 + 1;  // deletions that take its last replacement away
            if (need === cost && extra >= cost) {
                extra -= cost;
                stretches[idx] = L - cost;
                replace--;
            }
        }
    }
    // Once those are used up, every three more deletions save one more replacement.
    replace -= Math.min(Math.floor(extra / 3), replace);
    return forced + Math.max(missing, replace);
}
