/**
 * @param {number[]} positions
 * @param {number} k
 * @return {number}
 */
function minRadius(positions, k) {
    const pts = [...positions].sort((a, b) => a - b);
    const n = pts.length;
    let r = 0;
    while (true) {
        let count = 0;
        let i = 0;
        while (i < n) {
            const first = pts[i]; // the leftmost enemy still standing
            const bomb = first + r; // as far right as a bomb can go and still hit it
            count++;
            const reach = bomb + r;
            while (i < n && pts[i] <= reach) i++;
        }
        if (count <= k) return r;
        r++;
    }
}
