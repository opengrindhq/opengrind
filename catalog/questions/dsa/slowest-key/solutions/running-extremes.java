class Solution {
    public char slowestKey(int[] releaseTimes, String keysPressed) {
        char bestKey = keysPressed.charAt(0);
        int maxDuration = releaseTimes[0];
        for (int i = 1; i < releaseTimes.length; i++) {
            int dur = releaseTimes[i] - releaseTimes[i - 1];
            char ch = keysPressed.charAt(i);
            if (dur > maxDuration || (dur == maxDuration && ch > bestKey)) {
                maxDuration = dur;
                bestKey = ch;
            }
        }
        return bestKey;
    }
}
