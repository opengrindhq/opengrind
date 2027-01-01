function semiOrderedPermutation(nums) {
    const row = nums.slice();
    const n = row.length;
    let moves = 0;
    while (row[0] !== 1 || row[n - 1] !== n) {
        let at, to;
        if (row[0] !== 1) {
            at = 0;
            while (row[at] !== 1) at++;
            to = at - 1;
        } else {
            at = n - 1;
            while (row[at] !== n) at--;
            to = at + 1;
        }
        // The entry next door goes the other way.
        const passed = row[to];
        row[to] = row[at];
        row[at] = passed;
        moves++;
    }
    return moves;
}
