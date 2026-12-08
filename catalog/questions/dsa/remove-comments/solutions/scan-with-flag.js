/**
 * @param {string[]} source
 * @return {string[]}
 */
function removeComments(source) {
    const answer = [];
    let current = "";  // carries on past a source line break inside a block comment
    let inBlock = false;
    for (const line of source) {
        let i = 0;
        while (i < line.length) {
            const pair = line.slice(i, i + 2);
            if (inBlock) {
                if (pair === "*/") {
                    inBlock = false;
                    i += 2;
                } else {
                    i++;
                }
            } else if (pair === "//") {
                break;
            } else if (pair === "/*") {
                inBlock = true;
                i += 2;
            } else {
                current += line[i];
                i++;
            }
        }
        if (!inBlock && current.length > 0) {
            answer.push(current);
            current = "";
        }
    }
    return answer;
}
