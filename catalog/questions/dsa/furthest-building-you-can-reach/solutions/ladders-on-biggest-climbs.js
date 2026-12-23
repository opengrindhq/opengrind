/**
 * @param {number[]} heights
 * @param {number} bricks
 * @param {number} ladders
 * @return {number}
 */
function furthestBuilding(heights, bricks, ladders) {
    // Min-heap of the climbs currently covered by ladders, kept in a plain array.
    const covered = [];
    const push = (value) => {
        covered.push(value);
        let i = covered.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (covered[parent] <= covered[i]) break;
            [covered[parent], covered[i]] = [covered[i], covered[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = covered[0];
        const last = covered.pop();
        if (covered.length > 0) {
            covered[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1;
                const right = left + 1;
                let smallest = i;
                if (left < covered.length && covered[left] < covered[smallest]) smallest = left;
                if (right < covered.length && covered[right] < covered[smallest]) smallest = right;
                if (smallest === i) break;
                [covered[smallest], covered[i]] = [covered[i], covered[smallest]];
                i = smallest;
            }
        }
        return top;
    };
    for (let i = 0; i + 1 < heights.length; i++) {
        const climb = heights[i + 1] - heights[i];
        if (climb <= 0) continue;
        push(climb);
        if (covered.length > ladders) {
            const smallest = pop();
            bricks -= smallest; // it gives up its ladder
            if (bricks < 0) return i;
        }
    }
    return heights.length - 1;
}
