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
    for (const L of stretches) replace += Math.floor(L / 3);
    if (n <= 20) return Math.max(missing, replace);
    let extra = n - 20;  // deletions the length forces
    // Cheapest first: 1 deletion for remainder 0, 2 for remainder 1, 3 otherwise.
    const costs = [1, 2, 3];
    for (let r = 0; r < 3; r++) {
        for (let idx = 0; idx < stretches.length; idx++) {
            const L = stretches[idx];
            if (L % 3 === r && extra >= costs[r]) {
                extra -= costs[r];
                stretches[idx] = L - costs[r];
                replace--;
            }
        }
    }
    // Once those are used up, every three more deletions save one more replacement.
    replace -= Math.min(Math.floor(extra / 3), replace);
    return (n - 20) + Math.max(missing, replace);
}
