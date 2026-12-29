/**
 * @param {string} s
 * @return {number}
 */
function minRotations(s) {
    const n = s.length;
    for (let turns = 1; turns <= n; turns++) {
        let same = 0;  // letters that agree, counted from the front
        while (same < n && s[(same + turns) % n] === s[same]) same++;
        if (same === n) return turns;
    }
    return n;
}
