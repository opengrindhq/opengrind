/**
 * @param {number[][]} boxes
 * @param {number} portsCount
 * @param {number} maxBoxes
 * @param {number} maxWeight
 * @return {number}
 */
function minTrips(boxes, portsCount, maxBoxes, maxWeight) {
    const n = boxes.length;
    const prefix = new Array(n + 1).fill(0);
    const switches = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        prefix[i + 1] = prefix[i] + boxes[i][1];
    }
    for (let x = 2; x <= n; x++) {
        switches[x] = switches[x - 1] + (boxes[x - 1][0] !== boxes[x - 2][0] ? 1 : 0);
    }
    const dp = new Array(n + 1).fill(0);
    const key = new Array(n + 1).fill(0);
    const window = [];
    let head = 0;
    let lo = 0;
    for (let i = 1; i <= n; i++) {
        const j = i - 1;
        key[j] = dp[j] - switches[j + 1];
        while (window.length > head && key[window[window.length - 1]] >= key[j]) {
            window.pop();
        }
        window.push(j);
        while (prefix[i] - prefix[lo] > maxWeight || i - lo > maxBoxes) {
            lo++;
        }
        while (window[head] < lo) {
            head++;
        }
        dp[i] = switches[i] + 2 + key[window[head]];
    }
    return dp[n];
}
