/**
 * @param {string} s
 * @param {string} c
 * @return {number[]}
 */
function shortestToChar(s, c) {
    const places = [];
    for (let i = 0; i < s.length; i++) {
        if (s[i] === c) places.push(i);
    }
    const answer = [];
    for (let i = 0; i < s.length; i++) {
        const gaps = places.map((place) => Math.abs(i - place));
        const nearest = gaps.reduce((a, b) => Math.min(a, b));
        answer.push(nearest);
    }
    return answer;
}
