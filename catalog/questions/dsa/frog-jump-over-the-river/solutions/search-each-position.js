function frogRiverCross(leaves, target) {
    let latest = 0;
    for (let position = 1; position <= target; position++) {
        let first = -1; // the second the first leaf lands on this position
        for (let second = 0; second < leaves.length; second++) {
            if (leaves[second] === position) {
                first = second;
                break;
            }
        }
        if (first === -1) return -1;
        latest = Math.max(latest, first);
    }
    return latest;
}
