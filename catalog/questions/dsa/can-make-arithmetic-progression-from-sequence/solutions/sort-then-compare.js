function canMakeArithmeticProgression(arr) {
    const ordered = [...arr].sort((a, b) => a - b);
    const gap = ordered[1] - ordered[0];
    for (let i = 0; i + 1 < ordered.length; i++) {
        if (ordered[i + 1] - ordered[i] !== gap) return false;
    }
    return true;
}
