function inverseWeightSum(nestedList) {
    let unweighted = 0;
    let total = 0;
    let level = nestedList;
    while (level.length) {
        const below = [];
        for (const item of level) {
            if (item.isInteger()) {
                unweighted += item.getInteger();
            } else {
                below.push(...item.getList());
            }
        }
        total += unweighted;
        level = below;
    }
    return total;
}
