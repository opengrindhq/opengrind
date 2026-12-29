/**
 * @param {number[]} amount
 * @return {number}
 */
function fillCups(amount) {
    const left = [...amount];
    let cupsLeft = left[0] + left[1] + left[2];
    let seconds = 0;
    while (cupsLeft > 0) {
        // The kind with the most cups left.
        let top = 0;
        for (let kind = 1; kind < 3; kind++) {
            if (left[kind] > left[top]) top = kind;
        }
        // The kind with the most cups left among the other two.
        let other = top === 0 ? 1 : 0;
        for (let kind = 0; kind < 3; kind++) {
            if (kind !== top && left[kind] > left[other]) other = kind;
        }
        left[top]--;
        cupsLeft--;
        if (left[other] > 0) {
            left[other]--;
            cupsLeft--;
        }
        seconds++;
    }
    return seconds;
}
