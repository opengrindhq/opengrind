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
            let rest = number; // the part of the number whose powers are still to be written
            while (rest > 0) {
                const entry = rest & -rest; // its smallest power
                if (start <= position && position <= end) product = (product * entry) % mod;
                position++;
                rest -= entry;
            }
            number++;
        }
        answer.push(product);
    }
    return answer;
}
