// Look along row i, then down column j, for a black pixel other than this one.
function isLonely(picture, i, j) {
    for (let c = 0; c < picture[0].length; c++) {
        if (c !== j && picture[i][c] === 'B') return false;
    }
    for (let r = 0; r < picture.length; r++) {
        if (r !== i && picture[r][j] === 'B') return false;
    }
    return true;
}

function countLonelyPixels(picture) {
    const m = picture.length;
    const n = picture[0].length;
    let total = 0;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (picture[i][j] === 'B' && isLonely(picture, i, j)) total++;
        }
    }
    return total;
}
