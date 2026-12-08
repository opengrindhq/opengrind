class Solution {
    public int minNumberOfFrogs(String croak_of_frogs) {
        String letters = "croak";
        int[] openCalls = new int[4];
        int total = 0;
        int busiest = 0;
        for (char ch : croak_of_frogs.toCharArray()) {
            int s = letters.indexOf(ch);
            if (s == 0) {
                openCalls[0]++;
                total++;
            } else {
                if (openCalls[s - 1] == 0) return -1;
                openCalls[s - 1]--;
                if (s < 4) openCalls[s]++;
                else total--;
            }
            busiest = Math.max(busiest, total);
        }
        return total == 0 ? busiest : -1;
    }
}
