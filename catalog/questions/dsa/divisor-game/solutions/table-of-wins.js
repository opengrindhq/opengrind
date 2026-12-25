/**
 * @param {number} n
 * @return {boolean}
 */
function divisorGame(n) {
    const wins = new Array(n + 1).fill(false);
    for (let number = 2; number <= n; number++) {
        for (let take = 1; take < number; take++) {
            if (number % take === 0) {
                const left = number - take;
                if (!wins[left]) {
                    wins[number] = true;
                    break;
                }
            }
        }
    }
    return wins[n];
}
