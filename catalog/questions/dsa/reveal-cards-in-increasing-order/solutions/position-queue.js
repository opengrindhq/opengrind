/**
 * @param {number[]} deck
 * @return {number[]}
 */
function deckRevealedIncreasing(deck) {
    const n = deck.length;
    const sortedDeck = [...deck].sort((a, b) => a - b);
    // The queue holds the positions in the order the reveal routine reaches them; head marks the front.
    const queue = [];
    for (let i = 0; i < n; i++) queue.push(i);
    let head = 0;
    const answer = new Array(n).fill(0);
    for (const value of sortedDeck) {
        answer[queue[head++]] = value;
        if (head < queue.length) queue.push(queue[head++]);
    }
    return answer;
}
