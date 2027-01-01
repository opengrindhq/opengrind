function countNiceSequences(arr) {
    const MOD = 1000000007;
    const n = arr.length;
    const filled = new Array(n + 1).fill(-1);

    function fits(position, value) {
        if (arr[position - 1] !== -1 && arr[position - 1] !== value) return false;
        for (let k = 1; k < position; k++) {
            if (position % k === 0 && value % k !== filled[k]) return false;
        }
        return true;
    }

    function fill(position) {
        if (position > n) return 1;
        let count = 0;
        for (let value = 0; value < position; value++) {
            if (fits(position, value)) {
                filled[position] = value;
                count += fill(position + 1);
            }
        }
        filled[position] = -1;
        return count;
    }

    const total = fill(1);
    return total % MOD;
}
