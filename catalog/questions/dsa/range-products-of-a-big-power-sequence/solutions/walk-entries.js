/**
 * @param {number[][]} queries
 * @return {number[]}
 */
function findProductsOfElements(queries) {
    const answer = [];
    for (const [start, end, mod] of queries) {
        // Write out the big sequence one number at a time until the end position is reached.
        let product = 1 % mod;
        let position = 0;
        let number = 1;
        while (position <= end) {
            const powers = [];
            for (let power = 1; power <= number; power *= 2) {
                if (Math.floor(number / power) % 2 === 1) powers.push(power);
            }
            for (const entry of powers) {
                if (start <= position && position <= end) product = (product * entry) % mod;
                position++;
            }
            number++;
        }
        answer.push(product);
    }
    return answer;
}
