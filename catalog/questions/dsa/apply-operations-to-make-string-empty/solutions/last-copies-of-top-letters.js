/**
 * @param {string} s
 * @return {string}
 */
function lastNonEmptyString(s) {
    const count = new Array(26).fill(0);
    const last = new Array(26).fill(0);
    for (let i = 0; i < s.length; i++) {
        const c = s.charCodeAt(i) - 97;
        count[c]++;
        last[c] = i;
    }

    const top = Math.max(...count);
    let answer = "";
    for (let i = 0; i < s.length; i++) {
        const c = s.charCodeAt(i) - 97;
        if (count[c] === top && last[c] === i) answer += s[i];
    }
    return answer;
}
