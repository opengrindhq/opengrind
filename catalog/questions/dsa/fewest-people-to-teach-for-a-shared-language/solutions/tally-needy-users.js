/**
 * @param {number} n
 * @param {number[][]} languages
 * @param {number[][]} friendships
 * @return {number}
 */
function minimumTeachings(n, languages, friendships) {
    const m = languages.length;
    // known[i][lang] is true when user i + 1 knows that language.
    const known = Array.from({ length: m }, () => new Array(n + 1).fill(false));
    for (let i = 0; i < m; i++) {
        for (const lang of languages[i]) known[i][lang] = true;
    }
    // When two friends share no language, both must end up knowing the one we teach.
    const needy = new Array(m).fill(false);
    for (const [u, v] of friendships) {
        let shared = false;
        for (let lang = 1; lang <= n && !shared; lang++) {
            shared = known[u - 1][lang] && known[v - 1][lang];
        }
        if (!shared) {
            needy[u - 1] = true;
            needy[v - 1] = true;
        }
    }
    // Teaching a language costs one lesson for each needy user who does not know it.
    let best = m;
    for (let lang = 1; lang <= n; lang++) {
        let cost = 0;
        for (let person = 1; person <= m; person++) {
            if (needy[person - 1] && !known[person - 1][lang]) cost++;
        }
        best = Math.min(best, cost);
    }
    return best;
}
