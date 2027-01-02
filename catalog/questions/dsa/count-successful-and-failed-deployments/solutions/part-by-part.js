const SHAPE = [['{'], ['"status"'], [':'], ['"success"', '"failed"'], ['}']];

function skipBlanks(text) {
    let start = 0;
    while (start < text.length && ' \t\r\n'.includes(text[start])) {
        start++;
    }
    return text.slice(start);
}

function countDeployments(entries) {
    const counts = [0, 0, 0];
    for (const entry of entries) {
        let rest = entry;
        let word = '';
        let read = 0;
        for (const options of SHAPE) {
            rest = skipBlanks(rest);
            let piece = '';
            for (const option of options) {
                if (rest.startsWith(option)) {
                    piece = option;
                }
            }
            if (piece === '') {
                break;
            }
            rest = rest.slice(piece.length);
            read++;
            if (options.length > 1) {
                word = piece;
            }
        }
        if (read < SHAPE.length || skipBlanks(rest) !== '') {
            counts[2]++;
        } else if (word === '"success"') {
            counts[0]++;
        } else {
            counts[1]++;
        }
    }
    return counts;
}
