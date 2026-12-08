function minSteps(s, t) {
    const need = new Array(26).fill(0);
    for (const ch of s) need[ch.charCodeAt(0) - 97]++;
    for (const ch of t) need[ch.charCodeAt(0) - 97]--;
    let steps = 0;
    for (const x of need) {
        if (x > 0) steps += x;
    }
    return steps;
}
