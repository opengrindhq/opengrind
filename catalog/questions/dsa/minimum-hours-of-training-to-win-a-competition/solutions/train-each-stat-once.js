/**
 * @param {number} initialEnergy
 * @param {number} initialExperience
 * @param {number[]} energy
 * @param {number[]} experience
 * @return {number}
 */
function minNumberOfHours(initialEnergy, initialExperience, energy, experience) {
    const totalEnergy = energy.reduce((a, b) => a + b, 0);
    const energyHours = Math.max(0, totalEnergy + 1 - initialEnergy);

    let needed = 0, gained = 0;
    for (const x of experience) {
        needed = Math.max(needed, x - gained + 1);
        gained += x;
    }
    const experienceHours = Math.max(0, needed - initialExperience);
    return energyHours + experienceHours;
}
