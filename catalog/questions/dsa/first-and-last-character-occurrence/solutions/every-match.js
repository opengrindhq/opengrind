function firstLast(s, c) {
    const positions = [];
    for (let i = 0; i < s.length; i++) {
        if (s[i] === c) positions.push(i);
    }
    if (positions.length === 0) return [];
    return [positions[0], positions[positions.length - 1]];
}
