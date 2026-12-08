/**
 * @param {string[]} words
 * @return {number[]}
 */
function sumPrefixScores(words) {
    // Node 0 is the root. children[node] maps a letter to a child node; count[node] is the words through it.
    const children = [new Map()];
    const count = [0];
    for (const word of words) {
        let node = 0;
        for (const ch of word) {
            let child = children[node].get(ch);
            if (child === undefined) {
                child = children.length;
                children.push(new Map());
                count.push(0);
                children[node].set(ch, child);
            }
            node = child;
            count[node]++;
        }
    }
    const answer = [];
    for (const word of words) {
        let node = 0, total = 0;
        for (const ch of word) {
            node = children[node].get(ch);
            total += count[node];
        }
        answer.push(total);
    }
    return answer;
}
