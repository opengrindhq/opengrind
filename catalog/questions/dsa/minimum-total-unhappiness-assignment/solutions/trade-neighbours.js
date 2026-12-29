/**
 * @param {number[]} happiness
 * @return {number}
 */
function minUnhappiness(happiness) {
    const line = [...happiness]; // line[k] is the guest at slot k + 1
    let total = 0;
    for (let i = 0; i < line.length; i++) {
        total += Math.abs(line[i] - (i + 1));
    }
    for (let last = line.length - 1; last > 0; last--) {
        for (let left = 0; left < last; left++) {
            const ahead = line[left], behind = line[left + 1];
            if (ahead > behind) {
                const slot = left + 1, nextSlot = left + 2;
                const before = Math.abs(ahead - slot) + Math.abs(behind - nextSlot);
                const after = Math.abs(behind - slot) + Math.abs(ahead - nextSlot);
                line[left] = behind;
                line[left + 1] = ahead;
                total += after - before;
            }
        }
    }
    return total;
}
