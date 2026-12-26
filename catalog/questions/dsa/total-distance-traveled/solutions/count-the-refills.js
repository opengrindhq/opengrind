function distanceTraveled(mainTank, additionalTank) {
    const rest = mainTank - 1; // one litre is set aside
    const marks = Math.floor(rest / 4); // a mark burns the one aside and 4 of the rest; the refill is the next one aside
    const refills = Math.min(additionalTank, marks); // the reserve may run out first
    return 10 * (mainTank + refills);
}
