function xorGame(nums) {
    const size = nums.length;
    let total = 0;
    for (const x of nums) total ^= x;
    if (total === 0) return true;

    const erased = new Array(size).fill(false);
    for (let turn = 0; ; turn++) {
        const player = turn % 2 === 0 ? "Alice" : "Bob";
        let safe = -1;
        for (let i = 0; i < size; i++) {
            if (erased[i]) continue;
            const left = total ^ nums[i];
            if (left !== 0 && safe === -1) safe = i;
        }
        if (safe === -1) return player === "Bob";
        const pick = nums[safe];
        erased[safe] = true;
        total ^= pick;
    }
}
