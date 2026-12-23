function minSteps(s, t) {
    const need = new Array(26).fill(0); // one count for each letter, a to z
    for (const letter of s) {
        const slot = letter.charCodeAt(0) - 97;
        need[slot]++; // s needs one more of this letter
    }
    for (const letter of t) {
        const slot = letter.charCodeAt(0) - 97;
        need[slot]--; // t brings one of this letter
    }
    let steps = 0;
    for (const count of need) {
        if (count > 0) steps += count; // t is short of this many
    }
    return steps;
}
