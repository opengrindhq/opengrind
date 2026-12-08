function vowelGalaxies(universe) {
    const letters = {'.*./***/*.*': 'A', '***/**./***': 'E', '***/.*./***': 'I', '***/*.*/***': 'O', '*.*/*.*/***': 'U'};
    const n = universe[0].length;
    const groups = [];
    let current = '';
    let c = 0;
    while (c < n) {
        if (universe[0][c] === '#') {
            if (current) {
                groups.push(current);
                current = '';
            }
            c++;
        } else {
            const key = [0, 1, 2].map(r => universe[r].slice(c, c + 3).join('')).join('/');
            current += letters[key];
            c += 3;
        }
    }
    if (current) groups.push(current);
    return groups.join('#');
}
