/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function decodeAtIndex(s, k) {
    const tape = [];
    for (const ch of s) {
        if (ch >= "2" && ch <= "9") {
            const oneCopy = tape.length;
            for (let i = oneCopy; i < oneCopy * Number(ch); i++) {
                tape.push(tape[i - oneCopy]);
            }
        } else {
            tape.push(ch);
        }
    }
    return tape[k - 1];
}
