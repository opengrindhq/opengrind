function canMakeArithmeticProgression(arr) {
    const ordered = [...arr].sort((a, b) => a - b);
    const gap = ordered[1] - ordered[0];
    for (let i = 0; i + 1 < ordered.length; i++) {
        const left = ordered[i];
        const right = ordered[i + 1];
        const nextGap = right - left;
        if (nextGap !== gap) return false;
    }
    return true;
}
