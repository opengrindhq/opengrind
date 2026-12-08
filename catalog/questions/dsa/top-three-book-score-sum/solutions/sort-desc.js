function topThreeSum(names, scores) {
    const ordered = [...scores].sort((a, b) => b - a);
    return ordered.slice(0, 3).reduce((sum, x) => sum + x, 0);
}
