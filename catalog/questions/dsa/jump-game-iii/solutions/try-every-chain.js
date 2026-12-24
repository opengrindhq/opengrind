function canReach(arr, start) {
    const n = arr.length;

    function follow(i, jumpsLeft) {
        if (arr[i] === 0) return true;
        if (jumpsLeft === 0) return false;
        for (const jump of [arr[i], -arr[i]]) {
            const j = i + jump;
            if (j >= 0 && j < n && follow(j, jumpsLeft - 1)) return true;
        }
        return false;
    }

    // A shortest chain never stands on a cell twice, so n - 1 jumps are enough.
    return follow(start, n - 1);
}
