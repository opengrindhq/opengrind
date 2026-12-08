class Solution {
    public int minNumberOfHours(int initialEnergy, int initialExperience, int[] energy, int[] experience) {
        int totalEnergy = 0;
        for (int e : energy) totalEnergy += e;
        int energyHours = Math.max(0, totalEnergy + 1 - initialEnergy);

        int needed = 0, gained = 0;
        for (int x : experience) {
            needed = Math.max(needed, x - gained + 1);
            gained += x;
        }
        int experienceHours = Math.max(0, needed - initialExperience);
        return energyHours + experienceHours;
    }
}
