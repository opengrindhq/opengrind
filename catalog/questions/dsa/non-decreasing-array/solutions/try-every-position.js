function checkPossibility(nums) {
    for (let skip = 0; skip < nums.length; skip++) {
        const rest = [...nums.slice(0, skip), ...nums.slice(skip + 1)];
        let drop = -1;
        for (let j = 0; j + 1 < rest.length; j++) {
            if (rest[j] > rest[j + 1]) {
                drop = j;
                break;
            }
        }
        if (drop === -1) {
            return true;
        }
    }
    return false;
}
