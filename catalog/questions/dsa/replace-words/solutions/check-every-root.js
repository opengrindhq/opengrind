/**
 * @param {string[]} dictionary
 * @param {string} sentence
 * @return {string}
 */
function replaceWords(dictionary, sentence) {
    const words = sentence.split(' ');
    const out = [];
    for (const word of words) {
        let best = null;
        for (const root of dictionary) {
            if (root.length > word.length) continue;
            let matched = true;
            for (let i = 0; i < root.length; i++) {
                if (word[i] !== root[i]) {
                    matched = false;
                    break;
                }
            }
            if (matched && (best === null || root.length < best.length)) best = root;
        }
        out.push(best !== null ? best : word);
    }
    return out.join(' ');
}
