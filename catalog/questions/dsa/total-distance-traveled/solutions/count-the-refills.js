function distanceTraveled(mainTank, additionalTank) {
    const refills = Math.min(additionalTank, Math.floor((mainTank - 1) / 4));
    return 10 * (mainTank + refills);
}
