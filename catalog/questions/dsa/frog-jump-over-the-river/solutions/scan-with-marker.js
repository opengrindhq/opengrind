function frogRiverCross(leaves, target) {
    const covered = new Array(target + 1).fill(false);
    let remaining = target;
    for (let second = 0; second < leaves.length; second++) {
        const position = leaves[second];
        if (position >= 1 && position <= target && !covered[position]) {
            covered[position] = true;
            remaining--;
            if (remaining === 0) return second;
        }
    }
    return -1;
}
