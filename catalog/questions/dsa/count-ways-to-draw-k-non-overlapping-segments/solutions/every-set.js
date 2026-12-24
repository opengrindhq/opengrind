/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function countSegmentSets(n, k) {
    const MOD = 1000000007;
    const segments = []; // the segments drawn so far, left to right
    let count = 0;

    // free is the first point the next segment may start at.
    function draw(free) {
        if (segments.length === k) {
            const number = count + 1; // which set this is
            count = number % MOD;
            return;
        }
        for (let start = free; start < n - 1; start++) {
            for (let end = start + 1; end < n; end++) {
                segments.push([start, end]);
                draw(end); // the next one may touch this one at its end
                segments.pop();
            }
        }
    }

    draw(0);
    return count;
}
