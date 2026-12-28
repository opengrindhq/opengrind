/**
 * @param {string} s
 * @return {number}
 */
function secondsToRemoveOccurrences(s) {
    let seconds = 0;
    while (s.includes('01')) {
        const cells = s.split('');
        let i = 0;
        while (i < cells.length - 1) {
            if (cells[i] === '0' && cells[i + 1] === '1') {
                [cells[i], cells[i + 1]] = ['1', '0'];
                i += 2;  // the 1 of this pair cannot start another 01 this second
            } else {
                i++;
            }
        }
        s = cells.join('');
        seconds++;
    }
    return seconds;
}
