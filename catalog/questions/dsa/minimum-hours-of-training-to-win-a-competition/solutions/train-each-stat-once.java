class Solution {
    public int minNumberOfHours(int initialEnergy, int initialExperience, int[] energy, int[] experience) {
        int totalCost = 0;
        for (int cost : energy) {
            totalCost += cost;
        }
        int energyNeeded = totalCost + 1;
        int energyHours = Math.max(0, energyNeeded - initialEnergy);

        int needed = 0;
        int gained = 0;
        for (int x : experience) {
            int startNeeded = x + 1 - gained;
            needed = Math.max(needed, startNeeded);
            gained += x;
        }
        int experienceHours = Math.max(0, needed - initialExperience);
        return energyHours + experienceHours;
    }
}
