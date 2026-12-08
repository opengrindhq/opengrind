class Solution {
    public int distanceTraveled(int mainTank, int additionalTank) {
        int refills = Math.min(additionalTank, (mainTank - 1) / 4);
        return 10 * (mainTank + refills);
    }
}
