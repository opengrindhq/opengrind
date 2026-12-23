import java.util.Arrays;

class Solution {
    public int leastInterval(char[] tasks, int n) {
        int[] jobsLeft = new int[26];
        for (char t : tasks) {
            jobsLeft[t - 'A']++;
        }
        // The first interval at which each letter may run again.
        int[] freeAt = new int[26];
        Arrays.fill(freeAt, 1);
        int remaining = tasks.length;
        int slot = 0;
        while (remaining > 0) {
            slot++;
            int pick = -1;
            for (int i = 0; i < 26; i++) {
                if (jobsLeft[i] > 0 && freeAt[i] <= slot && (pick < 0 || jobsLeft[i] > jobsLeft[pick])) {
                    pick = i;
                }
            }
            if (pick >= 0) {
                jobsLeft[pick]--;
                freeAt[pick] = slot + n + 1;
                remaining--;
            }
        }
        return slot;
    }
}
