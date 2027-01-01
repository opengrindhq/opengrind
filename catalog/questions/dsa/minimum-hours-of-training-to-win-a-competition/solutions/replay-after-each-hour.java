class Solution {
    public int minNumberOfHours(int initialEnergy, int initialExperience, int[] energy, int[] experience) {
        int startEnergy = initialEnergy;
        int startExperience = initialExperience;
        int hours = 0;
        while (true) {
            int haveEnergy = startEnergy;
            int haveExperience = startExperience;
            boolean lost = false;
            for (int i = 0; i < energy.length; i++) {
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
}
