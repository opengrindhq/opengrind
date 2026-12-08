function countPoints(rings) {
    const seen = new Array(10).fill(0);
    for (let i = 0; i < rings.length; i += 2) {
        const bit = rings[i] === 'R' ? 1 : (rings[i] === 'G' ? 2 : 4);
        seen[Number(rings[i + 1])] |= bit;
    }
    // A rod with all three colors has all three bits set: 1 | 2 | 4 = 7.
    return seen.filter((mask) => mask === 7).length;
}
