/**
 * @param {number} n
 * @param {number[][]} languages
 * @param {number[][]} friendships
 * @return {number}
 */
function minimumTeachings(n, languages, friendships) {
    const m = languages.length;
    // knows[i][l] is true when user i + 1 knows language l.
    const knows = Array.from({ length: m }, () => new Array(n + 1).fill(false));
    for (let i = 0; i < m; i++) {
        for (const l of languages[i]) knows[i][l] = true;
    }
    // A friendship with no shared language needs both friends taught, so each of them is counted once.
    const needy = new Array(m).fill(false);
    for (const [u, v] of friendships) {
        const a = u - 1, b = v - 1;
        let shared = false;
        for (let l = 1; l <= n && !shared; l++) {
            shared = knows[a][l] && knows[b][l];
        }
        if (!shared) {
            needy[a] = true;
            needy[b] = true;
        }
    }
    // Teaching one language costs the needy users who do not know it.
    let best = Infinity;
    for (let lang = 1; lang <= n; lang++) {
        let cost = 0;
        for (let i = 0; i < m; i++) {
            if (needy[i] && !knows[i][lang]) cost++;
        }
        best = Math.min(best, cost);
    }
    return best;
}
