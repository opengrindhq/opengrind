/**
 * @param {number} initialEnergy
 * @param {number} initialExperience
 * @param {number[]} energy
 * @param {number[]} experience
 * @return {number}
 */
function minNumberOfHours(initialEnergy, initialExperience, energy, experience) {
    let totalCost = 0;
    for (const cost of energy) {
        totalCost += cost;
    }
    const energyNeeded = totalCost + 1;
    const energyHours = Math.max(0, energyNeeded - initialEnergy);

    let needed = 0;
    let gained = 0;
    for (const x of experience) {
        const startNeeded = x + 1 - gained;
        needed = Math.max(needed, startNeeded);
        gained += x;
    }
    const experienceHours = Math.max(0, needed - initialExperience);
    return energyHours + experienceHours;
}
