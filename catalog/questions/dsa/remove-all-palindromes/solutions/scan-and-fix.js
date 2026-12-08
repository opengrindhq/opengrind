function minReplacements(s) {
    const out = [];
    let changes = 0;
    for (let i = 0; i < s.length; i++) {
        let ch = s[i];
        const m = out.length;
        const prev1 = m >= 1 ? out[m - 1] : null;
        const prev2 = m >= 2 ? out[m - 2] : null;
        if (ch === prev1 || ch === prev2) {
            changes++;
            const next1 = s[i + 1];
            const next2 = s[i + 2];
            let pick = 'a';
            while (pick === prev1 || pick === prev2 || pick === next1 || pick === next2) {
                pick = String.fromCharCode(pick.charCodeAt(0) + 1);
            }
            ch = pick;
        }
        out.push(ch);
    }
    return changes;
}
