function oddEvenLevelSumDifference(values) {
    const n = values.length;
    if (values[0] === -1) return 0;
    let oddSum = 0, evenSum = 0;
    let level = [values[0]];
    let nextSlot = 1, depth = 1;
    while (level.length > 0) {
        let levelSum = 0;
        for (const v of level) levelSum += v;
        if (depth % 2 === 1) oddSum += levelSum; else evenSum += levelSum;
        const children = [];
        for (let i = 0; i < level.length; i++) {
            for (let k = 0; k < 2; k++) {
                const v = nextSlot < n ? values[nextSlot] : -1;
                nextSlot++;
                if (v !== -1) children.push(v);
            }
        }
        level = children;
        depth++;
    }
    return Math.abs(oddSum - evenSum);
}
