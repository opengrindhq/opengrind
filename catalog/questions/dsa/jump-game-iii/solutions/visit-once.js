function canReach(arr, start) {
    const n = arr.length;
    const seen = new Array(n).fill(false);
    const frontier = [start];
    seen[start] = true;
    while (frontier.length > 0) {
        const i = frontier.pop();
        const right = i + arr[i];
        const left = i - arr[i];
        if (arr[i] === 0) return true;
        for (const j of [right, left]) {
            if (j >= 0 && j < n && !seen[j]) {
                seen[j] = true;
                frontier.push(j);
            }
        }
    }
    return false;
}
