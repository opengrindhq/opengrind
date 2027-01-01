/**
 * @param {number} initialEnergy
 * @param {number} initialExperience
 * @param {number[]} energy
 * @param {number[]} experience
 * @return {number}
 */
function minNumberOfHours(initialEnergy, initialExperience, energy, experience) {
    let startEnergy = initialEnergy;
    let startExperience = initialExperience;
    let hours = 0;
    while (true) {
        let haveEnergy = startEnergy;
        let haveExperience = startExperience;
        let lost = false;
        for (let i = 0; i < energy.length; i++) {
            if (haveEnergy <= energy[i]) {
                startEnergy++;
                lost = true;
                break;
            }
            if (haveExperience <= experience[i]) {
                startExperience++;
                lost = true;
                break;
            }
            haveEnergy -= energy[i];
            haveExperience += experience[i];
        }
        if (!lost) return hours;
        hours++;
    }
}
