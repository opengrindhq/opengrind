/**
 * @param {string} number
 * @return {string}
 */
function reformatNumber(number) {
    const digits = number.replace(/[^0-9]/g, "");
    const blocks = [];
    let start = 0;
    while (start < digits.length) {
        const left = digits.length - start; // digits not yet in a block
        let size = Math.min(3, left);
        if (left === 4) {
            size = 2; // a block of three would leave one digit alone
        }
        const block = digits.slice(start, start + size);
        blocks.push(block);
        start += size;
    }
    return blocks.join("-");
}
