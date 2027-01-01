function vowelGalaxies(universe) {
    const letters = {'.*./***/*.*': 'A', '***/**./***': 'E', '***/.*./***': 'I', '***/*.*/***': 'O', '*.*/*.*/***': 'U'};
    let rest = universe.map(row => row.slice());
    let answer = '';
    let gap = false;
    while (rest[0].length > 0) {
        const width = rest[0][0] === '#' ? 1 : 3;
        const piece = rest.map(row => row.slice(0, width));
        rest = rest.map(row => row.slice(width));
        if (width === 1) {
            gap = true;
        } else {
            if (gap && answer) answer += '#';
            gap = false;
            const key = piece.map(row => row.join('')).join('/');
            answer += letters[key];
        }
    }
    return answer;
}
