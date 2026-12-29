/**
 * @param {number[]} soldiers
 * @param {number} tanks
 * @return {number}
 */
function minMaxRatio(soldiers, tanks) {
    const n = soldiers.length;
    const spares = tanks - n;
    const sent = new Array(n).fill(1); // tanks each battalion has
    const ratios = [...soldiers];      // soldiers per tank in each battalion
    let worst = ratios[indexOfLargest(ratios)];
    for (let spare = 1; spare <= spares; spare++) {
        // Only a tank for the battalion with the largest ratio can bring the largest ratio down.
        const battalion = indexOfLargest(ratios);
        sent[battalion]++;
        ratios[battalion] = soldiers[battalion] / sent[battalion];
        worst = ratios[indexOfLargest(ratios)];
    }
    return worst;
}

function indexOfLargest(ratios) {
    let largest = 0;
    for (let i = 1; i < ratios.length; i++) {
        if (ratios[i] > ratios[largest]) largest = i;
    }
    return largest;
}
