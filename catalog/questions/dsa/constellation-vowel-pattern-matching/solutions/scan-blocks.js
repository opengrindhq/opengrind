function vowelGalaxies(universe) {
    const letters = {'.*./***/*.*': 'A', '***/**./***': 'E', '***/.*./***': 'I', '***/*.*/***': 'O', '*.*/*.*/***': 'U'};
    const n = universe[0].length;
    const groups = [];
    let current = '';
    let c = 0;
    while (c < n) {
        const top = universe[0][c];
        if (top === '#') {
            if (current) {
                groups.push(current);
                current = '';
            }
            c++;
        } else {
            const last = c + 2;
            const key = [0, 1, 2].map(r => universe[r].slice(c, last + 1).join('')).join('/');
            current += letters[key];
            c = last + 1;
        }
    }
    if (current) groups.push(current);
    const answer = groups.join('#');
    return answer;
}
