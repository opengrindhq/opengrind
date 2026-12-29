function minimizeSquaredGapsAfterOneInsertion(nums) {
    let total = 0, most = 0;
    for (let i = 1; i < nums.length; i++) {
        const left = nums[i - 1], right = nums[i];
        const gap = Math.abs(right - left);
        const square = gap * gap;
        total += square;
        // A number put inside this gap cuts it into two pieces: try every size of the first one.
        const cuts = [];
        for (let piece = 0; piece <= gap; piece++) {
            cuts.push(piece * piece + (gap - piece) * (gap - piece));
        }
        let cheapest = square;
        for (const cost of cuts) cheapest = Math.min(cheapest, cost);
        const saved = square - cheapest;
        most = Math.max(most, saved);
    }
    return total - most;
}
