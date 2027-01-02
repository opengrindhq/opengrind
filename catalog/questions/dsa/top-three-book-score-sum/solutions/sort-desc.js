function topThreeSum(names, scores) {
    const ordered = [...scores].sort((a, b) => b - a);
    let total = 0;
    for (let i = 0; i < 3; i++) {
        total += ordered[i];
    }
    return total;
}
