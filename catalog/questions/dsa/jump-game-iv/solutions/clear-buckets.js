function minJumps(arr) {
    const last = arr.length - 1;
    const byValue = new Map();
    for (let at = 0; at < arr.length; at++) {
        if (!byValue.has(arr[at])) byValue.set(arr[at], []);
        byValue.get(arr[at]).push(at);
    }
    const seen = new Array(arr.length).fill(false);
    seen[0] = true;
    let level = [0];
    let steps = 0;
    while (level.length > 0) {
        const following = [];
        for (const i of level) {
            if (i === last) return steps;
            for (const j of [i - 1, i + 1]) {
                if (j >= 0 && j <= last && !seen[j]) {
                    seen[j] = true;
                    following.push(j);
                }
            }
            // Taking the group out means each value is expanded once, by the first index that reaches it.
            const group = byValue.get(arr[i]);
            if (group) {
                byValue.delete(arr[i]);
                for (const j of group) {
                    if (!seen[j]) {
                        seen[j] = true;
                        following.push(j);
                    }
                }
            }
        }
        level = following;
        steps++;
    }
    return -1;
}
