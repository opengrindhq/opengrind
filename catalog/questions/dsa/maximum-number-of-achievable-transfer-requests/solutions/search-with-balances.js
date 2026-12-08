/**
 * @param {number} n
 * @param {number[][]} requests
 * @return {number}
 */
function maximumRequests(n, requests) {
    const balance = new Array(n).fill(0);
    let unbalanced = 0;
    let best = 0;
    const move = (building, step) => {
        const before = balance[building], after = before + step;
        if (before === 0 && after !== 0) {
            unbalanced++;
        } else if (before !== 0 && after === 0) {
            unbalanced--;
        }
        balance[building] = after;
    };
    const search = (index, granted) => {
        if (index === requests.length) {
            if (unbalanced === 0) best = Math.max(best, granted);
            return;
        }
        const [origin, target] = requests[index];
        move(origin, -1);
        move(target, 1);
        search(index + 1, granted + 1);
        move(target, -1);
        move(origin, 1);
        search(index + 1, granted);
    };
    search(0, 0);
    return best;
}
