function countPoints(rings) {
    const seen = new Array(10).fill(0);
    for (let i = 0; i < rings.length; i += 2) {
        const color = rings[i];
        const rod = Number(rings[i + 1]);
        const bit = color === 'R' ? 1 : (color === 'G' ? 2 : 4);
        seen[rod] |= bit;
    }
    // A record of 7 is 1 + 2 + 4: the rod has all three colors.
    return seen.filter((record) => record === 7).length;
}
