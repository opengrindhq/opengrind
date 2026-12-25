/**
 * @param {number[]} deck
 * @return {number[]}
 */
function deckRevealedIncreasing(deck) {
    const n = deck.length;
    const sortedDeck = [...deck].sort((a, b) => a - b);
    const positions = [];
    for (let i = 0; i < n; i++) positions.push(i);
    const answer = new Array(n).fill(0);
    for (const value of sortedDeck) {
        // Taking the front of a list moves every later item one place forward.
        const position = positions.shift();
        answer[position] = value;
        if (positions.length > 0) positions.push(positions.shift());
    }
    return answer;
}
