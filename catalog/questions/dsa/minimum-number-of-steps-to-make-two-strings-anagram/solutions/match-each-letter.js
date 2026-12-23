function minSteps(s, t) {
    const used = new Array(t.length).fill(false);
    let kept = 0; // letters of t that have a partner in s
    for (const letter of s) {
        for (let j = 0; j < t.length; j++) {
            if (!used[j] && t[j] === letter) {
                used[j] = true;
                kept++;
                break;
            }
        }
    }
    return t.length - kept; // each letter without a partner takes one step
}
