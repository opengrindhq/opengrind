/**
 * @param {number[]} deck
 * @return {number[]}
 */
function deckRevealedIncreasing(deck) {
    const n = deck.length;
    const sortedDeck = [...deck].sort((a, b) => a - b);
    // The queue holds the positions still in the deck, top first. head marks its front, so nothing slides.
    const queue = [];
    for (let i = 0; i < n; i++) queue.push(i);
    let head = 0;
    const answer = new Array(n).fill(0);
    for (const value of sortedDeck) {
        const position = queue[head++];
        answer[position] = value;
        if (head < queue.length) queue.push(queue[head++]);
    }
    return answer;
}
